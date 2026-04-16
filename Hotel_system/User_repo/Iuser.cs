using Hotel_system.Models;

namespace Hotel_system.User_repo
{
    public interface Iuser
    {
        public List<User> returnallusers();
        public void Createuser(User user);
        public void Updateuser(User user);
        public void Deleteuser(int ID);
        public User GetUserByid(int ID);

    }
}
