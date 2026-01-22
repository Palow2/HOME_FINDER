using HOME_FINDER.Data;
using HOME_FINDER.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HOME_FINDER.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AgentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AgentsController(ApplicationDbContext context,
                                UserManager<IdentityUser> userManager,
                                RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Agents
        public async Task<IActionResult> Index()
        {
            var agents = await _context.Agents.ToListAsync();
            return View(agents);
        }

        // GET: Agents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var agent = await _context.Agents.FindAsync(id);
            if (agent == null) return NotFound();

            return View(agent);
        }

        // GET: Agents/Create
        public IActionResult Create() => View();

        // POST: Agents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Agent agent, string password)
        {
            ModelState.Remove("UserId");

            if (!ModelState.IsValid) return View(agent);

            // Create Identity user
            var user = new IdentityUser { UserName = agent.Email, Email = agent.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);
                return View(agent);
            }

            // Ensure Agent role
            if (!await _roleManager.RoleExistsAsync("Agent"))
                await _roleManager.CreateAsync(new IdentityRole("Agent"));

            await _userManager.AddToRoleAsync(user, "Agent");

            // Save Agent
            agent.UserId = user.Id;
            agent.Role = "Agent";
            _context.Agents.Add(agent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Agents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var agent = await _context.Agents.FindAsync(id);
            if (agent == null) return NotFound();
            return View(agent);
        }

        // POST: Agents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Agent agent)
        {
            if (id != agent.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(agent);

            try
            {
                // Get the existing agent from DB to keep UserId
                var existingAgent = await _context.Agents
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (existingAgent == null)
                    return NotFound();

                // Preserve UserId (prevent null overwrite)
                agent.UserId = existingAgent.UserId;
                agent.Role = existingAgent.Role; // optional safeguard

                _context.Update(agent);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Agents.Any(a => a.Id == agent.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }
        

        // GET: Agents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var agent = await _context.Agents.FindAsync(id);
            if (agent == null) return NotFound();

            return View(agent);
        }

        // POST: Agents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agent = await _context.Agents.FindAsync(id);
            if (agent != null)
            {
                _context.Agents.Remove(agent);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
