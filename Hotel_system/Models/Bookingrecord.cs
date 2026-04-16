using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_system.Models
{
    public class Bookingrecord
    {
        [Key]
        public int BookrecordId { get; set; }
        public DateOnly checkinDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int TotalPrice { get; set; }
        public string Notes { get; set; }
      
        
        public User user { get; set; } = new User();
        public int UserId { get; set; }
        public Room room { get; set; } = new Room();
        public int RoomId { get; set; }

        public int ServiceTypeID { get; set; }
        public ServiceType serviceType { get; set; } = new ServiceType();
    }
}
