using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;
using Microsoft.AspNetCore.Authorization;
namespace New_ShouhinKanri.Admin.Controllers
{
    // Admin only (normal users get the Access Denied page)
    [Authorize(Roles = UserRoles.AdminRole)]
    // URL: /Admin/FormAccess/...  (table: UserAccessProgram)
    // JSON only, no page of its own. Used by two popups:
    //   - Form Access popup in User Management: one user -> their forms   (/User/{userId})
    //   - User Access popup in Form List:       one form -> its users     (/Form/{formId})
    [Route("Admin/[controller]")]
    public class FormAccessController : Controller
    {
        private readonly IFormAccessService _service;
        private readonly IStringLocalizer<SharedResource> _L;

        public FormAccessController(IFormAccessService service, IStringLocalizer<SharedResource> localizer)
        {
            _service = service;
            _L = localizer;
        }

        // ==================================
        // GET: /Admin/FormAccess/Forms
        // All forms. User Management loads this once, in the background,
        // so the popup can show the names straight away.
        // ==================================
        [HttpGet("Forms")]
        public async Task<IActionResult> GetForms()
        {
            return Json(await _service.GetForms());
        }

        // ==================================
        // GET: /Admin/FormAccess/User/{userId}
        // The Form IDs the user can open (ticks in the popup)
        // ==================================
        [HttpGet("User/{userId}")]
        public async Task<IActionResult> GetUserAccess(string userId)
        {
            try
            {
                var formIds = await _service.GetGrantedFormIds(userId);
                return Json(new { userId, formIds });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ==================================
        // POST: /Admin/FormAccess/User/{userId}
        // Body: { "formIds": [1, 2, 3] }
        // Header: RequestVerificationToken (anti-forgery)
        // ==================================
        [HttpPost("User/{userId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveUserAccess(
            string userId,
            [FromBody] FormAccessSaveRequest request)
        {
            try
            {
                int count = await _service.SaveFormAccess(userId, request?.FormIds);

                return Json(new
                {
                    count,
                    message = (count == 1
                        ? _L["Form access for user {0} saved ({1} form).", userId, count]
                        : _L["Form access for user {0} saved ({1} forms).", userId, count]).Value
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = _L["An error occurred while saving form access."].Value
                });
            }
        }

        // ==================================
        // GET: /Admin/FormAccess/Form/{formId}
        // Every active user, and whether they have the form (User Access popup in Form List)
        // ==================================
        [HttpGet("Form/{formId:int}")]
        public async Task<IActionResult> GetFormUsers(int formId)
        {
            try
            {
                var users = await _service.GetFormUsers(formId);
                return Json(new { formId, users });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ==================================
        // POST: /Admin/FormAccess/Form/{formId}
        // Body: { "userIds": ["U001", "U002"] }   (admins are not sent: they open every form)
        // Header: RequestVerificationToken (anti-forgery)
        // ==================================
        [HttpPost("Form/{formId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFormUsers(
            int formId,
            [FromBody] FormUsersSaveRequest request)
        {
            try
            {
                int count = await _service.SaveFormUsers(formId, request?.UserIds);

                return Json(new
                {
                    count,
                    message = (count == 1
                        ? _L["User access for form {0} saved ({1} user).", formId, count]
                        : _L["User access for form {0} saved ({1} users).", formId, count]).Value
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = _L["An error occurred while saving user access."].Value
                });
            }
        }
    }
}
