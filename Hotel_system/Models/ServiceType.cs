using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_system.Models
{
    public class ServiceType
    {
        [Key]
        public int ServiceTypeID { get; set; }
        public string ServiceName { get; set; }
        public int ServicePrice { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]

        public User User { get; set; }
        public List<Bookingrecord> bookingrecords { get; set; }=new List<Bookingrecord>();



    }
}
