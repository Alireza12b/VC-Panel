using App.Domain.Core.Blogs.Contracts.Repositories;
using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Blogs.Entities;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Users.DTOs;
using App.Infra.Data.SqlSer.EF.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infra.Data.Repos.EF
{
    public class BlogRepository : IBlogRepository
    {
        private readonly VCDBContext _db;
        private readonly ILogger<BlogRepository> _logger;

        public BlogRepository(VCDBContext db, ILogger<BlogRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<TaskResult<BlogDTO>> CreateBlog(BlogDTO blogDto, CancellationToken cancellationToken)
        {
            var blog = new Blog()
            {
                AuthorName = blogDto.AuthorName,
                Image = blogDto.Image,
                PublishDate = blogDto.PublishDate,
                UpdateDate = blogDto.UpdateDate,
                TitleEn = blogDto.TitleEn,
                TitleFa = blogDto.TitleFa,
                TitleInBrowserEn = blogDto.TitleInBrowserEn,
                TitleInBrowserFa = blogDto.TitleInBrowserFa,
                DescriptionEn = blogDto.DescriptionEn,
                DescriptionFa = blogDto.DescriptionFa,
                Category = blogDto.Category,
                ContextEn = blogDto.ContextEn,
                ContextFa = blogDto.ContextFa,
                ShortKey = blogDto.ShortKey,
                KeyWords = blogDto.KeyWords,
                IsRemoved = blogDto.IsRemoved,
                TagsEn = new List<TagEn>(),
                TagsFa = new List<TagFa>()
            };

            if (blogDto.TagsEn != null)
            {
                foreach (var tagDto in blogDto.TagsEn)
                {
                    var existingTag = await _db.TagsEn.FirstOrDefaultAsync(t => t.Name == tagDto.Name, cancellationToken);

                    if (existingTag != null)
                    {
                        blog.TagsEn.Add(existingTag);
                    }
                    else
                    {
                        var newTag = new TagEn()
                        {
                            Name = tagDto.Name
                        };
                        blog.TagsEn.Add(newTag);
                    }
                }
            }

            if (blogDto.TagsFa != null)
            {
                foreach (var tagDto in blogDto.TagsFa)
                {
                    var existingTag = await _db.TagsFa.FirstOrDefaultAsync(t => t.Name == tagDto.Name, cancellationToken);

                    if (existingTag != null)
                    {
                        blog.TagsFa.Add(existingTag);
                    }
                    else
                    {
                        var newTag = new TagFa()
                        {
                            Name = tagDto.Name
                        };
                        blog.TagsFa.Add(newTag);
                    }
                }
            }

            await _db.AddAsync(blog);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("New Blog added with Id : {id}, Title : {TitleEn}, by User : {AuthorName}", blog.Id, blog.TitleEn, blog.AuthorName);
                return new TaskResult<BlogDTO> { IsSuccess = true };
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in adding new blog {exeption}", ex);
                return new TaskResult<BlogDTO> { IsSuccess = false };
            }

        }

        public async Task<PaginatedBlogsDTO> GetPaginatedBlogs(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null)
        {
            var query = _db.Blogs
                .AsNoTracking()
                .Include(x => x.TagsEn)
                .Include(x => x.TagsFa)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u =>
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.TitleEn, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.TitleFa, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.Id.ToString(), $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.ShortKey, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.TitleInBrowserFa, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.TitleInBrowserEn, $"%{searchTerm}%")
                );
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var blogs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var result = new PaginatedBlogsDTO
            {
                Blogs = new List<BlogDTO>(),
                CurrentPage = page,
                ItemsPerPage = pageSize,
                TotalItems = totalItems
            };

            foreach (var blog in blogs)
            {
                var blogDto = new BlogDTO()
                {
                    Id = blog.Id,
                    TitleEn = blog.TitleEn,
                    TitleFa = blog.TitleFa,
                    TitleInBrowserEn = blog.TitleInBrowserEn,
                    TitleInBrowserFa = blog.TitleInBrowserFa,
                    AuthorName = blog.AuthorName,
                    IsRemoved = blog.IsRemoved,
                    ShortKey = blog.ShortKey,
                    Category = blog.Category,
                    DescriptionEn = blog.DescriptionEn,
                    DescriptionFa = blog.DescriptionFa,
                    ContextEn = blog.ContextEn,
                    ContextFa = blog.ContextFa,
                    Image = blog.Image,
                    KeyWords = blog.KeyWords,
                    PublishDate = blog.PublishDate,
                    TagsEn = new List<TagEnDTO>(),
                    TagsFa = new List<TagFaDTO>(),
                };

                if (blog.TagsEn != null)
                {
                    foreach (var tag in blog.TagsEn)
                    {
                        var tempTag = new TagEnDTO()
                        {
                            Name = tag.Name,
                        };
                        blogDto.TagsEn.Add(tempTag);
                    }
                }
                if (blog.TagsFa != null)
                {
                    foreach (var tag in blog.TagsFa)
                    {
                        var tempTag = new TagFaDTO()
                        {
                            Name = tag.Name,
                        };
                        blogDto.TagsFa.Add(tempTag);
                    }
                }

                result.Blogs.Add(blogDto);
            }

            return result;
        }

        public async Task<List<BlogDTO>> GetAllBlogsforCheckingShortKey(CancellationToken cancellationToken)
        {
            var blogs = await _db.Blogs.Where(x => x.IsRemoved == false).AsNoTracking().ToListAsync(cancellationToken);
            var result = new List<BlogDTO>();

            if (blogs != null)
            {
                foreach (var blog in blogs)
                {
                    var blogDto = new BlogDTO()
                    {
                        ShortKey = blog.ShortKey,
                    };
                    result.Add(blogDto);
                }

                return result;
            }
            else
            {
                return null;
            }
        }


        public async Task<List<TagEnDTO>> GetAllTagsEn(CancellationToken cancellationToken)
        {
            var tagsEn = await _db.TagsEn.AsNoTracking().ToListAsync(cancellationToken);
            var result = new List<TagEnDTO>();

            foreach (var tag in tagsEn)
            {
                var tagDto = new TagEnDTO()
                {
                    Name = tag.Name,
                };
                result.Add(tagDto);
            }

            return result;
        }

        public async Task<List<TagFaDTO>> GetAllTagsFa(CancellationToken cancellationToken)
        {
            var tagsFa = await _db.TagsFa.AsNoTracking().ToListAsync(cancellationToken);
            var result = new List<TagFaDTO>();

            foreach (var tag in tagsFa)
            {
                var tagDto = new TagFaDTO()
                {
                    Name = tag.Name,
                };
                result.Add(tagDto);
            }

            return result;
        }

        public async Task<TaskResult<BlogDTO>> DeleteBlogById(int id, CancellationToken cancellationToken)
        {
            var blog = await _db.Blogs.Where(x => x.Id == id && x.IsRemoved == false).FirstOrDefaultAsync();
            if (blog != null)
            {
                blog.IsRemoved = true;
                await _db.SaveChangesAsync();
                return new TaskResult<BlogDTO>() { IsSuccess = true };
            }
            else
            {
                return new TaskResult<BlogDTO>() { IsSuccess = false };
            }
        }

        public async Task<TaskResult<BlogDTO>> UnDeleteBlogById(int id, CancellationToken cancellationToken)
        {
            var blog = await _db.Blogs.Where(x => x.Id == id && x.IsRemoved == true).FirstOrDefaultAsync();
            if (blog != null)
            {
                blog.IsRemoved = false;
                await _db.SaveChangesAsync();
                return new TaskResult<BlogDTO>() { IsSuccess = true };
            }
            else
            {
                return new TaskResult<BlogDTO>() { IsSuccess = false };
            }
        }

        public async Task<BlogDTO> GetBlogById(int id, CancellationToken cancellationToken)
        {
            var blog = await _db.Blogs.Where(x => x.Id == id).Include(x => x.TagsFa).Include(x => x.TagsEn).FirstOrDefaultAsync();
            var blogDto = new BlogDTO()
            {
                Id = blog.Id,
                TitleFa = blog.TitleFa,
                TitleEn = blog.TitleEn,
                TitleInBrowserEn = blog.TitleInBrowserEn,
                TitleInBrowserFa = blog.TitleInBrowserFa,
                AuthorName = blog.AuthorName,
                ShortKey = blog.ShortKey,
                DescriptionEn = blog.DescriptionEn,
                DescriptionFa = blog.DescriptionFa,
                Category = blog.Category,
                ContextEn = blog.ContextEn,
                ContextFa = blog.ContextFa,
                IsRemoved = blog.IsRemoved,
                KeyWords = blog.KeyWords,
                PublishDate = blog.PublishDate,
                UpdateDate = blog.UpdateDate,
                Image = blog.Image,
                TagsEn = new List<TagEnDTO>(),
                TagsFa = new List<TagFaDTO>(),
            };

            if (blog.TagsEn != null)
            {
                foreach (var tag in blog.TagsEn)
                {
                    var tempTag = new TagEnDTO()
                    {
                        Name = tag.Name,
                    };

                    blogDto.TagsEn.Add(tempTag);
                }
            }
            if (blog.TagsFa != null)
            {
                foreach (var tag in blog.TagsFa)
                {
                    var tempTag = new TagFaDTO()
                    {
                        Name = tag.Name,
                    };

                    blogDto.TagsFa.Add(tempTag);
                }
            }

            return blogDto;
        }

        public async Task<TaskResult<BlogDTO>> UpdateBlog(BlogDTO blogDTO, CancellationToken cancellationToken)
        {
            var blog = await _db.Blogs.Where(x => x.Id == blogDTO.Id).Include(a => a.TagsEn).Include(a => a.TagsFa)
                .FirstOrDefaultAsync(cancellationToken);
            if (blog != null)
            {
                blog.TitleEn = blogDTO.TitleEn;
                blog.TitleFa = blogDTO.TitleFa;
                blog.TitleInBrowserEn = blogDTO.TitleInBrowserEn;
                blog.TitleInBrowserFa = blogDTO.TitleInBrowserFa;
                blog.DescriptionEn = blogDTO.DescriptionEn;
                blog.DescriptionFa = blogDTO.DescriptionFa;
                blog.UpdateDate = blogDTO.UpdateDate;
                blog.Image = blogDTO.Image;
                blog.Category = blogDTO.Category;
                blog.KeyWords = blogDTO.KeyWords;
                blog.ContextEn = blogDTO.ContextEn;
                blog.ContextFa = blogDTO.ContextFa;
                blog.TagsEn = new List<TagEn>();
                blog.TagsFa = new List<TagFa>();

                if (blogDTO.TagsEn != null)
                {
                    foreach (var tagDto in blogDTO.TagsEn)
                    {
                        var existingTag = await _db.TagsEn.FirstOrDefaultAsync(t => t.Name == tagDto.Name, cancellationToken);

                        if (existingTag != null)
                        {
                            blog.TagsEn.Add(existingTag);
                        }
                        else
                        {
                            var newTag = new TagEn()
                            {
                                Name = tagDto.Name
                            };
                            blog.TagsEn.Add(newTag);
                        }
                    }
                }
                if (blogDTO.TagsFa != null)
                {
                    foreach (var tagDto in blogDTO.TagsFa)
                    {
                        var existingTag = await _db.TagsFa.FirstOrDefaultAsync(t => t.Name == tagDto.Name, cancellationToken);

                        if (existingTag != null)
                        {
                            blog.TagsFa.Add(existingTag);
                        }
                        else
                        {
                            var newTag = new TagFa()
                            {
                                Name = tagDto.Name
                            };
                            blog.TagsFa.Add(newTag);
                        }
                    }
                }

                _db.Update(blog);

                try
                {
                    await _db.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Blog Updated with ID : {id}", blog.Id);
                    return new TaskResult<BlogDTO>() { IsSuccess = true };
                }
                catch (Exception ex)
                {
                    _logger.LogError("Blog Update Failed : {ex}", ex);
                    return new TaskResult<BlogDTO>() { IsSuccess = false };
                }
            }

            _logger.LogError("Blog Update Failed");
            return new TaskResult<BlogDTO>() { IsSuccess = false };
        }
    }
}
