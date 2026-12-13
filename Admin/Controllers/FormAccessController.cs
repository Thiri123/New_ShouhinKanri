using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Admin.Controllers
{
    // URL: /Admin/FormAccess
    // Views: Admin/Views/FormAccess/ (table: UserAccessProgram)
    [Route("Admin/[controller]")]
    public class FormAccessController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
