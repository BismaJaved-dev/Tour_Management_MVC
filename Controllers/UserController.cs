
using System.Linq;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class UserController : Controller
    {
        private PaktourContext db = new PaktourContext();

        public ActionResult Index()
        {
            var users = db.Users.ToList();
            return View(users);
        }
    }
}
