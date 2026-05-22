using Volonteen.Models;
using Volonteen.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Volonteen.Controllers
{
    [Authorize(Roles = "Admin")]

    public class FundraisingController : Controller
    {
        private readonly IFundraisingRepository _fundraisingRepository;
        private readonly VolonteenDbContext _context;

        private readonly ILogger<FundraisingController> _logger;

        public FundraisingController(
            IFundraisingRepository fundraisingRepository,
            VolonteenDbContext context,
            ILogger<FundraisingController> logger)
        {
            _fundraisingRepository = fundraisingRepository;
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var fundraisings = _fundraisingRepository.Fundraisings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var totalItems = _fundraisingRepository.Fundraisings.Count();

            var model = new FundraisingListViewModel
            {
                Fundraisings = fundraisings,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = totalItems
                },
                CurrentCategory = null
            };

            return View(model); 
        }

        public IActionResult CreateFundraising()
        {
            ViewBag.Categories = _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateFundraising(Fundraising model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    })
                    .ToList();

                return View(model);
            }

            _fundraisingRepository.CreateFundraising(model);
            return RedirectToAction("Index", "Fundraising");
        }




        public IActionResult EditFundraising(int id)
        {
            var fundraising = _fundraisingRepository.GetById(id);
            if (fundraising == null)
                return NotFound();

            ViewBag.Categories = _context.Categories.ToList();

            return View(fundraising);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditFundraising(Fundraising model)
        {
            var existingFundraising = _fundraisingRepository.GetById(model.Id);
            if (existingFundraising == null)
                return NotFound();

            if (model.GoalAmount < existingFundraising.RaisedAmount)
            {
                ModelState.AddModelError("GoalAmount", "Цільова сума не може бути меншою за вже зібрану.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(model);
            }

            existingFundraising.Name = model.Name;
            existingFundraising.Description = model.Description;
            existingFundraising.GoalAmount = model.GoalAmount;
            existingFundraising.CategoryId = model.CategoryId;
            existingFundraising.IsActive = model.IsActive;  

            _fundraisingRepository.UpdateFundraising(existingFundraising);

            return RedirectToAction("Index", "Fundraising");
        }



        public IActionResult Details(int id)
        {
            var fundraising = _fundraisingRepository.GetById(id);
            if (fundraising == null)
                return NotFound();
            return View("DetailsFundraising", fundraising);
        }

        public IActionResult DeleteFundraising(int id)
        {
            var fundraising = _fundraisingRepository.GetById(id);
            if (fundraising == null)
                return NotFound();
            return View(fundraising);
        }

        [HttpPost, ActionName("DeleteFundraising")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteFundraisingConfirmed(int id)
        {
            var fundraising = _fundraisingRepository.GetById(id);
            if (fundraising != null)
                _fundraisingRepository.DeleteFundraising(fundraising);
            return RedirectToAction("Index", "Fundraising");
        }

        public IActionResult DetailsFundraising(int id)
        {
            var fundraising = _fundraisingRepository.GetById(id);
            if (fundraising == null)
                return NotFound();
            return View(fundraising);
        }
    }
}