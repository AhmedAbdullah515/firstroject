using Hotel_system.Models;

namespace Hotel_system.Room_repo
{
    public interface IRooms
    {
        public List<Room> returnallrooms();
        public void Createroom(Room room);
        public Room Getroombyid(int roomid);
        public void updateroom(Room room);
        public void deleteroom(int id);
    }
}
