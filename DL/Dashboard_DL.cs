using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.DL
{
    public interface IDashboardRepository
    {
        Task<List<ImportHistoryRow>> GetImportHistory(DateTime fromDate, DateTime toExclusive);
    }

    // Dashboard: import history from T_Import
    public class Dashboard_DL : IDashboardRepository
    {
        private readonly ShouhinKanriDbContext _context;

        public Dashboard_DL(ShouhinKanriDbContext context)
        {
            _context = context;
        }

        // Every job still in progress (whatever the period), and the jobs completed in the period.
        // Completion date = CompletedDateTime; if it is missing (e.g. test data), UpdateDateTime, then InsertDateTime.
        // Operator = in progress: who saved it last (UpdateOperator, else InsertOperator)
        //            completed:   who did the final save (CompletedBy)
        public async Task<List<ImportHistoryRow>> GetImportHistory(DateTime fromDate, DateTime toExclusive)
        {
            var rows = await (
                from i in _context.TImports.AsNoTracking()
                where i.Status == ImportStatus.InProgress
                   || (i.Status == ImportStatus.Completed &&
                       (i.CompletedDateTime ?? i.UpdateDateTime ?? i.InsertDateTime) >= fromDate &&
                       (i.CompletedDateTime ?? i.UpdateDateTime ?? i.InsertDateTime) < toExclusive)
                join b in _context.MCommonBrands.AsNoTracking() on i.BrandCd equals b.BrandCd into brands
                from b in brands.DefaultIfEmpty()
                select new ImportHistoryRow
                {
                    ImportId = i.ImportId,
                    ImportedAt = i.InsertDateTime,
                    CompletedAt = i.CompletedDateTime,
                    CountedAt = i.Status == ImportStatus.Completed
                        ? (i.CompletedDateTime ?? i.UpdateDateTime ?? i.InsertDateTime)
                        : null,
                    CatalogNo = i.CatalogNo,
                    BrandName = b != null && b.BrandName != null ? b.BrandName : i.BrandCd,
                    ItemCount = i.ItemCount,
                    SkuCount = i.SkuCount,
                    Step = i.CurrentStep,
                    Status = i.Status,
                    OperatorId = i.Status == ImportStatus.Completed
                        ? (i.CompletedBy ?? i.UpdateOperator ?? i.InsertOperator)
                        : (i.UpdateOperator ?? i.InsertOperator),
                })
                .ToListAsync();

            // User IDs -> names (M_User), one query for all rows
            var ids = rows.Select(r => r.OperatorId).Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
            var names = await _context.MUsers.AsNoTracking()
                .Where(u => ids.Contains(u.UserId))
                .ToDictionaryAsync(u => u.UserId, u => u.UserName);

            foreach (var row in rows)
            {
                if (!string.IsNullOrEmpty(row.OperatorId))
                {
                    row.OperatorName = names.TryGetValue(row.OperatorId, out var name) && !string.IsNullOrWhiteSpace(name)
                        ? name
                        : row.OperatorId;
                }
            }

            // In progress first (newest start first), then completed (newest completion first)
            return rows
                .OrderBy(r => r.IsCompleted)
                .ThenByDescending(r => r.IsCompleted ? r.CountedAt : r.ImportedAt)
                .ToList();
        }
    }
}
