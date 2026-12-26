using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
    public class MemberShipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
