using Microsoft.AspNetCore.Mvc;
using WebAppMVC89.Models;

namespace WebAppMVC89.Controllers
{
    public class UsersOpsController : Controller
    {

        public readonly Appdb db;       
        public UsersOpsController()
        {
            db = new Appdb();
        }       

        [HttpGet]
        public IActionResult AddUsers()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddUsers(UsersModel data)
        {
            // db
            //ef core classes & method
            db.Users.Add(data);
            db.SaveChanges();
            return View();
        }
    }
}
