using Framework.Utilities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.AppServices
{
    public static class ImageUploader
    {
        private const long MAX_FILE_SIZE = 2 * 1024 * 1024;

        public async static Task<ImageResponse> UploadProcess(IFormFile formFile, string imageDir = "ProfilePics")
        {
            if (formFile == null || formFile.Length == 0)
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                };
            }

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
            var fileExtension = Path.GetExtension(formFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                    MessageFa = "فقط فرمت های PNG, JPG, JPEG مورد قبول هستند",
                    MessageEn = "Only JPEG, PNG, JPG formats are acceptable"
                };
            }

            if (formFile.Length > MAX_FILE_SIZE)
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                    MessageFa = "حجم فایل نباید بیشتر از 2 مگابایت باشد",
                    MessageEn = "File size shouldn't be more than 2MB"
                };
            }

            string fileName = Path.GetFileName(Guid.NewGuid().ToString() + "_" +
                ContentDispositionHeaderValue.Parse(formFile.ContentDisposition).FileName.Trim('"'));

            string filePath = Path.Combine("wwwroot", "img", imageDir, fileName);

            try
            {
                using (var stream = File.Create(filePath))
                {
                    await formFile.CopyToAsync(stream);
                }
            }
            catch
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                    MessageFa = "خطا در هنگام آپلود فایل",
                    MessageEn = "Error on file uploading"
                };
            }

            return new ImageResponse()
            {
                IsSuccess = true,
                Path = fileName,
            };
        }

        public async static Task<ImageResponse> DeleteProcess(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                    MessageEn = "Image name is null or empty.",
                    MessageFa = "اسم عکس خالی میباشد"
                };
            }

            if (imageName.Equals("DefaultPic.png", StringComparison.OrdinalIgnoreCase))
            {
                return new ImageResponse()
                {
                    IsSuccess = true,
                    MessageEn = "Default image cannot be deleted.",
                    MessageFa = "عکس پیشفرض قابل حذف نیست"
                };
            }

            string filePath = Path.Combine("wwwroot", "img", "ProfilePics", imageName);

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                return new ImageResponse()
                {
                    IsSuccess = true,
                    MessageEn = "Image deleted successfully.",
                    MessageFa = "عکس با موفقیت حذف شد"
                };
            }
            catch
            {
                return new ImageResponse()
                {
                    IsSuccess = false,
                    MessageEn = "Error deleting the image file.",
                    MessageFa = "خطا هنگام حذف عکس"
                };
            }
        }
    }
}