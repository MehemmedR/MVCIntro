using Microsoft.AspNetCore.Mvc;

namespace MVCIntro.Controllers
{
    public class HomeController: Controller
    {
        public IActionResult Index()
        {
            List<string> fruits = new List<string>()
            {
                "Apple",
                "Banana",
                "Cherry",
                "Date",
                "Elderberry",
            };


            return View(fruits);
        }
    }
}
