using App.Domain.Core.Blogs.Contracts.Repositories;
using App.Domain.Core.Blogs.Contracts.Services;
using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Products.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepository;
        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<TaskResult<BlogDTO>> CreateBlog(BlogDTO blogDto, CancellationToken cancellationToken)
        {
            blogDto.PublishDate = DateTime.Now;

            blogDto.IsRemoved = false;

            var blogs = await _blogRepository.GetAllBlogsforCheckingShortKey(cancellationToken);
            blogDto.ShortKey = ShortKeyGenerator(blogs);

            var result = await _blogRepository.CreateBlog(blogDto, cancellationToken);
            return result;
        }

        public async Task<PaginatedBlogsDTO> GetPaginatedBlogs(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null)
        {
            return await _blogRepository.GetPaginatedBlogs(page, pageSize, cancellationToken, searchTerm);
        }

        public Task<List<TagEnDTO>> GetAllTagsEn(CancellationToken cancellationToken)
        {
            return _blogRepository.GetAllTagsEn(cancellationToken);
        }

        public Task<List<TagFaDTO>> GetAllTagsFa(CancellationToken cancellationToken)
        {
            return _blogRepository.GetAllTagsFa(cancellationToken);
        }

        public string ShortKeyGenerator(List<BlogDTO> blogs, int length = 4)
        {
            string key = Guid.NewGuid().ToString().Replace("-", "").Substring(0, length);
            while (blogs.Any(x => x.ShortKey == key))
            {
                key = Guid.NewGuid().ToString().Replace("-", "").Substring(0, length);
            }

            return key;
        }

        public Task<TaskResult<BlogDTO>> DeleteBlogById(int id, CancellationToken cancellationToken)
        {
            return _blogRepository.DeleteBlogById(id, cancellationToken);
        }

        public Task<TaskResult<BlogDTO>> UnDeleteBlogById(int id, CancellationToken cancellationToken)
        {
            return _blogRepository.UnDeleteBlogById(id, cancellationToken);
        }

        public Task<BlogDTO> GetBlogById(int id, CancellationToken cancellationToken)
        {
            return _blogRepository.GetBlogById(id, cancellationToken);
        }

        public async Task<TaskResult<BlogDTO>> UpdateBlog(BlogDTO blogDTO, CancellationToken cancellationToken)
        {
            blogDTO.UpdateDate = DateTime.Now;
            return await _blogRepository.UpdateBlog(blogDTO, cancellationToken);
        }
    }
}
