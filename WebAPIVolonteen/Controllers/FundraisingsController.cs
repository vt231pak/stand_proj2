using Microsoft.AspNetCore.Mvc;
using Volonteen.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebAPIVolonteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FundraisingsController : ControllerBase
    {
        private readonly IFundraisingRepository _repository;

        public FundraisingsController(IFundraisingRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var fundraisings = _repository.Fundraisings.ToList();
            return Ok(fundraisings);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var fundraising = _repository.GetById(id);
            if (fundraising == null)
                return NotFound();
            return Ok(fundraising);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Fundraising fundraising)
        {
            _repository.CreateFundraising(fundraising);
            return CreatedAtAction(nameof(GetById), new { id = fundraising.Id }, fundraising);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Fundraising fundraising)
        {
            if (id != fundraising.Id)
                return BadRequest();

            _repository.UpdateFundraising(fundraising);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var fundraising = _repository.GetById(id);
            if (fundraising == null)
                return NotFound();

            _repository.DeleteFundraising(fundraising);
            return NoContent();
        }
    }
}
    