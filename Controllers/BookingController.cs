
using System.Linq;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class BookingController : Controller
    {
        private PaktourContext db = new PaktourContext();

        public ActionResult Booking()
        {
            var bookings = db.Bookings.ToList();
            return View(bookings);
        }
    }
}
