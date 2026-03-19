
using System.Linq;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class TourController : Controller
    {
        private PaktourContext db = new PaktourContext();

        public ActionResult Tour()
        {
            var tours = db.Tours.ToList();
            return View(tours);
        }
    }
}
