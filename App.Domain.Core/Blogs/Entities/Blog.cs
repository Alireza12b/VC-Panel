using App.Domain.Core.Blogs.Enums;
using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Blogs.Entities
{
    public class Blog
    {
        [Key]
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

        public virtual ICollection<TagEn> TagsEn { get; set; }
        public virtual ICollection<TagFa> TagsFa { get; set; }
    }
}
