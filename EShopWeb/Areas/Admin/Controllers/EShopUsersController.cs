using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class EShopUsersController : Controller
    {  
        private readonly CryptoParamsProtector _cryptoParams; 
        private readonly IEShopUserService _EShopUserService;
        public EShopUsersController(CryptoParamsProtector paramsProtector, IEShopUserService EShopUserService)
        {
            _EShopUserService = EShopUserService;
            _cryptoParams = paramsProtector; 
        }

        public async Task<ActionResult> UsersList(int? PageNumber)
        { 
            List<EShopUserViewModel> users = new(); 
            var listPaginated = (List<EShopUser>)await _EShopUserService.GetAllUsersAsync();
            foreach (EShopUser item in listPaginated)
            {
                users.Add(new EShopUserViewModel(item.ID, item.UserName, item.FirstName, item.LastName,   item.Email, item.IsActive, item.Password, item.RoleName, item.RowVersion, _cryptoParams)
                {
                    IsDeleted = item.IsDeleted
                });
            }
             
            return View(users);
        }

        [CryptoValueProvider]
        public async Task<ActionResult> UserDetails(int id)
        { 
            var EShopUserObj = (EShopUser)await _EShopUserService.GetSingleAsync(id);
            if (EShopUserObj == null)
            {
                return new NotFoundViewResult("UsersNotFound");
            }
            EShopUserViewModel EShopUser = new EShopUserViewModel(EShopUserObj.ID, EShopUserObj.UserName, EShopUserObj.FirstName, EShopUserObj.LastName, EShopUserObj.Email, EShopUserObj.IsActive, EShopUserObj.Password, EShopUserObj.RoleName, EShopUserObj.RowVersion, _cryptoParams)
            {
                IsDeleted = EShopUserObj.IsDeleted,
                ModifiedDate = EShopUserObj.ModifiedDate,
                CreatedDate = EShopUserObj.CreatedDate
            };            
            return View(EShopUser);
        }

        public IActionResult Logoff()
        {
            HttpContext.Session.Clear();
            return Redirect("~/Admin");
        }

        [CryptoValueProvider]
        public async Task<ActionResult> UserDelete(int id)
        {
            EShopUserViewModel EShopUserObject=new EShopUserViewModel(id,"","","","",true,"",Roles.Admin,new byte[0], _cryptoParams);
             
            var EShopUserObj = (EShopUser)await _EShopUserService.GetSingleAsync(id);
            if (EShopUserObj == null)
            {
                return new NotFoundViewResult("UsersNotFound");
            }
            EShopUserObject = new EShopUserViewModel(EShopUserObj.ID, EShopUserObj.UserName, EShopUserObj.FirstName, EShopUserObj.LastName, EShopUserObj.Email, EShopUserObj.IsActive, EShopUserObj.Password, EShopUserObj.RoleName, EShopUserObj.RowVersion, _cryptoParams)
            {
                IsDeleted = EShopUserObj.IsDeleted 
            };
                       
            return View(EShopUserObject);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("UserDelete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UserDeleteConfirmed(int id)
        { 
            await _EShopUserService.DeleteAsync(id);
            return RedirectToAction("UsersList");
        }

        [CryptoValueProvider]
        public async Task<ActionResult> UserActivate(int? id)
        {
            EShopUserViewModel EShopUser = new EShopUserViewModel(id.Value, "", "", "", "", true, "", Roles.Admin, new byte[0], _cryptoParams);
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "User Error");
            }
            var EShopUserObj = (EShopUser)await _EShopUserService.GetSingleAsync(id.Value);
            if (EShopUserObj == null)
            {
                return new NotFoundViewResult("UsersNotFound");
            }
            EShopUser = new EShopUserViewModel(EShopUserObj.ID, EShopUserObj.UserName, EShopUserObj.FirstName, EShopUserObj.LastName, EShopUserObj.Email, EShopUserObj.IsActive, EShopUserObj.Password, EShopUserObj.RoleName, EShopUserObj.RowVersion, _cryptoParams)
            {
                IsDeleted = EShopUserObj.IsDeleted 
            };
           
            return View(EShopUser);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("UserActivate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UserActivateConfirmed(int id)
        { 
            await _EShopUserService.ActivateAsync(id);
            return RedirectToAction("UsersList");
        }  
    }
}
