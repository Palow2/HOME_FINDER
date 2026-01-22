using HOME_FINDER.Data;
using HOME_FINDER.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HOME_FINDER.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PropertiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/properties
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var properties = await _context.Properties
                .Include(p => p.Agent)
                .Select(p => new PropertyDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Location = p.Location,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    AgentName = p.Agent.FirstName + " " + p.Agent.LastName
                })
                .ToListAsync();

            return Ok(properties);
        }

        // GET: api/properties/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Agent)
                .Where(p => p.Id == id)
                .Select(p => new PropertyDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Location = p.Location,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    AgentName = p.Agent.FirstName + " " + p.Agent.LastName
                })
                .FirstOrDefaultAsync();

            if (property == null) return NotFound();
            return Ok(property);
        }
    }
}
