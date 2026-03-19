using System;
using System.ComponentModel.DataAnnotations;

namespace Tt_MVC.Models
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }
        public string Destination { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
