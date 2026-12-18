using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Services.Admin;
using System.Threading.Tasks;
using New_ShouhinKanri.Models;
using Microsoft.AspNetCore.Authorization;

namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ItemImportApiController : ControllerBase
    {
        private readonly ICatalogCheckService _service;
        public ItemImportApiController(ICatalogCheckService service)
        {
            _service = service;
        }

        [HttpGet("GetBrandNameByBrandCD")]
        public async Task<IActionResult> GetBrandNameByBrandCD(string id)
        {
            MCommonBrand brand = await _service.GetBrandNameByBrandCD(id);
            return Ok(brand);
        }

        // Brand search popup (Views/Shared/_BrandSearchModal.cshtml)
        [HttpGet("SearchBrands")]
        public async Task<IActionResult> SearchBrands(string? keyword)
        {
            var brands = await _service.SearchBrands(keyword);
            return Ok(brands.Select(b => new { b.BrandCd, b.BrandName, b.BrandPrefix }));
        }

        // Maker search popup (Views/Shared/_MakerSearchModal.cshtml)
        [HttpGet("SearchMakers")]
        public async Task<IActionResult> SearchMakers(string? keyword)
        {
            var makers = await _service.SearchMakers(keyword);
            return Ok(makers.Select(m => new { m.MakerCd, m.MakerName }));
        }

        [HttpGet("GetItemListByMakerItem")]
        public async Task<IActionResult> GetItemListByMakerItem(string brandPrefix,string makerItems)
        {
            return Ok();
            //foreach(string each in makerItems.Split(','))
            //{

            //}
            //MCommonBrand brand = await _service.GetBrandNameByBrandCD(makerItems);
            //return Ok(brand);
        }
    }
}
