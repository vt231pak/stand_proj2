using System.Linq;

namespace Volonteen.Models
{
    public class EFVolonteenRepository : IVolonteenRepository
    {
        private VolonteenDbContext _context;

        public EFVolonteenRepository(VolonteenDbContext context)
        {
            _context = context;
        }

        public IQueryable<Event> Events => _context.Events;
        public IQueryable<Fundraising> Fundraisings => _context.Fundraisings;

    }
}
