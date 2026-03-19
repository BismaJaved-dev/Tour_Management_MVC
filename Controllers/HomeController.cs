using System.Web.Mvc;

namespace Tt_MVC.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Home()
        {
            ViewBag.Message = "Welcome to our travel agency!";
            return View();
        }
    }
}
