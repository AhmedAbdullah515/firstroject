using Hotel_system.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_system.Bookrecord_repo
{
    public class repo_bookingrecord:Ibookrecord
    {
        Appdbcontext db;
        public repo_bookingrecord(Appdbcontext context)
        {
         db=context;   
        }
        public List<Bookingrecord> returnallbookrecords()
        {
            var bookings=db.Bookingrecords.Include(a=>a.user).Include(b=>b.room).Include(e=>e.serviceType).ToList();
            return bookings;
        }
        public void createbookrecord(Bookingrecord bookingrecord)
        {
            var bookrecord=db.Bookingrecords.Add(bookingrecord);
            db.SaveChanges();
        }

        public Bookingrecord GetBookingrecordbyid(int id)
        {
            var book = db.Bookingrecords.Find(id);
            return book;
        }
    }
}
