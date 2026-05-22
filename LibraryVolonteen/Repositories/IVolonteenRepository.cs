using System.Linq;

namespace Volonteen.Models
{
    public interface IVolonteenRepository
    {
        IQueryable<Event> Events { get; }
        IQueryable<Fundraising> Fundraisings { get; } 


    }
}
