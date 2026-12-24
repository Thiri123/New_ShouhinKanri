using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Services.Dashboard
{
    public interface IDashboardService
    {
        Task<List<ImportHistoryRow>> GetImportHistory(DateOnly from, DateOnly to);
        Task<List<ImportLogRow>> GetImportLog(int importId);
    }

    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repo;

        public DashboardService(IDashboardRepository repo)
        {
            _repo = repo;
        }

        // from / to are whole days: from 00:00 to the end of "to"
        public Task<List<ImportHistoryRow>> GetImportHistory(DateOnly from, DateOnly to)
        {
            return _repo.GetImportHistory(from.ToDateTime(TimeOnly.MinValue), to.AddDays(1).ToDateTime(TimeOnly.MinValue));
        }

        public Task<List<ImportLogRow>> GetImportLog(int importId)
        {
            return _repo.GetImportLog(importId);
        }
    }
}
