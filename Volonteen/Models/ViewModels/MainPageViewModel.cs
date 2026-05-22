using Volonteen.Models;

namespace Volonteen.Models.ViewModels
{
    public class MainPageViewModel
    {
        public List<Fundraising> Fundraisings { get; set; } = new List<Fundraising>();
        public PagingInfo FundraisingPagingInfo { get; set; } = new PagingInfo();

        public List<Event> Events { get; set; } = new List<Event>();
        public PagingInfo EventPagingInfo { get; set; } = new PagingInfo();
    }
}
