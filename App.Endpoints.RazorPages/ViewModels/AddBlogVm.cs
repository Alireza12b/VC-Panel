using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Blogs.Entities;
using App.Domain.Core.Blogs.Enums;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace App.Endpoints.RazorPages.ViewModels
{
    [BindProperties]
    public class AddBlogVm
    {
        [Required(ErrorMessage = "● Main Image is Required")]
        public IFormFile Image { get; set; }


        [Required(ErrorMessage = "● This Field is Required")]
        public string TitleEn { get; set; }

        [Required(ErrorMessage = "● This Field is Required")]
        public string TitleFa { get; set; }

        public string? TitleInBrowserEn { get; set; }

        public string? TitleInBrowserFa { get; set; }

        public Category Category { get; set; }

        public string? DescriptionEn { get; set; }

        public string? DescriptionFa { get; set; }

        [Required(ErrorMessage = "● This Field is Required")]
        public required string ContextEn { get; set; }

        [Required(ErrorMessage = "● This Field is Required")]
        public required string ContextFa { get; set; }

        public string? KeyWords { get; set; }


        public virtual ICollection<string>? TagsEn { get; set; }
        public virtual ICollection<string>? TagsFa { get; set; }
    }
}
