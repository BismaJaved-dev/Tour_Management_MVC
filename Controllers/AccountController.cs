using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class AccountController : Controller
    {
        private string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

}

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Please enter both username and password.";
                ViewBag.IsSuccess = false;
                return View(model);
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM signup WHERE username=@username AND password=@password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", model.Username);
                cmd.Parameters.AddWithValue("@password", model.Password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    Session["User"] = model.Username;
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Message = "Invalid username or password.";
                    ViewBag.IsSuccess = false;
                    return View(model);
                }
            }
        }
    }
}
