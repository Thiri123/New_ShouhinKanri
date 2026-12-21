
using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;
using System.Security.Cryptography.X509Certificates;

namespace New_ShouhinKanri.Services.Admin
{
    public interface ICatalogCheckService
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
        Task<List<MCommonBrand>> SearchBrands(string? keyword);
        Task<List<MMaker>> SearchMakers(string? keyword);
        Task<List<SupplierSearchItem>> SearchSuppliers(string? type, string? keyword);
        Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem);
        Task<List<MYear>> GetYearList();
        Task<List<MSeason>> GetSeasonList();
        Task<List<MSport>> GetSportList();
        Task<List<MSegment>> GetSegmentList();
        Task<MSport> GetSportsNameBySportCD(string SportCD);
        Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD);
    }

    public class CatalogCheckService : ICatalogCheckService
    {
        private readonly IItemImportRepository _repo;

        public CatalogCheckService(
            IItemImportRepository repo)
        {
            _repo = repo;
        }

        // ==================================
        // GET Brand By BrandCD
        // ==================================
        public async Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD)
        {
            return await _repo.GetBrandNameByBrandCD(BrandCD);
        }

        // ==================================
        // Brand search popup (max 100 rows)
        // ==================================
        public async Task<List<MCommonBrand>> SearchBrands(string? keyword)
        {
            return await _repo.SearchBrands(keyword, 100);
        }

        // ==================================
        // Maker search popup (max 100 rows)
        // ==================================
        public async Task<List<MMaker>> SearchMakers(string? keyword)
        {
            return await _repo.SearchMakers(keyword, 100);
        }

        // ==================================
        // Supplier search popup (max 100 rows): type "T" = Tennic (M_Supplier_T),
        // anything else = Capital (M_Supplier_C)
        // ==================================
        public async Task<List<SupplierSearchItem>> SearchSuppliers(string? type, string? keyword)
        {
            bool tennic = string.Equals(type, "T", StringComparison.OrdinalIgnoreCase);
            return await _repo.SearchSuppliers(tennic, keyword, 100);
        }

        // ==================================
        // GET Maker Item By MakerItem Code
        // ==================================
        public async Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix,string MakerItem)
        {
            return await _repo.GetItemListByMakerItem(BrandPrefix, MakerItem);
        }

        // ==================================
        // GET Year from M_Year
        // ==================================
        public async Task<List<MYear>> GetYearList()
        {
            return await _repo.GetYearList();
        }

        // ==================================
        // GET Season from M_Season
        // ==================================
        public async Task<List<MSeason>> GetSeasonList()
        {
            return await _repo.GetSeasonList();
        }

        // ==================================
        // Initial data import popup: 競技 (M_Sport) / 分類 (M_Segment) choices
        // ==================================
        public Task<List<MSport>> GetSportList() => _repo.GetSportList();

        public Task<List<MSegment>> GetSegmentList() => _repo.GetSegmentList();



        // ==================================
        // GET Sport Name By SportCD
        // ==================================
        public async Task<MSport> GetSportsNameBySportCD(string SportCD)
        {
            return await _repo.GetSportsNameBySportCD(SportCD);
        }

        // ==================================
        // GET Segment Name By SegementCD
        // ==================================
        public async Task<MSegment> GetSegmentNameBySegmentCD(string SegmentCD)
        {
            return await _repo.GetSegmentNameBySegmentCD(SegmentCD);
        }


    }
}
