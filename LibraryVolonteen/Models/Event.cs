using Volonteen.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Volonteen.Models
{
    public class Event
    {
        public int EventID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }

        [BindNever]
        public Category? Category { get; set; }
    }
}
