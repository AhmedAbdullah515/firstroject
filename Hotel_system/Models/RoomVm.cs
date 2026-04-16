using System.ComponentModel.DataAnnotations;

namespace Hotel_system.Models
{
    public class RoomVm
    {
        [Key]
        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double PriceperNight { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public List<User> users { get; set; }=new List<User>();
 
    }
}
