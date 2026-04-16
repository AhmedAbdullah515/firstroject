using Hotel_system.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_system.Room_repo
{
    public class repo_Room:IRooms
    {
        Appdbcontext db;
        public repo_Room(Appdbcontext context)
        {
            db = context;
        }
        public List<Room> returnallrooms()
        {
            var rooms = db.Rooms.Include(a=>a.User).ToList();
            return rooms;
        }
        public void Createroom(Room room)
        {
            db.Rooms.Add(room);
            db.SaveChanges();
        }
        public Room Getroombyid(int roomid)
        {
            var room = db.Rooms.Find(roomid);
            return room;
        }
        public void updateroom(Room room)
        {
            db.Rooms.Update(room);
            db.SaveChanges();
        }
        public void deleteroom(int id)
        {
            var room=db.Rooms.Find(id);
            db.Remove(room);
            db.SaveChanges();
        }
    }
}
