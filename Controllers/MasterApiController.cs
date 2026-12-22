using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MasterApiController : ControllerBase
    {

    }
}
