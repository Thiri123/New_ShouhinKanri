using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using New_ShouhinKanri.Services.Auth;

namespace New_ShouhinKanri.Filters
{
    // ==========================================================
    // SERVER CHECK: runs before every controller action (registered in Program.cs)
    //
    // Order for each request:
    //   1. UseAuthentication / UseAuthorization (Program.cs): not logged in -> Login page,
    //      admin page without the admin role -> Access Denied
    //   2. This filter: the user must have the form in Form Access
    //   3. The action
    //
    // No access -> ForbidResult: the Access Denied page, or 403 for /api/... (Program.cs).
    // ==========================================================
    public class FormAccessFilter : IAsyncAuthorizationFilter
    {
        private readonly IFormAccessChecker _checker;

        public FormAccessFilter(IFormAccessChecker checker)
        {
            _checker = checker;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var metadata = context.ActionDescriptor.EndpointMetadata;

            // Open pages (Login, Access Denied, Error)
            if (metadata.OfType<IAllowAnonymous>().Any()) return;

            // Pages every logged-in user can open (Dashboard, Logout)
            if (metadata.OfType<SkipFormAccessAttribute>().Any()) return;

            // Not logged in: step 1 already sends the user to the Login page
            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true) return;

            // The form to check: [FormAccess("/...")] if present (the action's wins
            // over the controller's), otherwise the request URL
            var path = metadata.OfType<FormAccessAttribute>().LastOrDefault()?.Path
                       ?? context.HttpContext.Request.Path.Value;

            var access = await _checker.GetAccess(user);
            if (!access.CanOpen(path))
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
