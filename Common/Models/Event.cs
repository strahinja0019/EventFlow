using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Models
{
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Title cannot be left blank")]
        public string Title { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Description cannot be left blank")]
        public string Description { get; set; }

        public DateTime Date { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Venue cannot be left blank")]
        public string Venue { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Category cannot be left blank")]
        public string Category { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Organiser cannot be left blank")]
        public string Organiser { get; set; }

        public decimal TicketPrice { get; set; }

        public int Capacity { get; set; }

        public string? ImagePath { get; set; }
    }
}