using App.Domain.Core.Blogs.Entities;
using App.Domain.Core.Blogs.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Blogs.DTOs
{
    public class BlogDTO
    {
        public int Id { get; set; }
        public string Image { get; set; }
        public string TitleEn { get; set; }
        public string TitleFa { get; set; }
        public string? TitleInBrowserEn { get; set; }
        public string? TitleInBrowserFa { get; set; }
        public Category Category { get; set; }
        public string? DescriptionEn { get; set; }
        public string? DescriptionFa { get; set; }
        public string ContextEn { get; set; }
        public string ContextFa { get; set; }
        public string? KeyWords { get; set; }
        public string AuthorName { get; set; }
        public string ShortKey { get; set; }
        public DateTime PublishDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsRemoved { get; set; }

        public virtual ICollection<TagEnDTO> TagsEn { get; set; }
        public virtual ICollection<TagFaDTO> TagsFa { get; set; }
    }
}
