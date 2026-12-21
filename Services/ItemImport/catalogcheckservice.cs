
using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;

namespace New_ShouhinKanri.Services.Admin
{
    public interface ICatalogCheckService
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
        Task<List<MCommonBrand>> SearchBrands(string? keyword);
        Task<List<MMaker>> SearchMakers(string? keyword);
        Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem);
        //GetItemListByMakerItem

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
        // GET Maker Item By MakerItem Code
        // ==================================
        public async Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix,string MakerItem)
        {
            return await _repo.GetItemListByMakerItem(BrandPrefix, MakerItem);
        }
    }
}
