
using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Services.Admin
{
    public interface ICatalogCheckService
    {
        Task<MCommonBrand> GetBrandNameByBrandCD(string BrandCD);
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

    }
}
