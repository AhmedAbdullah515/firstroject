namespace Hotel_system.Models
{
    public class BookingVM
    {
        public int ID {  get; set; }
        public DateOnly checkinDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int TotalPrice { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }
        public List<User> users { get; set; }=new List<User>();
        public int RoomId { get; set; }
        public List<Room> rooms { get; set; } =new List<Room>();
        public int ServiceTypeID { get; set; }
        public List<ServiceType> serviceTypes { get; set; }= new List<ServiceType>();

    }
}
