using App.Domain.Core.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Blogs.DTOs
{
    public class PaginatedBlogsDTO
    {
        public List<BlogDTO> Blogs { get; set; }
        public int CurrentPage { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalItems { get; set; }
    }
}
