using System.Security.Claims;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;

namespace New_ShouhinKanri.Services.Auth
{
    // ==========================================================
    // FORM ACCESS: which forms (M_Program.Path) a user can open
    //
    // Used by:
    //   - FormAccessFilter      (server check on every request)
    //   - Views/Shared/_Layout  (the menu shows only what the user can open)
    // Both ask this class, so the menu and the server check always agree.
    //
    // Rules:
    //   - Admins (Role = 1) can open every form.
    //   - Other users: the forms ticked for them in Form Access (UserAccessProgram).
    //     A form's Path covers its own URL and everything under it:
    //     "/Master/Brand" -> /Master/Brand, /Master/Brand/Save, /Master/Brand/Delete
    //
    // The database is remote, so each user's paths are kept in memory for
    // 5 minutes. Saving Form Access (Forget) or Form List (ForgetAll) clears it,
    // so changes apply on the user's next click.
    // ==========================================================
    public interface IFormAccessChecker
    {
        Task<UserFormAccess> GetAccess(ClaimsPrincipal user);

        // After a user's Form Access is saved
        void Forget(string userId);

        // After a form's Path is added, changed or deleted in Form List
        void ForgetAll();
    }

    // The forms one user can open
    public sealed class UserFormAccess
    {
        public static readonly UserFormAccess Everything = new(null);
        public static readonly UserFormAccess Nothing = new(Array.Empty<string>());

        private readonly IReadOnlyList<string>? _paths;   // null = every form (admin)

        public UserFormAccess(IReadOnlyList<string>? paths) => _paths = paths;

        public bool CanOpen(string? path)
        {
            if (_paths == null) return true;
            if (string.IsNullOrEmpty(path)) return false;

            foreach (var granted in _paths)
            {
                // Same path, or a path under it ("/Master/Brand/Save").
                // The "/" stops "/Master/Brand" from also opening "/Master/BrandX".
                if (path.Equals(granted, StringComparison.OrdinalIgnoreCase) ||
                    path.StartsWith(granted + "/", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }

    // Lets ForgetAll clear every user's entry at once (IMemoryCache has no "clear")
    public sealed class FormAccessCacheReset
    {
        private CancellationTokenSource _source = new();

        public IChangeToken Token => new CancellationChangeToken(_source.Token);

        public void Reset()
        {
            var old = Interlocked.Exchange(ref _source, new CancellationTokenSource());
            old.Cancel();
            old.Dispose();
        }
    }

    public class FormAccessChecker : IFormAccessChecker
    {
        private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(5);

        private readonly IFormAccessRepository _repo;
        private readonly IMemoryCache _cache;
        private readonly FormAccessCacheReset _reset;

        // One lookup per request: the filter and the layout share it
        private string? _currentUserId;
        private UserFormAccess? _current;

        public FormAccessChecker(IFormAccessRepository repo, IMemoryCache cache, FormAccessCacheReset reset)
        {
            _repo = repo;
            _cache = cache;
            _reset = reset;
        }

        public async Task<UserFormAccess> GetAccess(ClaimsPrincipal user)
        {
            if (user.Identity?.IsAuthenticated != true)
                return UserFormAccess.Nothing;

            if (user.IsInRole(UserRoles.AdminRole))
                return UserFormAccess.Everything;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return UserFormAccess.Nothing;

            if (_current != null && _currentUserId == userId)
                return _current;

            var access = await _cache.GetOrCreateAsync(CacheKey(userId), async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheTime;
                entry.AddExpirationToken(_reset.Token);

                var paths = await _repo.GetGrantedPaths(userId);
                return new UserFormAccess(Normalize(paths));
            });

            _currentUserId = userId;
            _current = access ?? UserFormAccess.Nothing;
            return _current;
        }

        public void Forget(string userId)
        {
            _cache.Remove(CacheKey(userId));
            if (_currentUserId == userId) _current = null;
        }

        public void ForgetAll()
        {
            _reset.Reset();
            _current = null;
        }

        private static string CacheKey(string userId) => "FormAccess:" + userId.ToUpperInvariant();

        // "/Master/Brand/" -> "/Master/Brand", "Master/Brand" -> "/Master/Brand".
        // Empty paths and "/" are dropped: "/" would otherwise open every form.
        private static List<string> Normalize(IEnumerable<string> paths) =>
            paths
                .Select(p => p.Trim().TrimEnd('/'))
                .Where(p => p.Length > 0)
                .Select(p => p.StartsWith('/') ? p : "/" + p)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
    }
}
