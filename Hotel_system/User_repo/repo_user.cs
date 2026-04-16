using Hotel_system.Models;

namespace Hotel_system.User_repo
{
    public class repo_user:Iuser
    {
        Appdbcontext db;
        public repo_user(Appdbcontext context)
        {
            db=context;
        }
        public List<User> returnallusers()
        {
            var users=db.Users.ToList();
            return users;
        }
        public void Createuser(User user)
        {
           db.Users.Add(user);
            db.SaveChanges();
        }
        public void Updateuser(User user)
        {
            db.Users.Update(user);
            db.SaveChanges();
        }
        public void Deleteuser(int ID)
        {
            var user = db.Users.Find(ID);
            db.Users.Remove(user);
            db.SaveChanges();
        }
        public User GetUserByid(int ID)
        {
            var user=db.Users.Find(ID);
            return user;
        }
    }
}
