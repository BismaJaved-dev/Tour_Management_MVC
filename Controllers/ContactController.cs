using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using Tt_MVC.Models;

namespace Tt_MVC.Controllers
{
    public class ContactController : Controller
    {
        private string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Contact(ContactForm model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Please fill out the form correctly.";
                ViewBag.IsSuccess = false;
                return View(model);
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"INSERT INTO contactMessage
                                     (Name, Email, Phone, Subject, Message, SubmissionDate)
                                     VALUES 
                                     (@Name, @Email, @Phone, @Subject, @Message, @SubmissionDate)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    cmd.Parameters.AddWithValue("@Subject", model.Subject);
                    cmd.Parameters.AddWithValue("@Message", model.Message);
                    cmd.Parameters.AddWithValue("@SubmissionDate", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ViewBag.Message = "Message submitted successfully!";
                ViewBag.IsSuccess = true;
                ModelState.Clear();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
                ViewBag.IsSuccess = false;
                return View(model);
            }
        }
    }
}
