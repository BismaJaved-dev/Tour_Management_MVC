using System.Web.Mvc;

namespace Tt_MVC.Controllers
{
    public class AboutController : Controller
    {
        [HttpGet]
        public ActionResult About()
        {
            ViewBag.Message = "About our travel agency and services.";
            return View();
        }
    }
}
