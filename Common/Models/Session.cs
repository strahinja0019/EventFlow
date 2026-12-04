using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Models
{
    //Models will be the data containers/ define the data
    //Models will be used to design the database
    public class Session
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Title { get; set; }

        public string Speaker { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Room { get; set; }



        //foreign key
        [ForeignKey("Event")]
        public int EventId { get; set; }

        //navigational property
        public virtual Event Event { get; set; }
    }
}