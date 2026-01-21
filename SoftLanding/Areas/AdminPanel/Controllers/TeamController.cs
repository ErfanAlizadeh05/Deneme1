using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoftLanding.Areas.AdminPanel.ViewModels;
using SoftLanding.Data;
using SoftLanding.Models;
using SoftLanding.Models.Utilities.Extentions;
using System.Threading.Tasks;

namespace SoftLanding.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TeamController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<GetTeamVM> getTeamVMs = await _context.teams.Include(t => t.Profession).Select(t => new GetTeamVM
            {
                Name = t.Name,
                Image = t.Image,
                Descriptiom = t.Descriptiom,
                ProfessionName = t.Profession.Name
            }).ToListAsync();
            return View(getTeamVMs);
        }

        public async Task<IActionResult> Create()
        {
            CreateTeamVM createTeamVM = new()
            {
                professions = await _context.professions.ToListAsync()
            };
            return View(createTeamVM);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTeamVM createTeamVM)
        {
            if (!ModelState.IsValid) return View();
            if (!createTeamVM.Photo.ValidatorType("image/"))
            {
                ModelState.AddModelError(nameof(createTeamVM.Photo), "File type is incorrect");
                return View(createTeamVM);
            }


            bool existsprofession = _context.professions.Any(p => p.Id == createTeamVM.ProfessionID);
            if (!existsprofession)
            {
                ModelState.AddModelError(nameof(createTeamVM.ProfessionID), "Profession does not exsists");
                return View(createTeamVM);
            }
            string fileName = await createTeamVM.Photo.CreateFileAsync(_env.WebRootPath, "images");

            Team team = new()
            {
                Name = createTeamVM.Name,
                Descriptiom = createTeamVM.Descriptiom,
                Image = fileName,
                ProfessionId = createTeamVM.ProfessionID.Value
            };

            await _context.teams.AddAsync(team);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id  )
        {
            if (id is null || id < 1) return BadRequest();

            Team? existsteam = await _context.teams.Include(t => t.Profession).FirstOrDefaultAsync(t => t.Id == id);
            
            if(existsteam is null) return NotFound();

            UpdateTeamVM updateTeamVM = new()
            {
                Name = existsteam.Name,
                Description = existsteam.Descriptiom,
                ProfessionID = existsteam.ProfessionId,
                Image = existsteam.Image
            };
            return View(updateTeamVM);

        }
        public async Task<IActionResult> Update(int? id, UpdateTeamVM updateTeamVM)
        {

            if (id is null || id < 1) return BadRequest();

            Team? existsteam = await _context.teams.Include(t => t.Profession).FirstOrDefaultAsync(t => t.Id == id);

            if (existsteam is null) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(updateTeamVM);
            }

            if(updateTeamVM.Photo is not null)
            {
                if (!updateTeamVM.Photo.ValidatorType("image/*"))
                {
                    ModelState.AddModelError(nameof(UpdateTeamVM.Photo), "File type is incorect");
                    return View(updateTeamVM);
                }
            }


            bool existsprofession = _context.professions.Any(p => p.Id == updateTeamVM.ProfessionID);
            if (!existsprofession)
            {
                ModelState.AddModelError(nameof(updateTeamVM.ProfessionID), "Profession does not exsists");
                return View(updateTeamVM);
            }

            if(updateTeamVM is not null)
            {
                string fileName = await updateTeamVM.Photo.CreateFileAsync(_env.WebRootPath, "images");
            }
        }
    }
}
