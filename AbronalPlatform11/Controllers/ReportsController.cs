using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbronalPlatform11.Controllers
{
    [Authorize(Roles = "Admin")] // አድሚን ብቻ እንዲያይ
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}