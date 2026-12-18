
using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Services.Admin
{
    public interface ICatalogCheckService
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
        Task<List<MCommonBrand>> SearchBrands(string? keyword);
        Task<List<MMaker>> SearchMakers(string? keyword);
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

    }
}
