using Hotel_system.Models;

namespace Hotel_system.Bookrecord_repo
{
    public interface Ibookrecord
    {
        public List<Bookingrecord> returnallbookrecords();
        public void createbookrecord(Bookingrecord bookingrecord);
   
        public Bookingrecord GetBookingrecordbyid(int id);
    }
}
