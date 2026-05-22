using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Volonteen.Models;
using Microsoft.IdentityModel.Tokens;

namespace Volonteen.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private readonly IVolonteenRepository _repository;

        public NavigationMenuViewComponent(IVolonteenRepository repository)
        {
            _repository = repository;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _repository.Fundraisings
                .Select(f => f.Category)
                .Where(c => c != null && !string.IsNullOrEmpty(c.Name))
                .Distinct()
                .OrderBy(c => c.Name);


            string? selectedCategory = RouteData?.Values["category"]?.ToString();
            ViewBag.SelectedCategory = selectedCategory;

            return View(categories);
        }
    }
}
