using System.Linq;
using Volonteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Volonteen.Models
{
    public class EFFundraisingRepository : IFundraisingRepository
    {
        private readonly VolonteenDbContext _context;

        public EFFundraisingRepository(VolonteenDbContext context)
        {
            _context = context;
        }

        public IQueryable<Fundraising> Fundraisings => _context.Fundraisings;


        public Fundraising GetById(int id)
        {
            return _context.Fundraisings
                .Include(f => f.Category)    
                .FirstOrDefault(f => f.Id == id);
        }

        public void CreateFundraising(Fundraising fundraising)
        {
            _context.Add(fundraising);
            _context.SaveChanges();
        }

        public void UpdateFundraising(Fundraising model)
        {
            var f = _context.Fundraisings.FirstOrDefault(x => x.Id == model.Id);
            if (f != null)
            {
                f.Name = model.Name;
                f.Description = model.Description;
                f.GoalAmount = model.GoalAmount;
                f.CategoryId = model.CategoryId; 

                _context.SaveChanges();
                Console.WriteLine("Зміни збережено");
            }
            else
            {
                Console.WriteLine("Не знайдено збір з Id " + model.Id);
            }
        }



        public void DeleteFundraising(Fundraising fundraising)
        {
            _context.Remove(fundraising);
            _context.SaveChanges();
        }
    }
}
