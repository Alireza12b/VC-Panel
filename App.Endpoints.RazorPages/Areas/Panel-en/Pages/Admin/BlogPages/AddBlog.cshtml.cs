using App.Domain.AppServices;
using App.Domain.Core.Blogs.Contracts.Services;
using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.Contracts.Services;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin")]
    public class AddBlogModel : PageModel
    {
        public AddBlogVm AddBlogVm;

        private readonly IBlogService _blogService;
        private readonly IUserAppServices _userServices;

        public AddBlogModel(IBlogService blogService, IUserAppServices userServices)
        {
            _blogService = blogService;
            _userServices = userServices;
        }

        public IEnumerable<TagEnDTO> TagEnDTOs { get; set; }
        public IEnumerable<TagFaDTO> TagFaDTOs { get; set; }

        public async Task OnGet(CancellationToken cancellationToken)
        {
            TagEnDTOs = await _blogService.GetAllTagsEn(cancellationToken);
            TagFaDTOs = await _blogService.GetAllTagsFa(cancellationToken);
        }

        public async Task<IActionResult> OnPostAddBlog(AddBlogVm addBlogVm, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var author = await _userServices.GetUserByIdAsync(Guid.Parse(authorId), cancellationToken);

                var blog = new BlogDTO()
                {
                    AuthorName = author.ShowName,
                    TitleEn = addBlogVm.TitleEn,
                    TitleFa = addBlogVm.TitleFa,
                    TitleInBrowserEn = addBlogVm.TitleInBrowserEn,
                    TitleInBrowserFa = addBlogVm.TitleInBrowserFa,
                    DescriptionEn = addBlogVm.DescriptionEn,
                    DescriptionFa = addBlogVm.DescriptionFa,
                    KeyWords = addBlogVm.KeyWords,
                    Category = addBlogVm.Category,
                    ContextEn = addBlogVm.ContextEn,
                    ContextFa = addBlogVm.ContextFa,
                    TagsEn = new List<TagEnDTO>(),
                    TagsFa = new List<TagFaDTO>()
                };

                if (addBlogVm.TagsEn != null)
                {
                    foreach (var tag in addBlogVm.TagsEn)
                    {
                        var tagdto = new TagEnDTO()
                        {
                            Name = tag
                        };
                        blog.TagsEn.Add(tagdto);
                    }
                }

                if (addBlogVm.TagsFa != null)
                {
                    foreach (var tag in addBlogVm.TagsFa)
                    {
                        var tagdto = new TagFaDTO()
                        {
                            Name = tag
                        };
                        blog.TagsFa.Add(tagdto);
                    }
                }

                if (addBlogVm.Image != null)
                {
                    var imageResponse = await ImageUploader.UploadProcess(addBlogVm.Image, "blogimgs");
                    if (imageResponse.IsSuccess)
                    {
                        blog.Image = imageResponse.Path;
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, imageResponse.MessageEn);
                    }
                }

                var result = await _blogService.CreateBlog(blog, cancellationToken);

                if (result.IsSuccess)
                {
                    TempData["succResult"] = "Blog posted successfully";
                }
                else
                {
                    TempData["failResult"] = "Blog failed to post";
                }
            }


            return default;
        }
    }
}
