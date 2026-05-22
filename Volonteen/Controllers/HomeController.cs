using Volonteen.Models.ViewModels;
using Volonteen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;  
using System.Linq;
using Volonteen.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace Volonteen.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class HomeController : Controller
    {
        private readonly VolonteenDbContext _context;

        public HomeController(VolonteenDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Join(string type, int id)
        {
            var key = type == "event" ? "JoinedEvents" : "JoinedFundraisings";
            var joinedIds = HttpContext.Session.GetJson<List<int>>(key) ?? new List<int>();

            if (joinedIds.Contains(id))
            {
                if (type == "event")
                {
                    var ev = _context.Events.FirstOrDefault(e => e.EventID == id);
                    ViewBag.Message = "Ви вже долучились до цієї події.";
                    return View("EventDetails", ev);
                }
                else
                {
                    var fund = _context.Fundraisings.FirstOrDefault(f => f.Id == id);
                    ViewBag.Message = "Ви вже долучились до цього збору.";
                    return View("FundraisingDetails", fund);
                }
            }
            else
            {
                joinedIds.Add(id);
                HttpContext.Session.SetJson(key, joinedIds);
                return RedirectToAction("MyJoins");
            }
        }

        public IActionResult MyJoins()
        {
            var joinedEvents = HttpContext.Session.GetJson<List<int>>("JoinedEvents") ?? new List<int>();
            var joinedFundraisings = HttpContext.Session.GetJson<List<int>>("JoinedFundraisings") ?? new List<int>();

            var events = _context.Events
                .Where(e => joinedEvents.Contains(e.EventID))
                .Include(e => e.Category)
                .ToList();

            var fundraisings = _context.Fundraisings
                .Where(f => joinedFundraisings.Contains(f.Id))
                .Include(f => f.Category)
                .ToList();

            var model = new MyJoinsViewModel
            {
                JoinedEvents = events,
                JoinedFundraisings = fundraisings
            };

            return View(model);
        }

        public IActionResult Index(string type = "events", string? category = null, int page = 1)
        {
            ViewBag.CurrentType = type;
            int pageSize = 5;

            if (type == "events")
            {
                var eventsQuery = _context.Events
                    .Include(e => e.Category)
                    .Where(e => category == null || e.Category.Name == category);

                int totalEvents = eventsQuery.Count();

                var events = eventsQuery
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var model = new EventListViewModel
                {
                    Events = events,
                    PagingInfo = new PagingInfo
                    {
                        CurrentPage = page,
                        ItemsPerPage = pageSize,
                        TotalItems = totalEvents
                    },
                    CurrentCategory = category
                };

                return View("Events", model);
            }
            else if (type == "fundraisings")
            {
                var fundraisingsQuery = _context.Fundraisings
                    .Include(f => f.Category)
                    .Where(f => category == null || f.Category.Name == category);

                int totalFundraisings = fundraisingsQuery.Count();

                var fundraisings = fundraisingsQuery
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var model = new FundraisingListViewModel
                {
                    Fundraisings = fundraisings,
                    PagingInfo = new PagingInfo
                    {
                        CurrentPage = page,
                        ItemsPerPage = pageSize,
                        TotalItems = totalFundraisings
                    },
                    CurrentCategory = category
                };

                return View("Fundraisings", model);
            }

            return NotFound();
        }
    }
}

