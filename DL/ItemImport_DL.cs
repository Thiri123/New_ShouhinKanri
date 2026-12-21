using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;

namespace New_ShouhinKanri.DL
{
    public interface IItemImportRepository
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
        Task<List<MCommonBrand>> SearchBrands(string? keyword, int maxRows);
        Task<List<MMaker>> SearchMakers(string? keyword, int maxRows);
        Task<List<SupplierSearchItem>> SearchSuppliers(bool tennic, string? keyword, int maxRows);
        Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem);
        Task<List<MYear>> GetYearList();
        Task<List<MSeason>> GetSeasonList();
        Task<List<MSport>> GetSportList();
        Task<List<MSegment>> GetSegmentList();
        Task<MSport> GetSportsNameBySportCD(string SportCD);
        Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD);

    }

    public class ItemImport_DL : IItemImportRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ShouhinKanriDbContext _context;

        public ItemImport_DL(IConfiguration configuration, ShouhinKanriDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD)
        {
            var result = await _context.MCommonBrands.Where(b => b.BrandCd == BrandCD).FirstOrDefaultAsync();
            return result;
        }

        // Brand search popup: partial match on code or name, sorted by code
        public async Task<List<MCommonBrand>> SearchBrands(string? keyword, int maxRows)
        {
            var query = _context.MCommonBrands.AsNoTracking();

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(b => b.BrandCd.Contains(k) ||
                                         (b.BrandName != null && b.BrandName.Contains(k)));
            }

            return await query.OrderBy(b => b.BrandCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        // Supplier search popup: M_Supplier_C (Capital) or M_Supplier_T (Tennic).
        // Partial match on code or name, deleted suppliers hidden, sorted by code
        public async Task<List<SupplierSearchItem>> SearchSuppliers(bool tennic, string? keyword, int maxRows)
        {
            var query = tennic
                ? _context.MSupplierTs.AsNoTracking().Where(s => s.DeletedDateTime == null)
                    .Select(s => new SupplierSearchItem { SupplierCd = s.SupplierCd, SupplierName = s.SupplierName })
                : _context.MSupplierCs.AsNoTracking().Where(s => s.DeletedDateTime == null)
                    .Select(s => new SupplierSearchItem { SupplierCd = s.SupplierCd, SupplierName = s.SupplierName });

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(s => s.SupplierCd.Contains(k) ||
                                         (s.SupplierName != null && s.SupplierName.Contains(k)));
            }

            return await query.OrderBy(s => s.SupplierCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        // Maker search popup: partial match on code or name, deleted makers hidden, sorted by code
        public async Task<List<MMaker>> SearchMakers(string? keyword, int maxRows)
        {
            var query = _context.MMakers.AsNoTracking().Where(m => m.DeletedDateTime == null);

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(m => m.MakerCd.Contains(k) ||
                                         (m.MakerName != null && m.MakerName.Contains(k)));
            }

            return await query.OrderBy(m => m.MakerCd)
                              .Take(maxRows)
                              .ToListAsync();
        }

        public async Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem)
        {
            List<MakerItemList> makeritemlist = await _context.Database.SqlQuery<MakerItemList>($"EXEC M_CommonITEM_SelectByMakerItem @BrandPrefix={BrandPrefix},@MakerItem={MakerItem}").ToListAsync();
            return makeritemlist;
        }

        public async Task<List<MYear>> GetYearList()
        {
            List<MYear> yearlist = await _context.MYears.OrderBy(m=>m.Id).ToListAsync();
            return yearlist;
        }

        public async Task<List<MSeason>> GetSeasonList()
        {
            List<MSeason> seasonlist = await _context.MSeasons.OrderBy(x => x.SeasonId).ToListAsync();
            return seasonlist;
        }


        // Initial data import popup: 競技 / 分類 choices (deleted ones hidden), sorted by code
        public async Task<List<MSport>> GetSportList()
        {
            return await _context.MSports.AsNoTracking()
                .Where(x => x.DeletedDateTime == null)
                .OrderBy(x => x.SportCd)
                .ToListAsync();
        }

        public async Task<List<MSegment>> GetSegmentList()
        {
            return await _context.MSegments.AsNoTracking()
                .Where(x => x.DeletedDateTime == null)
                .OrderBy(x => x.SegmentCd)
                .ToListAsync();
        }

        public async Task<MSport> GetSportsNameBySportCD(string SportCD)
        {
            return await _context.MSports.Where(x => x.SportCd == SportCD).SingleOrDefaultAsync();
        }

        public async Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD)
        {
            return await _context.MSegments.Where(x => x.SegmentCd == SegmentCD).SingleOrDefaultAsync();
        }

    }
}
