using System.ComponentModel.DataAnnotations;

namespace Hotel_system.Models
{
    public class serviceTypeVM
    {
        [Key]
        public int Id {  get; set; }
        public string ServiceName { get; set; }
        public int ServicePrice { get; set; }
        public int UserId { get; set; }
        public List<User> users { get; set; }=new List<User>();

    }
}
