using Hotel_system.Models;
using Hotel_system.User_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_system.Controllers
{
    public class UserController : Controller
    {
        private readonly Iuser _repo;
        public UserController(Iuser Context)
        {
            _repo = Context;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var user = _repo.returnallusers();
            return View(user);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var user=_repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            return View(user);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            _repo.Createuser(user);
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var user= _repo.GetUserByid(id);
            if (user == null) { return NotFound(); }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User user )
        {
           var u= _repo.GetUserByid(id);
            if (u == null) { return NotFound(); }
            u.UserName = user.UserName;
            u.UserPhone = user.UserPhone;
            u.Password = user.Password;
            u.Email = user.Email;
            
            _repo.Updateuser(u);
            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var u=_repo.GetUserByid(id);
            if (u == null)
            {
                return NotFound();
            }
            return View(u);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName ("Delete")]
        public ActionResult Deletee(int id)
        {
            var u=_repo.GetUserByid(id);
            _repo.Deleteuser(id);
            return RedirectToAction("Index");
        }
    }
}
