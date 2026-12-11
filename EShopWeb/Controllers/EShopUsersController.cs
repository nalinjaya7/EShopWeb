using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))]
    public partial class EShopUsersController : Controller
    {
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly IEShopUserService _EShopUserService;
        private readonly EShopSystemConfig _options;
        private readonly IConfiguration _configuration;
        private readonly IViewComponentHelper _viewComponentHelper;

        public EShopUsersController(CryptoParamsProtector paramsProtector, IOptions<EShopSystemConfig> options, IHttpContextAccessor httpContextAccessor,
            IEShopUserService EShopUserService, IConfiguration configuration, IViewComponentHelper viewComponentHelper)
        {
            _cryptoParams = paramsProtector;
            _EShopUserService = EShopUserService;
            _options = options.Value;
            _configuration = configuration;
            _viewComponentHelper = viewComponentHelper;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult LoginUser(string ReturnUrl = "/")
        {
            ViewData["Title"] = "Log in";
            LoginView model = new("", "", false)
            {
                ReturnUrl = ReturnUrl
            };
            ViewData["ReturnUrl"] = HttpUtility.HtmlDecode(HttpContext.Request.QueryString.Value?.Replace("?ReturnUrl=", ""));
            return View(model);
        }

        [AllowAnonymous]
        [HttpPost, ActionName("LoginUser")]
        public async Task<IActionResult> SignUser()
        {
            FormValueProvider formValProvider = new(BindingSource.Form, HttpContext.Request.Form, CultureInfo.InvariantCulture);
            LoginView user = new("", "", false);
            await TryUpdateModelAsync<LoginView>(user, "", formValProvider, p => p.UserName, p => p.Password, p => p.RememberMe, p => p.ReturnUrl);
            ViewData["Title"] = "Log in";

            if (ModelState.IsValid)
            {
                EShopUser EShopUser = new(0, user.UserName.Trim(), "", "", "", user.UserName.Trim(), true, Guid.NewGuid(), user.Password.Trim(), Roles.User); ;
                EShopUser.ConfirmPassword = user.Password;
                EncryptDecrypt encrypt = new();
                EShopUser.ConfirmPassword = encrypt.Encryptor(EShopUser.Password.Trim());
                EShopUser.Password = encrypt.Encryptor(EShopUser.Password.Trim());
                EShopUser? pUser = (EShopUser?)await _EShopUserService.ValidateUserAsync(EShopUser);
                string tokenobj;

                if (pUser == null)
                {
                    return Unauthorized("UsersNotFound");
                }
                else
                {
                    var key = Encoding.ASCII.GetBytes(_options.SignInKey);
                    var JWToken = new JwtSecurityToken(
                        issuer: "http://localhost:5167/",
                        audience: "http://localhost:5167/",
                        claims: GetUserClaims(pUser),
                        notBefore: new DateTimeOffset(DateTime.UtcNow).DateTime,
                        expires: user.RememberMe ? new DateTimeOffset(DateTime.UtcNow.AddDays(7)).DateTime : DateTime.UtcNow.AddMinutes(30),
                        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    );
                    tokenobj = new JwtSecurityTokenHandler().WriteToken(JWToken);
                }

                if (tokenobj != null)
                {
                    HttpContext.Session.SetString("JWToken", tokenobj);
                    JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(tokenobj);
                    var roleName = token.Claims.FirstOrDefault(f => f.Type == "RoleName")?.Value;
                    if (roleName != null && roleName == "Admin")
                    {
                        return RedirectToAction("Index", "Admin", new { Area = "Admin" });
                    }
                    else if (roleName != null && roleName == "User")
                    {
                        return Redirect(user.ReturnUrl ?? "/");
                    }
                }

                ModelState.AddModelError("", "Invalid UserName or Password");
            }
            return View(user);
        }

        private static IEnumerable<Claim> GetUserClaims(EShopUser user)
        {
            IEnumerable<Claim> claims = new Claim[]
            {
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim("USERNAME", user.UserName),
                    new Claim("EMAILID", user.Email),
                    new Claim("EShopUserID",user.ID.ToString()),
                    new Claim("RoleName", user.RoleName.ToString()),
                    new Claim(ClaimTypes.Role,string.Join(",",user.RoleName))
            };
            return claims;
        }

        public IActionResult Logoff()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {

            }
            base.Dispose(disposing);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> IsUserNameAvailable(string UserName)
        {
            return Json(await _EShopUserService.IsUserNameAvailableAsync(UserName));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> IsEmailAvailable(string Email)
        {
            return Json(await _EShopUserService.IsEmailAvailableAsync(Email));
        }

        [HttpGet]
        [AllowAnonymous]
        public JsonResult StrongPassword(string Password, string UserName, string FirstName, string LastName)
        {
            if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[a-z])"))
            {
                return Json("Must have a lowercase letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[A-Z])"))
            {
                return Json("Must have a uppercase letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"[^a-zA-Z0-9\s]"))
            {
                return Json("Must have a special letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[0-9])"))
            {
                return Json("Must have a digit");
            }
            else if (UserName != null && Password != null && Password.Contains(UserName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                return Json("Password cannot contain username!");
            }
            else if (FirstName != null && Password != null && Password.Contains(FirstName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                return Json("Password cannot contain firstname!");
            }
            else if (LastName != null && Password != null && Password.Contains(LastName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                return Json("Password cannot contain lastname!");
            }
            else
            {
                return Json(true);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Register()
        {
            ViewData["Title"] = "Register";
            return View("Register");
        }

        [HttpPost, ActionName("Register")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PostRegister()
        {
            FormValueProvider formValueProvider = new(BindingSource.Form, Request.Form, CultureInfo.InvariantCulture);
            EShopUserViewModel user = new(0, "", "", "", "", true, "", Roles.User, new byte[0], _cryptoParams);
            await TryUpdateModelAsync(user, "", formValueProvider, p => p.UserName, p => p.FirstName, p => p.LastName, p => p.Email, p => p.Password, p => p.ConfirmPassword, p => p.IsActive, p => p.RowVersion, p => p.CreatedDate, p => p.ModifiedDate);
            user.IsActive = true;
            ViewData["Title"] = "Register";
            if (ModelState.IsValid)
            {
                EncryptDecrypt encrypt = new();
                var result = await _EShopUserService.AddUserAsync(new EShopUser(0, user.UserName.Trim(), user.FirstName.Trim(), user.LastName.Trim(), "No Addres", user.Email.Trim(), user.IsActive, Guid.NewGuid(), encrypt.Encryptor(user.Password.Trim()), user.RoleName));
                string tokenobj;

                EShopUser? pUser = (EShopUser?)await _EShopUserService.ValidateUserAsync(new EShopUser(0, user.UserName.Trim(), user.FirstName.Trim(), user.LastName.Trim(), "No Addres", user.Email.Trim(), user.IsActive, Guid.NewGuid(), encrypt.Encryptor(user.Password.Trim()), user.RoleName));
                if (pUser == null)
                {
                    return View("UsersNotFound");
                }
                else
                {
                    var key = Encoding.ASCII.GetBytes(_options.SignInKey);
                    var JWToken = new JwtSecurityToken(
                        issuer: "http://localhost:5167/",
                        audience: "http://localhost:5167/",
                        claims: GetUserClaims(pUser),
                        notBefore: new DateTimeOffset(DateTime.UtcNow).DateTime,
                        expires: DateTime.UtcNow.AddMinutes(30),
                        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    );
                    tokenobj = new JwtSecurityTokenHandler().WriteToken(JWToken);
                }

                if (tokenobj != null)
                {
                    HttpContext.Session.SetString("JWToken", tokenobj);
                    JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(tokenobj);
                    var roleName = token.Claims.First(f => f.Type == "RoleName").Value;
                    if (roleName != null && roleName == "Admin")
                    {
                        return RedirectToAction("Index", "Admin", new { Area = "Admin" });
                    }
                    else if (roleName != null && roleName == "User")
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
            }
            return View(user);
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            ViewData["Title"] = "Forgot Password";
            return View("ForgotPassword", new ForgotPassword(string.Empty));
        }

        [HttpPost, ActionName("ForgotPassword")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostForgotPassword(string Email)
        {
            ViewData["Title"] = "Forgot Password";
            ForgotPassword model = new ForgotPassword(Email);
            if (ModelState.IsValid)
            {
                StringBuilder builder1 = new StringBuilder();
                int number = Random.Shared.Next(100000, 1000000);
                builder1.Append("Use this code to reset password : " + number);
                if ((int)await _EShopUserService.UpdatePasswordResetCodeAsync(Email, number) > 0)
                {
                    EmailService emailService = new EmailService(_configuration);
                    await emailService.SendEmailAsync(Email, "Password Reset", builder1.ToString());
                    model.IsEmailValidated = true;
                }
                else
                {
                    ModelState.AddModelError("", "User not exists");
                }
                return View("ForgotPassword", model);
            }
            else
            {
                ModelState.AddModelError("", "Error Occured");
                return View("ForgotPassword", model);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ValidatePasswordReset(string code, string email)
        {
            ViewData["Title"] = "Change Password";
            int Id = (int)await _EShopUserService.ValidatePasswordResetAsync(code, email);
            if (Id > 0)
            {
                Common.ChangePassword change = new Common.ChangePassword(Id, "", "", "", _cryptoParams);
                return Redirect("ChangePassword/" + change.EnID);
            }
            else
            {
                ModelState.AddModelError("", "invalid code");
                ForgotPassword model = new ForgotPassword(email);
                return View("ForgotPassword", model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [CryptoValueProvider]
        public IActionResult ChangePassword(int id)
        {
            ViewData["Title"] = "Change Password";
            Common.ChangePassword pass = new Common.ChangePassword(id, "", "", "", _cryptoParams);
            return View("ChangePassword", pass);
        }

        [HttpGet]
        [AllowAnonymous]
        public JsonResult ChangeToStrongPassword(string Password)
        {
            if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[a-z])"))
            {
                return Json("Must have a lowercase letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[A-Z])"))
            {
                return Json("Must have a uppercase letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"[^a-zA-Z0-9\s]"))
            {
                return Json("Must have a special letter");
            }
            else if (Password != null && !Regex.IsMatch(Password.Trim(), @"(?=.*[0-9])"))
            {
                return Json("Must have a digit");
            }
            else
            {
                return Json(true);
            }
        }

        [HttpPost, ActionName("ChangePassword")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [CryptoValueProvider]
        public async Task<IActionResult> PostChangePassword(int id)
        {
            ViewData["Title"] = "Change Password";
            FormValueProvider formValProvider = new(BindingSource.Form, HttpContext.Request.Form, CultureInfo.InvariantCulture);
            Common.ChangePassword change = new Common.ChangePassword(id, "", "", "", _cryptoParams);
            await TryUpdateModelAsync<Common.ChangePassword>(change, "", formValProvider, p => p.OldPassword, p => p.Password, p => p.ConfirmPassword);
            EncryptDecrypt encrypt = new();

            EShopUser user = _EShopUserService.GetUser(id);
            string ddd = encrypt.DecryptFromBase64String(user.Password);
            if (change.Password.Contains(user.UserName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                ModelState.AddModelError("Password", "Password cannot contain username!");
            }
            else if (change.Password.Contains(user.FirstName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                ModelState.AddModelError("Password", "Password cannot contain firstname!");
            }
            else if (change.Password.Contains(user.LastName.Trim(), StringComparison.CurrentCultureIgnoreCase))
            {
                ModelState.AddModelError("Password", "Password cannot contain lastname!");
            }
            else if (encrypt.Encryptor(change.OldPassword.Trim()) != user.Password.Trim())
            {
                ModelState.AddModelError("", "old Password is not correct!");
            }

            TryValidateModel(change);

            if (ModelState.IsValid)
            {               
                object result = await _EShopUserService.ChangePasswordAsync(id, encrypt.Encryptor(change.OldPassword), encrypt.Encryptor(change.Password), encrypt.Encryptor(change.ConfirmPassword));
                if (result != null && (int)result > 0)
                {
                    return View("PasswordUpdateSuccess");
                }
                else
                {
                    ModelState.AddModelError("", "Error on update");
                }
            }
            return View("ChangePassword", change);
        }
    }
}
