using System.Web.Mvc;

namespace Tt_MVC.Controllers
{
    public class GalleryController : Controller
    {
        [HttpGet]
        public ActionResult Gallery()
        {
            ViewBag.Message = "Photo gallery of destinations and tours.";
            return View();
        }
    }
}
