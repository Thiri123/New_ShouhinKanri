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

        public MasterService(IMasterRepository repo)
        {
            _repo = repo;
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
                MasterSaveResult.Inserted => $"{def.ItemName} {entry.Code} inserted successfully!",
                MasterSaveResult.Restored => $"{def.ItemName} {entry.Code} inserted successfully!",
                MasterSaveResult.Updated => $"{def.ItemName} {entry.Code} updated successfully!",
                MasterSaveResult.Duplicate => throw new ArgumentException(
                    $"{def.CodeLabel} {entry.Code} already exists. Please enter a different {def.CodeLabel}."),
                _ => throw new KeyNotFoundException($"{def.CodeLabel} {entry.Code} was not found."),
            };
        }

        public Task<bool> Delete(MasterDefinition def, string code) =>
            _repo.For(def).Delete(code);

        // Trims the input and checks it against the column sizes
        private static void Validate(MasterDefinition def, MasterEntry entry)
        {
            entry.Code = entry.Code?.Trim();
            entry.Name = entry.Name?.Trim();
            entry.Extra = string.IsNullOrWhiteSpace(entry.Extra) ? null : entry.Extra.Trim();

            if (string.IsNullOrEmpty(entry.Code))
            {
                throw new ArgumentException($"{def.CodeLabel} is required.");
            }

            if (entry.Code.Length > def.CodeMaxLength)
            {
                throw new ArgumentException($"{def.CodeLabel} must be {def.CodeMaxLength} characters or less.");
            }

            if (!entry.IsEdit && !CodePattern.IsMatch(entry.Code))
            {
                throw new ArgumentException($"{def.CodeLabel} can contain only letters, numbers, \"-\" and \"_\".");
            }

            if (string.IsNullOrEmpty(entry.Name))
            {
                throw new ArgumentException($"{def.NameLabel} is required.");
            }

            if (entry.Name.Length > def.NameMaxLength)
            {
                throw new ArgumentException($"{def.NameLabel} must be {def.NameMaxLength} characters or less.");
            }

            if (def.HasExtra && entry.Extra?.Length > def.ExtraMaxLength)
            {
                throw new ArgumentException($"{def.ExtraLabel} must be {def.ExtraMaxLength} characters or less.");
            }
        }
    }
}
