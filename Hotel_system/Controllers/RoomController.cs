using Hotel_system.Models;
using Hotel_system.Room_repo;
using Hotel_system.User_repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_system.Controllers
{
    public class RoomController : Controller
    {
        private readonly IRooms _repo;
        private readonly Iuser user_repo;
        public RoomController(IRooms context,Iuser user)
        {
            _repo = context;
            user_repo = user;
        }
        // GET: RoomController
        public ActionResult Index()
        {
            var room = _repo.returnallrooms();

            return View(room);
        }

        // GET: RoomController/Details/5
        public ActionResult Details(int id)
        {
            var room=_repo.Getroombyid(id);
            if (room == null)
            {
                return NotFound();
            }
            return View(room);
        }

        // GET: RoomController/Create
        public ActionResult Create()
        {
            var vm = new RoomVm
            {
                users = user_repo.returnallusers()
            };
            return View(vm);
        }

        // POST: RoomController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RoomVm vm)
        {
            var room = new Room
            {
                RoomNumber = vm.RoomNumber,
                Status = vm.Status,
                UserId = vm.UserId,
                PriceperNight = vm.PriceperNight,
                RoomType = vm.RoomType,
            };
            _repo.Createroom(room);
            return RedirectToAction("Index");
        }

        // GET: RoomController/Edit/5
        public ActionResult Edit(int id)
        {
            var room = _repo.Getroombyid(id);
            if (room == null)
            {
                return NotFound();
            }
            var vm = new RoomVm
            {
                Status = room.Status,
                RoomType = room.RoomType,
                UserId = room.UserId,
                PriceperNight = room.PriceperNight,
                RoomNumber = room.RoomNumber,
            };
            return View(vm);
        }

        // POST: RoomController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id,RoomVm vm)
        {
           var room= _repo.Getroombyid(id);
            if (room == null)
            {
                return NotFound();
            }
            vm.RoomNumber = room.RoomNumber;
            vm.Status = room.Status;
            vm.RoomType = room.RoomType;
            vm.PriceperNight = room.PriceperNight;
            _repo.updateroom(room);
            return RedirectToAction("Index");
        }

        // GET: RoomController/Delete/5
        public ActionResult Delete(int id)
        {
            var user=_repo.Getroombyid(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: RoomController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult Deletee(int id)
        {
            var room= _repo.Getroombyid(id);
            if (room == null) 
            {
                return NotFound();
            }
            _repo.deleteroom(id);
            return RedirectToAction("Index");
        }
    }
}
