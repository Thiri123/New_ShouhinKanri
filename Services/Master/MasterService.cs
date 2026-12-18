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

        // Returns the message to show; throws ArgumentException for bad input
        Task<string> Save(MasterDefinition def, MasterEntry entry);

        Task<bool> Delete(MasterDefinition def, string code);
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
            Validate(def, entry);

            var table = _repo.For(def);
            var result = entry.IsEdit ? await table.Update(entry) : await table.Insert(entry);

            return result switch
            {
                MasterSaveResult.Inserted => _L["{0} {1} inserted successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Restored => _L["{0} {1} inserted successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Updated => _L["{0} {1} updated successfully!", _L[def.ItemName], entry.Code ?? ""].Value,
                MasterSaveResult.Duplicate => throw new ArgumentException(
                    _L["{0} {1} already exists. Please enter a different {0}.", _L[def.CodeLabel], entry.Code ?? ""].Value),
                _ => throw new KeyNotFoundException(_L["{0} {1} was not found.", _L[def.CodeLabel], entry.Code ?? ""].Value),
            };
        }

        public Task<bool> Delete(MasterDefinition def, string code) =>
            _repo.For(def).Delete(code);

        // Trims the input and checks it against the column sizes
        private void Validate(MasterDefinition def, MasterEntry entry)
        {
            entry.Code = entry.Code?.Trim();
            entry.Name = entry.Name?.Trim();
            entry.Extra = string.IsNullOrWhiteSpace(entry.Extra) ? null : entry.Extra.Trim();

            if (string.IsNullOrEmpty(entry.Code))
            {
                throw new ArgumentException(_L["{0} is required.", _L[def.CodeLabel]].Value);
            }

            if (entry.Code.Length > def.CodeMaxLength)
            {
                throw new ArgumentException(_L["{0} must be {1} characters or less.", _L[def.CodeLabel], def.CodeMaxLength].Value);
            }

            if (!entry.IsEdit && !CodePattern.IsMatch(entry.Code))
            {
                throw new ArgumentException(_L["{0} can contain only letters, numbers, \"-\" and \"_\".", _L[def.CodeLabel]].Value);
            }

            if (string.IsNullOrEmpty(entry.Name))
            {
                throw new ArgumentException(_L["{0} is required.", _L[def.NameLabel]].Value);
            }

            if (entry.Name.Length > def.NameMaxLength)
            {
                throw new ArgumentException(_L["{0} must be {1} characters or less.", _L[def.NameLabel], def.NameMaxLength].Value);
            }

            if (def.HasExtra && entry.Extra?.Length > def.ExtraMaxLength)
            {
                throw new ArgumentException(_L["{0} must be {1} characters or less.", _L[def.ExtraLabel!], def.ExtraMaxLength].Value);
            }
        }
    }
}
