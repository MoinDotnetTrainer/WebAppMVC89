using Microsoft.AspNetCore.Mvc;
using WebAppMVC89.Models;

namespace WebAppMVC89.Controllers
{
    public class DemoController : Controller
    {
        //method  --> task

        //Action method --> will do extra task
        //void
        public IActionResult GetTime()
        {
            TempData["Time"] = System.DateTime.Now.ToString("hh:mm:ss tt");
            return View();
        }

        public IActionResult Add()
        {
            int x = 345, y = 45, z;
            z = x + y;
            TempData["res"] = z;
            return View();
        }

        [HttpGet]  // form load , page load , onget
        public IActionResult Sub()
        {
            TempData["res"] = "No res on load";
            return View();
        }

        [HttpPost] // onclick
        public IActionResult Sub(int x, int y)
        {
            int z = x - y;
            TempData["res"] = "Res On click:" + z;
            return View();
        }


        [HttpGet]
        public IActionResult Div() {
            return View();
        }

        [HttpPost]

        public IActionResult Div(Myvalues data)
        {
            int z = data.x / data.y;
            TempData["res"] = z;
            return View();
        }
    }
}