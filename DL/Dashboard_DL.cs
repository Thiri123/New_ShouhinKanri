using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.DL
{
    public interface IDashboardRepository
    {
        Task<List<ImportHistoryRow>> GetImportHistory(DateTime fromDate, DateTime toExclusive);
        Task<List<ImportLogRow>> GetImportLog(int importId);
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
            // (the same order is kept for equal times: newest ImportID first)
            return rows
                .OrderBy(r => r.IsCompleted)
                .ThenByDescending(r => r.IsCompleted ? r.CountedAt : r.ImportedAt)
                .ThenByDescending(r => r.ImportId)
                .ToList();
        }

        // T_ImportLog of one job, newest first, with user names from M_User
        public async Task<List<ImportLogRow>> GetImportLog(int importId)
        {
            var logs = await _context.TImportLogs.AsNoTracking()
                .Where(l => l.ImportId == importId)
                .OrderByDescending(l => l.LogDateTime)
                .ThenByDescending(l => l.LogId)
                .ToListAsync();

            var ids = logs.Select(l => l.UserId)
                .Concat(logs.Where(l => l.FromUserId != null).Select(l => l.FromUserId!))
                .Distinct()
                .ToList();
            var names = await _context.MUsers.AsNoTracking()
                .Where(u => ids.Contains(u.UserId))
                .ToDictionaryAsync(u => u.UserId, u => u.UserName);

            string Name(string? id) =>
                id == null ? "" : names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name) ? name : id;

            return logs.Select(l => new ImportLogRow
            {
                LogDateTime = l.LogDateTime,
                Action = l.Action,
                Step = l.Step,
                ToStep = l.ToStep,
                Result = l.Result,
                UserName = Name(l.UserId),
                FromUserName = l.FromUserId == null ? null : Name(l.FromUserId),
                FileName = l.FileName,
                FileVersion = l.FileVersion,
                RowCount = l.RowCount,
                ErrorCount = l.ErrorCount,
                Detail = l.Detail,
            }).ToList();
        }
    }
}
