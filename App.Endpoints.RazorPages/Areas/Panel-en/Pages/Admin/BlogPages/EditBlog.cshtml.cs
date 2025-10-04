using App.Domain.AppServices;
using App.Domain.Core.Blogs.Contracts.Services;
using App.Domain.Core.Blogs.DTOs;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.UI.ViewModels;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages
{
    public class EditBlogModel : PageModel
    {
        [BindProperty]
        public EditBlogVm EditBlogViewMode { get; set; }
        BlogDTO BlogDTO;

        private readonly IBlogService _blogService;
        public EditBlogModel(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public IEnumerable<TagEnDTO> TagEnDTOs { get; set; }
        public IEnumerable<TagFaDTO> TagFaDTOs { get; set; }

        public async Task OnGet(int id, CancellationToken cancellationToken)
        {
            TagEnDTOs = await _blogService.GetAllTagsEn(cancellationToken);
            TagFaDTOs = await _blogService.GetAllTagsFa(cancellationToken);

            var blogId = id;
            BlogDTO = await _blogService.GetBlogById(id, cancellationToken);
            var blogVm = new EditBlogVm()
            {
                Id = blogId,
                TitleEn = BlogDTO.TitleEn,
                TitleFa = BlogDTO.TitleFa,
                ContextEn = BlogDTO.ContextEn,
                ContextFa = BlogDTO.ContextFa,
                TitleInBrowserEn = BlogDTO.TitleInBrowserEn,
                TitleInBrowserFa = BlogDTO.TitleInBrowserFa,
                DescriptionEn = BlogDTO.DescriptionEn,
                DescriptionFa = BlogDTO.DescriptionFa,
                KeyWords = BlogDTO.KeyWords,
                Category = BlogDTO.Category,
                ImagePath = BlogDTO.Image,
                TagsEn = new List<string>(),
                TagsFa = new List<string>(),
            };

            if (BlogDTO.TagsFa != null)
            {
                foreach (var tag in BlogDTO.TagsFa)
                {
                    blogVm.TagsFa.Add(tag.Name);
                }
            }
            if (BlogDTO.TagsEn != null)
            {
                foreach (var tag in BlogDTO.TagsEn)
                {
                    blogVm.TagsEn.Add(tag.Name);
                }
            }

            EditBlogViewMode = blogVm;
        }

        public async Task<IActionResult> OnPostUpdate(CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                string? previousImageFileName = EditBlogViewMode.ImagePath;

                var blogDto = new BlogDTO()
                {
                    Id = EditBlogViewMode.Id,
                    TitleEn = EditBlogViewMode.TitleEn,
                    TitleFa = EditBlogViewMode.TitleFa,
                    DescriptionEn = EditBlogViewMode.DescriptionEn,
                    DescriptionFa = EditBlogViewMode.DescriptionFa,
                    KeyWords = EditBlogViewMode.KeyWords,
                    Category = EditBlogViewMode.Category,
                    ContextEn = EditBlogViewMode.ContextEn,
                    ContextFa = EditBlogViewMode.ContextFa,
                    TitleInBrowserEn = EditBlogViewMode.TitleInBrowserEn,
                    TitleInBrowserFa = EditBlogViewMode.TitleInBrowserFa,
                    Image = "",
                    TagsEn = new List<TagEnDTO>(),
                    TagsFa = new List<TagFaDTO>(),
                };

                if (EditBlogViewMode.Image != null)
                {
                    var imageResponse = await ImageUploader.UploadProcess(EditBlogViewMode.Image, "blogimgs");
                    blogDto.Image = imageResponse.IsSuccess ? imageResponse.Path : "DefaultPic.png";

                    var deleteResponse = await ImageUploader.DeleteProcess(previousImageFileName);
                    if (!deleteResponse.IsSuccess)
                    {
                        ModelState.AddModelError(string.Empty, deleteResponse.MessageEn);
                        return default;
                    }
                }
                else
                {
                    blogDto.Image = previousImageFileName;
                }

                if (EditBlogViewMode.TagsEn != null)
                {
                    foreach (var tag in EditBlogViewMode.TagsEn)
                    {
                        var tagdto = new TagEnDTO()
                        {
                            Name = tag
                        };
                        blogDto.TagsEn.Add(tagdto);
                    }
                }
                if (EditBlogViewMode.TagsFa != null)
                {
                    foreach (var tag in EditBlogViewMode.TagsFa)
                    {
                        var tagdto = new TagFaDTO()
                        {
                            Name = tag
                        };
                        blogDto.TagsFa.Add(tagdto);
                    }
                }

                var result = await _blogService.UpdateBlog(blogDto, cancellationToken);
                if (result.IsSuccess)
                {
                    TempData["SuccResult"] = "Blog Updated Successfully";
                }
                else
                {
                    TempData["FailResult"] = "Failed to Update the Blog";
                }
            }
            else 
            {
                TempData["FailResult"] = "Failed to Update the Blog";
            }

            return RedirectToPage();
        }
    }
}
