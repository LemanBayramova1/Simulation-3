using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_3.DAL;
using Simulation_3.Models;

namespace Simulation_3.Controllers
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
            List<Member> members = await _context.Members
                 .Include(m => m.Position)
                 .ToListAsync();
            return View(members);
        }
        public async Task<IActionResult> Details(int? id)
        {
            Member member = await _context.Members
                .Include(m => m.Position)
                .FirstOrDefaultAsync(member => member.Id == id);

            return View(member);

        }
    }
}
