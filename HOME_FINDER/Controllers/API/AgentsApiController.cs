using HOME_FINDER.Data;
using HOME_FINDER.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HOME_FINDER.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AgentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/agents
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var agents = await _context.Agents
                .Select(a => new AgentDto
                {
                    Id = a.Id,
                    FullName = a.FirstName + " " + a.LastName,
                    Email = a.Email,
                    PhoneNumber = a.PhoneNumber
                })
                .ToListAsync();

            return Ok(agents);
        }

        // GET: api/agents/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var agent = await _context.Agents
                .Where(a => a.Id == id)
                .Select(a => new AgentDto
                {
                    Id = a.Id,
                    FullName = a.FirstName + " " + a.LastName,
                    Email = a.Email,
                    PhoneNumber = a.PhoneNumber
                })
                .FirstOrDefaultAsync();

            if (agent == null) return NotFound();
            return Ok(agent);
        }
    }
}
