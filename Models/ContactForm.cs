using System;
using System.ComponentModel.DataAnnotations;

namespace Tt_MVC.Models
{
    public class ContactForm
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }
    }
}
