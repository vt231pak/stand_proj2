using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Volonteen.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Fundraising> Fundraisings { get; set; }
        public ICollection<Event> Events { get; set; }
    }
}
