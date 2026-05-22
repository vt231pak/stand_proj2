using System.Linq;
using Volonteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Volonteen.Models
{
    public class EFDonationRepository : IDonationRepository
    {
        private readonly VolonteenDbContext _context;

        public EFDonationRepository(VolonteenDbContext context)
        {
            _context = context;
        }

        public IQueryable<Donation> Donations => _context.Donations;

        public void CreateDonation(Donation donation)
        {
            _context.Donations.Add(donation);
            _context.SaveChanges();

            UpdateRaisedAmount(donation.FundraisingId);
        }

        public void UpdateDonation(Donation donation)
        {
            _context.Donations.Update(donation);
            _context.SaveChanges();

            UpdateRaisedAmount(donation.FundraisingId);
        }

        public void DeleteDonation(Donation donation)
        {
            int fundraisingId = donation.FundraisingId;

            _context.Donations.Remove(donation);
            _context.SaveChanges();

            UpdateRaisedAmount(fundraisingId);
        }

        private void UpdateRaisedAmount(int fundraisingId)
        {
            var fundraising = _context.Fundraisings
                .Include(f => f.Donations)
                .FirstOrDefault(f => f.Id == fundraisingId);

            if (fundraising != null)
            {
                fundraising.RaisedAmount = fundraising.Donations.Sum(d => d.Amount);
                _context.SaveChanges();
            }
        }
    }
}
