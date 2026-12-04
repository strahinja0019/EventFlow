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
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Venue { get; set; }

        public string Category { get; set; }

        public string Organiser { get; set; }

        public decimal TicketPrice { get; set; }

        public int Capacity { get; set; }

        public string? ImagePath { get; set; }
    }
}