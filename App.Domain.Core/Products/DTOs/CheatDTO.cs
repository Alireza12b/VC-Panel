using App.Domain.Core.Products.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.DTOs
{
    public class CheatDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string EnDescription { get; set; }
        public string FaDescription { get; set; }
        public string DetailsFa { get; set; }
        public string DetailsEn { get; set; }
        public int IRRFullPrice { get; set; }
        public float USDFullPrice { get; set; }
        public string ImagePath { get; set; }
        public bool IsActive { get; set; }

        public ICollection<CheatOption> CheatOptions { get; set; } = new List<CheatOption>();
    }
}
