using System.ComponentModel.DataAnnotations;

namespace Hotel_system.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string  Email { get; set; }
        [Required]
        [StringLength (maximumLength:50,MinimumLength =8)]
        public string Password { get; set; }

        [StringLength(maximumLength:11)]
        public string UserPhone { get; set; }
        public List<Room> rooms { get; set; }=new List<Room>();
        public List<Bookingrecord>bookingrecords { get; set; }=new List<Bookingrecord>();
        public List<ServiceType> servicetypes { get; set; } = new List<ServiceType>();

    }
}
