using App.Domain.Core.Products.Entities;

namespace App.Endpoints.RazorPages.ViewModels
{
    public class AddCheatVM
    {
        public string Title { get; set; }
        public string EnDescription { get; set; }
        public string FaDescription { get; set; }
        public string DetailsEn { get; set; }
        public string DetailsFa { get; set; }
        public IFormFile? Image { get; set; }
        public int IRRFullPrice { get; set; }
        public float USDFullPrice { get; set; }
        public bool IsActive { get; set; }
        public virtual List<CheatOptionVM> CheatOptions { get; set; }
    }

    public class CheatOptionVM
    {
        public string Title { get; set; }
        public int IRRPrice { get; set; }
        public float USDPrice { get; set; }
        public bool IsFree { get; set; }
    }
}
