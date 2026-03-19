using System.Web.Mvc;

namespace Tt_MVC.Controllers
{
    public class PaymentConfirmationController : Controller
    {
        [HttpGet]
        public ActionResult PaymentConfirmation()
        {
            ViewBag.Message = "Thank you for your payment!";
            return View();
        }
    }
}
