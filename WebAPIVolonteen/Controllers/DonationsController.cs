using Microsoft.AspNetCore.Mvc;
using Volonteen.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebAPIVolonteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DonationsController : ControllerBase
    {
        private readonly IDonationRepository _repository;

        public DonationsController(IDonationRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var donations = _repository.Donations.ToList();
            return Ok(donations);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var donation = _repository.Donations.FirstOrDefault(d => d.Id == id);
            if (donation == null)
                return NotFound();
            return Ok(donation);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Donation donation)
        {
            _repository.CreateDonation(donation);
            return CreatedAtAction(nameof(GetById), new { id = donation.Id }, donation);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Donation donation)
        {
            if (id != donation.Id)
                return BadRequest();

            _repository.UpdateDonation(donation);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var donation = _repository.Donations.FirstOrDefault(d => d.Id == id);
            if (donation == null)
                return NotFound();

            _repository.DeleteDonation(donation);
            return NoContent();
        }
    }
}
