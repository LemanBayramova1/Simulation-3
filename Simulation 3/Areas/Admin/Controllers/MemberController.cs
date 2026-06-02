using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_3.Areas.Admin.ViewModels.Member;
using Simulation_3.DAL;
using Simulation_3.Models;
using Simulation_3.Utilities;

namespace Simulation_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members
                .Include(e => e.Position)
                .ToListAsync();
            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Position = await _context.Positions.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberVm memberVM)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();

            if (memberVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "ImageFile is required");
                return View(memberVM);
            }
            else
            {
                if (!memberVM.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be an image");
                    return View(memberVM);
                }
                if (memberVM.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "ImageFile size must be 2MB");
                    return View(memberVM);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(memberVM);
            }

            Member member = new Member
            {
                Name = memberVM.Name,
                Surname = memberVM.Surname,
                Description = memberVM.Description,
                PositionId = memberVM.PositionId,
                ImageUrl = memberVM.ImageFile.SaveImage(_env, "uploads/members")
            };
            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            Member member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();
            member.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id == null) return NotFound();
            Member member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();
            member.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();

            if (id is null) return NotFound();

            Member member = await _context.Members
                .Include(e => e.Position)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (member == null) return NotFound();

            UpdateMemberVm memberVM = new UpdateMemberVm
            {
                Name = member.Name,
                Surname = member.Surname,
                Description = member.Description,
                PositionId = member.PositionId,
                ImageUrl = member.ImageUrl,
            };

            return View(memberVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateMemberVm memberVM)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(memberVM);
            }

            Member member = await _context.Members
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == memberVM.Id);

            if (member == null) return NotFound();
            member.Name = memberVM.Name;
            member.Surname = memberVM.Surname;
            member.Description = memberVM.Description;
            member.PositionId = memberVM.PositionId;
            if (memberVM.ImageFile is not null)
            {
                member.ImageUrl = memberVM.ImageFile.SaveImage(_env, "uploads/employees");
            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
