using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.UI.ViewModels;
using Framework.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace App.Endpoints.RazorPages.UI.Areas.Account_en.Pages
{
    public class Login_enModel : PageModel
    {
        public LoginEnVM LoginVM;

        private readonly IUserAppServices _userAppServices;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public Login_enModel(IUserAppServices userAppServices, IHttpContextAccessor httpContextAccessor)
        {
            _userAppServices = userAppServices;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task OnGet(CancellationToken cancellationToken)
        {
        }

        public async Task<IActionResult> OnPostLogin(LoginEnVM loginVM, CancellationToken cancellationToken)
        {
            UserManagerResponse result;
            ViewData["Login"] = loginVM;

            if (ModelState.IsValid)
            {
                var isCaptchaValid = await IsCaptchaValid(loginVM.GoogleCaptchaToken);
                if (isCaptchaValid)
                {
                    var userDto = new UserDTO()
                    {
                        Email = loginVM.Email,
                        UserName = loginVM.Email,
                        Password = loginVM.Password,
                        IsPersistent = loginVM.IsPersistent,
                    };

                    result = await _userAppServices.LoginWebsite(userDto, cancellationToken);
                    if (result.IsSuccess)
                    {
                        return LocalRedirect("/en/panel");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, result.MessageEn);

                        return default;
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Captcha Error. Please try again later");

                    return default;
                }

            }

            return default;
        }

        private async Task<bool> IsCaptchaValid(string response)
        {
            try
            {
                var secret = "6Ld7xiwpAAAAAGf8JRs3YCU_I1NN-oka5DboX-Fo";
                var userIpAddress = HttpContext.Connection.RemoteIpAddress.ToString();

                using (var client = new HttpClient())
                {
                    var values = new Dictionary<string, string>()
                    {
                        {"secret", secret},
                        {"response", response},
                        {"remoteip", userIpAddress},
                    };

                    var content = new FormUrlEncodedContent(values);
                    var verify = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
                    var captchaResponseJson = await verify.Content.ReadAsStringAsync();
                    var captchaResult = JsonConvert.DeserializeObject<CaptchaResponseVM>(captchaResponseJson);

                    return captchaResult.Success
                        && captchaResult.Action == "submit"
                        && captchaResult.Score > 0.5;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
