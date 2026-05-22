using System.Collections.Generic;
using Volonteen.Models.ViewModels;

namespace Volonteen.Models.ViewModels
{
    public class EventListViewModel
    {
        public IEnumerable<Event> Events { get; set; }
        public PagingInfo PagingInfo { get; set; }
        public string? CurrentCategory { get; set; }
    }

}
