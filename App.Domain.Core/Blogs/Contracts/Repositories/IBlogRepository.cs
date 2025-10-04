using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Blogs.Contracts.Repositories
{
    public interface IBlogRepository
    {
        Task<TaskResult<BlogDTO>> CreateBlog(BlogDTO blogDto, CancellationToken cancellationToken);
        Task<PaginatedBlogsDTO> GetPaginatedBlogs(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null);
        Task<List<BlogDTO>> GetAllBlogsforCheckingShortKey(CancellationToken cancellationToken);
        Task<List<TagEnDTO>> GetAllTagsEn(CancellationToken cancellationToken);
        Task<List<TagFaDTO>> GetAllTagsFa(CancellationToken cancellationToken);
        Task<TaskResult<BlogDTO>> DeleteBlogById(int id, CancellationToken cancellationToken);
        Task<TaskResult<BlogDTO>> UnDeleteBlogById(int id, CancellationToken cancellationToken);
        Task<BlogDTO> GetBlogById(int id, CancellationToken cancellationToken);
        Task<TaskResult<BlogDTO>> UpdateBlog(BlogDTO blogDTO, CancellationToken cancellationToken);
    }
}
