using AbronalPlatform11.Models;
using AbronalPlatform11.Data;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization; 
using System.Linq;
using System.Security.Claims;


namespace AbronalPlatform11.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // አድሚን መሆኑን ያረጋግጣል
            if (User.IsInRole("Admin"))
            {
                // የጠቅላላ ሲስተሙን መረጃ ይልካል
                ViewBag.ProjectCount = _context.Projects?.Count() ?? 0 ;
                ViewBag.TicketCount = _context.Tickets?.Count() ?? 0; 
                ViewBag.ClientCount = _context.Users?.Count() ?? 0; 
            }
            // ተጠቃሚ ከሆነ የራሱን መረጃ ብቻ ይልካል
            else if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userEmail = User.Identity.Name;
                ViewBag.UserProjectCount = _context.Projects?.Count(p => p.AssignedTo == userEmail) ?? 0;
                ViewBag.UserTicketCount = _context.Tickets?.Count(t => t.AssignedTo == userEmail) ?? 0;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}