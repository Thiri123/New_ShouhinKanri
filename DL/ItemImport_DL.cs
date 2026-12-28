using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;
using System.Data;
using System.Data.SqlTypes;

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
        Task<List<LookupItem>> SearchLookup(string type, string? keyword, int maxRows);
        Task<MSport> GetSportsNameBySportCD(string SportCD);
        Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD);
        Task<bool> IsExistImportItem(string BrandCd, string CatalogNo);
        Task<List<MakerItemList>> SaveImportExcelData(string dtimportdata, string BrandCd, string CatalogNo);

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
            // Deleted seasons are not offered
            List<MSeason> seasonlist = await _context.MSeasons
                .Where(x => x.DeletedDateTime == null)
                .OrderBy(x => x.SeasonId).ToListAsync();
            return seasonlist;
        }


        // Lookup popup (年度 / シーズン / 競技 / 分類): code + name of one master.
        // Partial match on code or name, deleted rows hidden, sorted by code.
        // type: year (M_Year), season (M_Season), sport (M_Sport), segment (M_Segment)
        public async Task<List<LookupItem>> SearchLookup(string type, string? keyword, int maxRows)
        {
            IQueryable<LookupItem> query = type switch
            {
                "year" => _context.MYears.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.Id, Name = x.Year }),
                "season" => _context.MSeasons.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SeasonId, Name = x.SeasonName }),
                "sport" => _context.MSports.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SportCd, Name = x.SportName }),
                "segment" => _context.MSegments.AsNoTracking().Where(x => x.DeletedDateTime == null)
                    .Select(x => new LookupItem { Code = x.SegmentCd, Name = x.SegmentName }),
                _ => throw new ArgumentException("Unknown lookup type: " + type, nameof(type))
            };

            var k = keyword?.Trim();
            if (!string.IsNullOrEmpty(k))
            {
                query = query.Where(x => x.Code.Contains(k) || (x.Name != null && x.Name.Contains(k)));
            }

            return await query.OrderBy(x => x.Code)
                              .Take(maxRows)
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

        public async Task<bool> IsExistImportItem(string BrandCd, string CatalogNo)
        {
            TImport importitem = await _context.TImports.Where(x => x.BrandCd == BrandCd && x.CatalogNo == CatalogNo).SingleOrDefaultAsync();
            if (importitem == null)
                return false;
            else
                return true;
        }

        public async Task<List<MakerItemList>> SaveImportExcelData(string importxml, string BrandCd, string CatalogNo)
        {
            var xmlParam = new SqlParameter("@XmlData", SqlDbType.Xml)
            {
                Value = importxml
            };
            var BCD = new SqlParameter("@BrandCD", SqlDbType.VarChar)
            {
                Value = BrandCd
            };
            var CNO = new SqlParameter("@CatalogNo", SqlDbType.VarChar)
            {
                Value = CatalogNo
            };

            List<MakerItemList> makeritemlist= await _context.Database.SqlQueryRaw<MakerItemList>(
                $"EXEC Import_MakerItem_Save @XmlData,@BrandCD,@CatalogNo",
                xmlParam,
                BCD,
                CNO).ToListAsync();

            return makeritemlist;
        }


    }
}
