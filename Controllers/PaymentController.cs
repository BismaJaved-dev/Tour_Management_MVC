
using System.Linq;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class PaymentController : Controller
    {
        private PaktourContext db = new PaktourContext();

        public ActionResult Index()
        {
            var payments = db.Payments.ToList();
            return View(payments);
        }
    }
}
