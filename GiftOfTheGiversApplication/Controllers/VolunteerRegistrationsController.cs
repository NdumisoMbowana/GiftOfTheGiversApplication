using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GiftOfTheGiversApplication.Data;
using GiftOfTheGiversApplication.Models;
using Microsoft.AspNetCore.Identity;

namespace GiftOfTheGiversApplication.Controllers
{
    public class VolunteerRegistrationsController : Controller
    {
        private readonly WebsiteDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VolunteerRegistrationsController(WebsiteDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: VolunteerRegistrations
        public async Task<IActionResult> Index()
        {
            var websiteDbContext = _context.VolunteerRegistrations.Include(v => v.Project).Include(v => v.User);
            return View(await websiteDbContext.ToListAsync());
        }

        // GET: VolunteerRegistrations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerRegistration = await _context.VolunteerRegistrations
                .Include(v => v.Project)
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.RegId == id);
            if (volunteerRegistration == null)
            {
                return NotFound();
            }

            return View(volunteerRegistration);
        }

        // GET: VolunteerRegistrations/Create
        public IActionResult Create()
        {
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "Name");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email");
            return View();
        }

        // POST: VolunteerRegistrations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegId,UserId,ProjectId,Availability")] VolunteerRegistration volunteerRegistration)
        {
            var userloggedIn = await _userManager.GetUserAsync(User);
            GiftOfTheGiversApplication.Models.User user = _context.Users.FirstOrDefault(u => u.Email == userloggedIn.Email);
            volunteerRegistration.User = user;
            volunteerRegistration.UserId = user.UserId;
            _context.Add(volunteerRegistration);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            
        }

        // GET: VolunteerRegistrations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerRegistration = await _context.VolunteerRegistrations.FindAsync(id);
            if (volunteerRegistration == null)
            {
                return NotFound();
            }
            ViewData["ProjectId"] = new SelectList(_context.Projects, "ProjectId", "Name", volunteerRegistration.ProjectId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", volunteerRegistration.UserId);
            return View(volunteerRegistration);
        }

        // POST: VolunteerRegistrations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RegId,UserId,ProjectId,Availability")] VolunteerRegistration volunteerRegistration)
        {
            if (id != volunteerRegistration.RegId)
            {
                return NotFound();
            }

            var userloggedIn = await _userManager.GetUserAsync(User);
            GiftOfTheGiversApplication.Models.User user = _context.Users.FirstOrDefault(u => u.Email == userloggedIn.Email);
            volunteerRegistration.User = user;
            volunteerRegistration.UserId = user.UserId;

            try
                {
                    _context.Update(volunteerRegistration);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VolunteerRegistrationExists(volunteerRegistration.RegId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
        }

        // GET: VolunteerRegistrations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerRegistration = await _context.VolunteerRegistrations
                .Include(v => v.Project)
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.RegId == id);
            if (volunteerRegistration == null)
            {
                return NotFound();
            }

            return View(volunteerRegistration);
        }

        // POST: VolunteerRegistrations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var volunteerRegistration = await _context.VolunteerRegistrations.FindAsync(id);
            if (volunteerRegistration != null)
            {
                _context.VolunteerRegistrations.Remove(volunteerRegistration);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VolunteerRegistrationExists(int id)
        {
            return _context.VolunteerRegistrations.Any(e => e.RegId == id);
        }
    }
}
