using Microsoft.Extensions.Localization;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Master;
using System.Text.RegularExpressions;

namespace New_ShouhinKanri.Services.Master
{
    public interface IMasterService
    {
        Task<MasterPageResult> Search(MasterDefinition def, string? keyword, int page, int pageSize);

        Task<MasterRow?> Get(MasterDefinition def, string code);

        // Returns the message to show. Bad input throws FieldValidationException
        // (shown under its text box) or ArgumentException (shown next to the buttons).
        Task<string> Save(MasterDefinition def, MasterEntry entry);

        Task<bool> Delete(MasterDefinition def, string code);

        Task<bool> CodeExists(MasterDefinition def,string code,string? excludeCode = null);

        // A column's size in the database, for the text boxes
        ColumnLimit? Limit(MasterDefinition def, string? property);
    }

    public class MasterService : IMasterService
    {
        // Codes: letters, numbers, "-" and "_"
        private static readonly Regex CodePattern = new(@"^[A-Za-z0-9_-]+$");

        private readonly IMasterRepository _repo;
        private readonly IStringLocalizer<SharedResource> _L;

        public MasterService(IMasterRepository repo, IStringLocalizer<SharedResource> localizer)
        {
            _repo = repo;
            _L = localizer;
        }

        public Task<MasterPageResult> Search(MasterDefinition def, string? keyword, int page, int pageSize) =>
            _repo.For(def).Search(keyword, page, pageSize);

        public Task<MasterRow?> Get(MasterDefinition def, string code) =>
            _repo.For(def).Get(code);

        // ==================================
        // SAVE (insert or update)
        // ==================================
        public async Task<string> Save(MasterDefinition def, MasterEntry entry)
        {
            var table = _repo.For(def);
            Validate(def, table, entry);

            var result = entry.IsEdit ? await table.Update(entry) : await table.Insert(entry);

            return result switch
            {
                MasterSaveResult.Inserted => _L["{0} {1} inserted successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Restored => _L["{0} {1} inserted successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Updated => _L["{0} {1} updated successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Duplicate => throw new FieldValidationException(nameof(MasterEntry.Code),
                    _L["{0} {1} already exists. Please enter a different {0}.", _L[def.CodeLabel], entry.Code ?? ""].Value),
                _ => throw new KeyNotFoundException(_L["{0} {1} was not found.", _L[def.CodeLabel], entry.Code ?? ""].Value),
            };
        }

        public Task<bool> Delete(MasterDefinition def, string code) =>
            _repo.For(def).Delete(code);

        public Task<bool> CodeExists(MasterDefinition def,string code, string? excludeCode = null)
        {
            code = code.Trim();

            return _repo.For(def).CodeExists(code, excludeCode);
        }
        public ColumnLimit? Limit(MasterDefinition def, string? property) =>
            property == null ? null : _repo.For(def).Limit(property);

        // Trims the input and checks it. Each error belongs to one text box
        // (FieldValidationException.Field = Code / Name / Extra), so it is shown under it.
        private void Validate(MasterDefinition def, IMasterTable table, MasterEntry entry)
        {
            entry.Code = entry.Code?.Trim();
            entry.Name = entry.Name?.Trim();
            entry.Extra = string.IsNullOrWhiteSpace(entry.Extra) ? null : entry.Extra.Trim();

            // Code
            if (string.IsNullOrEmpty(entry.Code))
            {
                throw Field(nameof(MasterEntry.Code), _L["{0} is required.", _L[def.CodeLabel]].Value);
            }

            CheckLength(table, def.CodeProperty, nameof(MasterEntry.Code), def.CodeLabel, def.CodeMaxLength, entry.Code);

            if (!entry.IsEdit && !CodePattern.IsMatch(entry.Code))
            {
                throw Field(nameof(MasterEntry.Code),
                    _L["{0} can contain only letters, numbers, \"-\" and \"_\".", _L[def.CodeLabel]].Value);
            }

            // Name
            if (string.IsNullOrEmpty(entry.Name))
            {
                throw Field(nameof(MasterEntry.Name), _L["{0} is required.", _L[def.NameLabel]].Value);
            }

            CheckLength(table, def.NameProperty, nameof(MasterEntry.Name), def.NameLabel, def.NameMaxLength, entry.Name);

            // Extra (Brand: Prefix)
            if (def.HasExtra)
            {
                CheckLength(table, def.ExtraProperty!, nameof(MasterEntry.Extra), def.ExtraLabel!, def.ExtraMaxLength, entry.Extra);
            }
        }

        // Two limits:
        //   - the length set in MasterDefinition (the same as the text box's maxlength)
        //   - the column in the database. varchar counts bytes: a full-width (Japanese)
        //     character takes 2, so "ヨネックス" needs 10 of a varchar(40)'s 40.
        private void CheckLength(IMasterTable table, string property, string field,
                                 string label, int maxLength, string? value)
        {
            if (string.IsNullOrEmpty(value)) return;

            if (value.Length > maxLength)
            {
                throw Field(field, _L["{0} must be {1} characters or less.", _L[label], maxLength].Value);
            }

            var limit = table.Overflow(property, value);
            if (limit == null) return;

            throw Field(field, limit.CountsBytes
                ? _L["{0}: up to {1} half-width characters (full-width counts as 2).", _L[label], limit.MaxLength].Value
                : _L["{0} must be {1} characters or less.", _L[label], limit.MaxLength].Value);
        }

        private static FieldValidationException Field(string field, string message) => new(field, message);
    }
}
