using System.Linq;
using Volonteen.Models;

namespace Volonteen.Models
{
    public interface IDonationRepository
    {
        IQueryable<Donation> Donations { get; }

        void CreateDonation(Donation donation);
        void UpdateDonation(Donation donation);
        void DeleteDonation(Donation donation);
    }
}
