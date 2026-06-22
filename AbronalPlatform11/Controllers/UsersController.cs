using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq; // ይህንን ማከል አትርሳ

namespace AbronalPlatform11.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        // 1. UserManager-ን እዚህ ጋር አውጅ
        private readonly UserManager<IdentityUser> _userManager;

        // 2. Constructor ውስጥ አስተላልፈህ (Inject) አድርገው
        public UsersController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            // አሁን _userManager እዚህ ጋር ይሰራል
            var users = _userManager.Users.ToList();
            return View("../Admin/ListUsers", users);
        }
    }
}
