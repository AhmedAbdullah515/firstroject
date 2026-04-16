using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_system.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }
        [Required]
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double PriceperNight { get; set; }
        public string Status { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
       public  User User { get; set; }=new User();
        public List<Bookingrecord> booksrecord { get; set; }=new List<Bookingrecord>();
    }
}
