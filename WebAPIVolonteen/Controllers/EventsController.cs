using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volonteen.Models;
using System.Linq;
using Volonteen;
using Microsoft.AspNetCore.Authorization;

namespace WebAPIVolonteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly VolonteenDbContext _context;

        public EventsController(VolonteenDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var events = _context.Events.ToList();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.EventID == id);
            if (ev == null)
                return NotFound();
            return Ok(ev);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] Event model)

        {
            _context.Events.Add(model);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = model.EventID }, model);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Event ev)
        {
            if (id != ev.EventID)
                return BadRequest();

            _context.Entry(ev).State = EntityState.Modified;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.EventID == id);
            if (ev == null)
                return NotFound();

            _context.Events.Remove(ev);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
