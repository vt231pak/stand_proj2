using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Volonteen.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть суму пожертви")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сума має бути більшою за 0")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Вкажіть дату пожертви")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Оберіть збір для пожертви")]
        public int FundraisingId { get; set; }

        [ValidateNever]
        public Fundraising Fundraising { get; set; }
    }
}
