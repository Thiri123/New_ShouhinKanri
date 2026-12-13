using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Admin.Controllers
{
    // URL: /Admin/FormList
    // Views: Admin/Views/FormList/ (table: M_Program)
    [Route("Admin/[controller]")]
    public class FormListController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
