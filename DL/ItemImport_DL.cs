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
        Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem);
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

        public async Task<List<MakerItemList>> GetItemListByMakerItem(string BrandPrefix, string MakerItem)
        {
            List<MakerItemList> makeritemlist = await _context.Database.SqlQuery<MakerItemList>($"EXEC M_CommonITEM_SelectByMakerItem @BrandPrefix={BrandPrefix},@MakerItem={MakerItem}").ToListAsync();
            return makeritemlist;
        }

    }
}
