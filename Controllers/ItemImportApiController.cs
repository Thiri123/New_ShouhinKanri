using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Services.Admin;
using System.Threading.Tasks;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Controllers
{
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
