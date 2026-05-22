using Volonteen.Models;

namespace Volonteen.Models.ViewModels
{
    public class DonationListViewModel
    {
        public IEnumerable<Donation> Donations { get; set; } = Enumerable.Empty<Donation>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
        public string? CurrentFundraisingName { get; set; }
    }
}
