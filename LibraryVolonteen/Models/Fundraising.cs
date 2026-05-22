using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Volonteen.Models
{
    public class Fundraising
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть назву збору")]
        [StringLength(100, ErrorMessage = "Назва має бути не довшою за 100 символів")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введіть опис")]
        [StringLength(1000, ErrorMessage = "Опис має бути не довшим за 1000 символів")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Введіть цільову суму")]
        [Range(1, double.MaxValue, ErrorMessage = "Цільова сума має бути більшою за 0")]
        public decimal GoalAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Сума зібраних коштів не може бути від’ємною")]
        public decimal RaisedAmount { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Оберіть категорію")]
        public int? CategoryId { get; set; }

        [ValidateNever]
        public Category Category { get; set; }

        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}
