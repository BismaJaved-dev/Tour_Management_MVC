using System.Web.Mvc;

namespace Tt_MVC.Controllers
{
    public class RegisterController : Controller
    {
        [HttpGet]
        public ActionResult Register()
        {
            ViewBag.Message = "Create an account to book tours.";
            return View();
        }
    }
}
