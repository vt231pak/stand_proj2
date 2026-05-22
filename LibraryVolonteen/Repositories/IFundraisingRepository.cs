using System.Linq;
using Volonteen.Models;

namespace Volonteen.Models
{
    public interface IFundraisingRepository
    {
        IQueryable<Fundraising> Fundraisings { get; }  

        Fundraising GetById(int id);  

        void CreateFundraising(Fundraising fundraising);
        void UpdateFundraising(Fundraising fundraising);
        void DeleteFundraising(Fundraising fundraising);
    }
}
