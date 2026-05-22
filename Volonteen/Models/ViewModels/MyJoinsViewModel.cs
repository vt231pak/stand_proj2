using System.Collections.Generic;
using Volonteen.Models;

namespace Volonteen.Models.ViewModels
{
    public class MyJoinsViewModel
    {
        public List<Event> JoinedEvents { get; set; } = new List<Event>();
        public List<Fundraising> JoinedFundraisings { get; set; } = new List<Fundraising>();
    }
}
