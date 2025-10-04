using App.Domain.Core.Blogs.Contracts.Services;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages.Admin.BlogPages
{
    [Authorize(Roles = "Admin")]
    public class ManageBlogsModel : PageModel
    {
        private readonly IBlogService _blogService;

        public ManageBlogsModel(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        public int CurrentPage { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages
        {
            get
            {
                return (int)Math.Ceiling((double)TotalItems / ItemsPerPage);
            }
        }
        public List<BlogVM> BlogVM = new List<BlogVM>();

        public async Task OnGet(CancellationToken cancellationToken, int page = 1, int pageSize = 20)
        {
            var blogDto = await _blogService.GetPaginatedBlogs(page, pageSize, cancellationToken, SearchTerm);

            foreach (var blog in blogDto.Blogs)
            {
                var blogVm = new BlogVM()
                {
                    Id = blog.Id,
                    Image = "/img/blogimgs/" + blog.Image,
                    AuthorName = blog.AuthorName,
                    Category = blog.Category,
                    TitleEn = blog.TitleEn,
                    TitleFa = blog.TitleFa,
                    TitleInBrowserEn = blog.TitleInBrowserEn,
                    TitleInBrowserFa = blog.TitleInBrowserFa,
                    ContextEn = blog.ContextEn,
                    ContextFa = blog.ContextFa,
                    DescriptionEn = blog.DescriptionEn,
                    DescriptionFa = blog.DescriptionFa,
                    IsRemoved = blog.IsRemoved,
                    KeyWords = blog.KeyWords,
                    PublishDate = blog.PublishDate,
                    UpdateDate = blog.UpdateDate,
                    ShortKey = blog.ShortKey,
                    TagsEn = new List<string>(),
                    TagsFa = new List<string>(),
                };

                if (blog.TagsEn != null)
                {
                    foreach (var tag in blog.TagsEn)
                    {
                        blogVm.TagsEn.Add(tag.Name);
                    }
                }
                if (blog.TagsFa != null)
                {
                    foreach (var tag in blog.TagsFa)
                    {
                        blogVm.TagsFa.Add(tag.Name);
                    }
                }
                
                BlogVM.Add(blogVm);
            }

            CurrentPage = blogDto.CurrentPage;
            ItemsPerPage = blogDto.ItemsPerPage;
            TotalItems = blogDto.TotalItems;
        }

        public async Task<IActionResult> OnPostDelete(int id, CancellationToken cancellationToken)
        {
            await _blogService.DeleteBlogById(id, cancellationToken);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUnDelete(int id, CancellationToken cancellationToken)
        {
            await _blogService.UnDeleteBlogById(id, cancellationToken);
            return RedirectToPage();
        }
    }
}
