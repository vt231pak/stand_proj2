using Volonteen.Models;
using Volonteen.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Volonteen.Controllers
{
    [Authorize(Roles = "Admin")]
    
    public class DonationController : Controller
    {
        private readonly IDonationRepository _donationRepository;
        private readonly VolonteenDbContext _context;

        public DonationController(IDonationRepository donationRepository, VolonteenDbContext context)
        {
            _donationRepository = donationRepository;
            _context = context;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var donations = _donationRepository.Donations
                .Include(d => d.Fundraising)
                .OrderByDescending(d => d.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var totalItems = _donationRepository.Donations.Count();

            var model = new DonationListViewModel
            {
                Donations = donations,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = totalItems
                }
            };

            return View("~/Views/Donation/Index.cshtml", model);
        }

        public IActionResult Create()
        {
            ViewBag.Fundraisings = _context.Fundraisings.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Donation donation)
        {
            if (ModelState.IsValid)
            {
                _donationRepository.CreateDonation(donation);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Fundraisings = _context.Fundraisings.ToList();
            return View(donation);
        }

        public IActionResult Edit(int id)
        {
            var donation = _donationRepository.Donations.FirstOrDefault(d => d.Id == id);
            if (donation == null)
            {
                return NotFound();
            }
            ViewBag.Fundraisings = _context.Fundraisings.ToList();
            return View(donation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Donation donation)
        {
            if (ModelState.IsValid)
            {
                var exists = _donationRepository.Donations.Any(d => d.Id == donation.Id);
                if (!exists)
                {
                    return NotFound();
                }

                _donationRepository.UpdateDonation(donation);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Fundraisings = _context.Fundraisings.ToList();
            return View(donation);
        }

        public IActionResult Delete(int id)
        {
            var donation = _donationRepository.Donations
                .Include(d => d.Fundraising)
                .FirstOrDefault(d => d.Id == id);

            if (donation == null)
            {
                return NotFound();
            }
            return View(donation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var donation = _donationRepository.Donations.FirstOrDefault(d => d.Id == id);
            if (donation == null)
            {
                return NotFound();
            }
            _donationRepository.DeleteDonation(donation);
            return RedirectToAction(nameof(Index));
        }

    }
}
