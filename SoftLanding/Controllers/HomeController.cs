using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoftLanding.Data;
using SoftLanding.Models;
using SoftLanding.ViewModels;

namespace SoftLanding.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Team> teams = await _context.teams.Where(t => !t.IsDeleted).Include(t => t.Profession).ToListAsync();

            HomeVM homeVM = new()
            {
                Teams = teams
            };
            return View(homeVM);
        }
    }
}
