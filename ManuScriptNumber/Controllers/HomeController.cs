using ManuScriptNumber.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ManuScriptNumber.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PublicationContext _context;
        public HomeController(ILogger<HomeController> logger, PublicationContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //var userId = User.Identity.Name;  // or your custom user table ID
            //var loginUserName = User?.Identity?.Name;

            //var loginUser = await _context.Users
            //    .FirstOrDefaultAsync(u => u.UserId == loginUserName);

            //if (loginUser == null)
            //{
            //    return Unauthorized();
            //}

            //int createdById = loginUser.Id;
            //var latestRequest = await _context.CommunicationRequests
            //    //.Where(r => r.CreatedBy == userId)
            //    .OrderByDescending(r => r.CommReqId)
            //    .FirstOrDefaultAsync();

            //ViewBag.UserLatestRequest = latestRequest;

            return View();
        }
        
            public async Task<IActionResult> ViewRequest()
        {
            // Logged-in username (stored in your custom User table)
            var loginUserName = User?.Identity?.Name;

            if (string.IsNullOrEmpty(loginUserName))
                return Unauthorized();

            // Fetch logged-in user from your Users table
            var loginUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == loginUserName);

            if (loginUser == null)
                return Unauthorized();

            // Convert to DB UserId (int)
            int createdById = loginUser.Id;

            // 🔥 Get ALL Communication Requests by this user
            var userRequests = await _context.CommunicationRequests
                .Where(r => r.CreatedBy == createdById)
                .OrderByDescending(r => r.CommReqId)
                .ToListAsync();

            ViewBag.UserRequests = userRequests;

            return View(userRequests);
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
