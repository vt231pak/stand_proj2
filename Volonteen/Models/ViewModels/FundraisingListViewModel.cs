using System.Collections.Generic;

namespace Volonteen.Models.ViewModels
{
    public class FundraisingListViewModel
    {
        public IEnumerable<Fundraising> Fundraisings { get; set; }
        public PagingInfo PagingInfo { get; set; }
        public string? CurrentCategory { get; set; }
    }

}
