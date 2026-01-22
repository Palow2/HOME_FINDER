using HOME_FINDER.Data;
using HOME_FINDER.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HOME_FINDER.Controllers
{
    [Authorize(Roles = "Agent")]
    public class PropertiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PropertiesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Properties
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var agent = await _context.Agents.FirstOrDefaultAsync(a => a.UserId == userId);
            if (agent == null) return Unauthorized();

            var properties = await _context.Properties
                .Where(p => p.AgentId == agent.Id)
                .ToListAsync();

            return View(properties);
        }

        // GET: Properties/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewData["AgentId"] = new SelectList(_context.Agents.ToList(), "Id", "FullName");
            }
            else
            {
                var userId = _userManager.GetUserId(User);
                var agent = _context.Agents.FirstOrDefault(a => a.UserId == userId);
                if (agent != null)
                {
                    ViewData["AgentId"] = new SelectList(new[] { agent }, "Id", "FullName", agent.Id);
                }
            }

            return View();
        }



        // POST: Properties/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agent")]
        public async Task<IActionResult> Create(Property property, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewData["AgentId"] = new SelectList(_context.Agents, "Id", "FullName", property.AgentId);
                return View(property);
            }

            // ✅ Handle Image Upload
            if (imageFile != null && imageFile.Length > 0)
            {
                // Make sure folder exists
                var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "properties");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // Create unique file name
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Save relative path to database
                property.ImageUrl = "/images/properties/" + fileName;
            }

            // ✅ Assign agent automatically if current user is an Agent
            var userId = _userManager.GetUserId(User);
            var currentAgent = await _context.Agents.FirstOrDefaultAsync(a => a.UserId == userId);
            if (User.IsInRole("Agent") && currentAgent != null)
            {
                property.AgentId = currentAgent.Id;
            }

            _context.Add(property);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // GET: Properties/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();
            if (User.IsInRole("Admin"))
            {
                ViewData["AgentId"] = new SelectList(_context.Agents.ToList(), "Id", "FullName", property.AgentId);
            }
            else
            {
                var userId = _userManager.GetUserId(User);
                var agent = await _context.Agents.FirstOrDefaultAsync(a => a.UserId == userId);
                if (agent != null)
                {
                    ViewData["AgentId"] = new SelectList(new[] { agent }, "Id", "FullName", property.AgentId);
                }
            }

            return View(property);
        }

        // POST: Properties/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Property property)
        {
            if (id != property.Id) return NotFound();
            if (!ModelState.IsValid) return View(property);

            var existing = await _context.Properties
                .Include(p => p.Agent)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existing == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (existing.Agent.UserId != userId && !User.IsInRole("Admin"))
                return Unauthorized();

            // ✅ Preserve AgentId for non-admins
            if (!User.IsInRole("Admin"))
                property.AgentId = existing.AgentId;

            _context.Entry(existing).CurrentValues.SetValues(property);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Properties/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            return View(property);
        }

        // POST: Properties/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Properties/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var property = await _context.Properties
                .Include(p => p.Agent) // Include Agent to display info
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (property.Agent.UserId != userId && !User.IsInRole("Admin"))
                return Unauthorized();

            return View(property);
        }

    }
}
