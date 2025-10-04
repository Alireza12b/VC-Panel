using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.UI.ViewModels;
using App.Endpoints.RazorPages.ViewModels;
using Framework.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace App.Endpoints.RazorPages.UI.Areas.Account_fa.Pages
{
    public class SignUp_faModel : PageModel
    {
        public SignUpFaVM SignUpVM;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserAppServices _userAppServices;

        public SignUp_faModel(IUserAppServices userAppServices, IHttpContextAccessor httpContextAccessor)
        {
            _userAppServices = userAppServices;
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnGet()
        {

        }

        public async Task<IActionResult> OnPostRegister(SignUpFaVM signUpVM, CancellationToken cancellationToken)
        {
            UserManagerResponse result;
            ViewData["SignUpVM"] = signUpVM;

            if (ModelState.IsValid && signUpVM.ConfirmRules)
            {
                var isCaptchaValid = await IsCaptchaValid(signUpVM.GoogleCaptchaToken);
                if (isCaptchaValid)
                {
                    var model = new UserDTO()
                    {
                        UserName = signUpVM.UserName,
                        ShowName = signUpVM.ShowName,
                        Email = signUpVM.Email,
                        Password = signUpVM.Password,
                    };

                    result = await _userAppServices.Register(model, cancellationToken);


                    if (result.IsSuccess)
                    {
                        return LocalRedirect("/fa/panel");
                    }
                    else
                    {

                        ModelState.AddModelError(string.Empty, result.MessageFa);


                        return default;
                    }
                }
                else
                {

                    ModelState.AddModelError(string.Empty, "ارور کپچا. لطفا بعدا دوباره امتحان کنید");


                    return default;
                }
            }
            else
            {
                return default;
            }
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
