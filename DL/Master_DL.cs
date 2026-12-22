using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models.Master;
using System.Reflection;
using System.Text;

namespace New_ShouhinKanri.DL
{
    public enum MasterSaveResult
    {
        Inserted,
        Restored,       // the code had been deleted (DeletedDateTime set): the row is used again
        Updated,
        Duplicate,      // insert: the code is already in use
        NotFound        // update: no such (active) row
    }

    // Length of text as SQL Server stores it
    public static class DbText
    {
        // varchar columns hold Japanese text as Shift_JIS (code page 932):
        // half-width characters take 1 byte, full-width characters 2 bytes
        private static readonly Encoding ShiftJis = CreateShiftJis();

        private static Encoding CreateShiftJis()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(932);
        }

        public static int ByteCount(string value) => ShiftJis.GetByteCount(value);
    }

    // One master table. Made by MasterDefinition.CreateTable.
    public interface IMasterTable
    {
        // Checks a value against its column's size in the database (from the EF model).
        // null: it fits. varchar counts bytes (full-width = 2), nvarchar counts characters.
        ColumnLimit? Overflow(string property, string? value);

        // The column's size in the database (null: no limit known). Used for the text boxes.
        ColumnLimit? Limit(string property);

        Task<MasterPageResult> Search(string? keyword, int page, int pageSize);

        Task<MasterRow?> Get(string code);

        Task<MasterSaveResult> Insert(MasterEntry entry);

        Task<MasterSaveResult> Update(MasterEntry entry);

        Task<bool> Delete(string code);
        Task<bool> CodeExists(string code, string? excludeCode = null);
    }

    // The M_ tables share one shape (code, name, dates), so one class serves them all.
    // Columns are named by MasterDefinition (EF.Property for queries, reflection for values).
    public sealed class MasterTable<T> : IMasterTable where T : class, new()
    {
        private const string Created = "CreatedDateTime";
        private const string Updated = "UpdatedDateTime";
        private const string Deleted = "DeletedDateTime";

        private readonly ShouhinKanriDbContext _db;
        private readonly MasterDefinition _def;

        public MasterTable(ShouhinKanriDbContext db, MasterDefinition def)
        {
            _db = db;
            _def = def;
        }

        public ColumnLimit? Limit(string property)
        {
            var column = _db.Model.FindEntityType(typeof(T))?.FindProperty(property);
            var max = column?.GetMaxLength();
            if (column == null || max == null) return null;

            // IsUnicode() == false: varchar (bytes). true or not set: nvarchar (characters)
            return new ColumnLimit(max.Value, column.IsUnicode() == false);
        }

        public ColumnLimit? Overflow(string property, string? value)
        {
            if (string.IsNullOrEmpty(value)) return null;

            var limit = Limit(property);
            if (limit == null) return null;

            int length = limit.CountsBytes ? DbText.ByteCount(value) : value.Length;
            return length > limit.MaxLength ? limit : null;
        }

        // Rows that are not deleted
        private IQueryable<T> Active =>
            _def.SoftDelete
                ? _db.Set<T>().Where(e => EF.Property<DateTime?>(e, Deleted) == null)
                : _db.Set<T>();

        // ==================================
        // SEARCH + ONE PAGE
        // One query: the page rows and the total count come back together
        // (SELECT ..., (SELECT COUNT(*) ...) AS Total ... OFFSET/FETCH).
        // The database is remote, so each extra query costs a round trip.
        // ==================================
        public async Task<MasterPageResult> Search(string? keyword, int page, int pageSize)
        {
            var query = Active.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                string code = _def.CodeProperty, name = _def.NameProperty;

                if (_def.ExtraProperty is string extra)
                {
                    query = query.Where(e =>
                        EF.Property<string>(e, code).Contains(k) ||
                        EF.Property<string>(e, name).Contains(k) ||
                        EF.Property<string>(e, extra).Contains(k));
                }
                else
                {
                    query = query.Where(e =>
                        EF.Property<string>(e, code).Contains(k) ||
                        EF.Property<string>(e, name).Contains(k));
                }
            }

            page = Math.Max(1, page);
            var rows = await LoadPage(query, page, pageSize);
            int total = rows.Count > 0 ? rows[0].Total : 0;

            // No rows on a later page: the page is past the end (e.g. after a delete
            // or a narrower search). Rare: count, then load the last page.
            if (rows.Count == 0 && page > 1)
            {
                total = await query.CountAsync();
                page = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
                rows = total == 0 ? rows : await LoadPage(query, page, pageSize);
            }

            return new MasterPageResult
            {
                Rows = rows.Select(r => ToRow(r.Entity)).ToList(),
                TotalCount = total,
                Page = page
            };
        }

        private sealed class PageRow
        {
            public T Entity { get; init; } = null!;
            public int Total { get; init; }
        }

        // One page of rows, each carrying the total count of the whole search
        private Task<List<PageRow>> LoadPage(IQueryable<T> query, int page, int pageSize)
        {
            var codeProperty = _def.CodeProperty;

            return query
                .OrderBy(e => EF.Property<string>(e, codeProperty))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new PageRow { Entity = e, Total = query.Count() })
                .ToListAsync();
        }

        public async Task<MasterRow?> Get(string code)
        {
            var entity = await FindActive(code, tracking: false);
            return entity == null ? null : ToRow(entity);
        }

        // ==================================
        // INSERT
        // ==================================
        public async Task<MasterSaveResult> Insert(MasterEntry entry)
        {
            var codeProperty = _def.CodeProperty;
            var code = entry.Code!;

            // Includes deleted rows: the code is the primary key
            var existing = await _db.Set<T>()
                .FirstOrDefaultAsync(e => EF.Property<string>(e, codeProperty) == code);

            if (existing != null)
            {
                if (!_def.SoftDelete || GetValue<DateTime?>(existing, Deleted) == null)
                {
                    return MasterSaveResult.Duplicate;
                }

                // Deleted earlier: use the row again
                CopyValues(entry, existing);
                SetValue(existing, Deleted, null);
                if (_def.HasTimestamps) SetValue(existing, Updated, DateTime.Now);

                await _db.SaveChangesAsync();
                return MasterSaveResult.Restored;
            }

            var entity = new T();
            SetValue(entity, _def.CodeProperty, code);
            CopyValues(entry, entity);
            if (_def.HasTimestamps) SetValue(entity, Created, DateTime.Now);

            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync();
            return MasterSaveResult.Inserted;
        }

        // ==================================
        // UPDATE (the code is not changed)
        // ==================================
        public async Task<MasterSaveResult> Update(MasterEntry entry)
        {
            var entity = await FindActive(entry.Code!, tracking: true);
            if (entity == null)
            {
                return MasterSaveResult.NotFound;
            }

            CopyValues(entry, entity);
            if (_def.HasTimestamps) SetValue(entity, Updated, DateTime.Now);

            await _db.SaveChangesAsync();
            return MasterSaveResult.Updated;
        }

        public Task<bool> CodeExists(string code, string? excludeCode = null)
        {
            var codeProperty = _def.CodeProperty;

            var query = Active.AsNoTracking()
                .Where(e => EF.Property<string>(e, codeProperty) == code);

            if (!string.IsNullOrWhiteSpace(excludeCode))
            {
                var currentCode = excludeCode.Trim();

                query = query.Where(
                    e => EF.Property<string>(e, codeProperty) != currentCode
                );
            }

            return query.AnyAsync();
        }

        // ==================================
        // DELETE (one statement)
        // Soft delete: sets DeletedDateTime. Otherwise the row is removed.
        // ==================================
        public async Task<bool> Delete(string code)
        {
            var codeProperty = _def.CodeProperty;
            var rows = Active.Where(e => EF.Property<string>(e, codeProperty) == code);

            int changed;
            if (_def.SoftDelete)
            {
                var now = DateTime.Now;
                changed = _def.HasTimestamps
                    ? await rows.ExecuteUpdateAsync(s => s
                        .SetProperty(e => EF.Property<DateTime?>(e, Deleted), now)
                        .SetProperty(e => EF.Property<DateTime?>(e, Updated), now))
                    : await rows.ExecuteUpdateAsync(s => s
                        .SetProperty(e => EF.Property<DateTime?>(e, Deleted), now));
            }
            else
            {
                changed = await rows.ExecuteDeleteAsync();
            }

            return changed > 0;
        }

        // ---------- helpers ----------

        private async Task<T?> FindActive(string code, bool tracking)
        {
            var codeProperty = _def.CodeProperty;
            var query = tracking ? Active : Active.AsNoTracking();
            return await query.FirstOrDefaultAsync(e => EF.Property<string>(e, codeProperty) == code);
        }

        private void CopyValues(MasterEntry entry, T entity)
        {
            SetValue(entity, _def.NameProperty, entry.Name);
            if (_def.ExtraProperty != null) SetValue(entity, _def.ExtraProperty, entry.Extra);
        }

        private MasterRow ToRow(T entity) => new()
        {
            Code = GetValue<string>(entity, _def.CodeProperty) ?? "",
            Name = GetValue<string>(entity, _def.NameProperty),
            Extra = _def.ExtraProperty == null ? null : GetValue<string>(entity, _def.ExtraProperty),
            CreatedDateTime = _def.HasTimestamps ? GetValue<DateTime?>(entity, Created) : null,
            UpdatedDateTime = _def.HasTimestamps ? GetValue<DateTime?>(entity, Updated) : null,
        };

        private static PropertyInfo Property(string name) =>
            typeof(T).GetProperty(name)
            ?? throw new InvalidOperationException($"{typeof(T).Name} has no property {name}.");

        private static TValue? GetValue<TValue>(T entity, string name) =>
            (TValue?)Property(name).GetValue(entity);

        private static void SetValue(T entity, string name, object? value) =>
            Property(name).SetValue(entity, value);
    }

    // Gives the table object for a master definition
    public interface IMasterRepository
    {
        IMasterTable For(MasterDefinition definition);
    }

    public class Master_DL : IMasterRepository
    {
        private readonly ShouhinKanriDbContext _context;

        public Master_DL(ShouhinKanriDbContext context)
        {
            _context = context;
        }

        public IMasterTable For(MasterDefinition definition) =>
            definition.CreateTable(_context, definition);
    }
}
