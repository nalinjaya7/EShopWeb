using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Areas.Admin.Models;
using EShopWeb.Common;
using EShopWeb.Filters;
using EShopWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;
using System.Net;

namespace EShopWeb.Areas.Admin.Controllers
{
    [EShopAuthorize(nameof(Roles.Admin))]
    [Area("Admin")]
    public class UnitTypesController : Controller
    {  
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly CryptoParamsProtector _cryptoParams;
        private readonly ILogger<UnitTypesController> _logger;
        private readonly IUnitTypeService _unitTypeService;
        public UnitTypesController(IUnitTypeService unitTypeService, CryptoParamsProtector paramsProtector,  IHttpContextAccessor httpContext, ILogger<UnitTypesController> logger)
        {
            _cryptoParams = paramsProtector;
            _contextAccessor = httpContext; 
            _logger = logger;
            _unitTypeService = unitTypeService;
        } 

        public async Task<ActionResult> UnitTypeList()
        {
            List<UnitTypeViewModel> models = new(); 
            List<UnitType> unitTypes = (List<UnitType>)await _unitTypeService.GetAllAsync(); 
            foreach (UnitType item in unitTypes)
            {
                models.Add(new UnitTypeViewModel(item.ID, item.Code, item.Name, item.IsBaseUnit, item.RowVersion, _cryptoParams)
                {
                    IsDeleted = item.IsDeleted
                });
            }
             
            return View(models);
        }

        public ActionResult UnitTypeCreate()
        {
            UnitTypeViewModel newunit = new(0, "UNT0001", "", false,Array.Empty<byte>(), _cryptoParams);
            return View("UnitTypeCreate", newunit);
        }

        [HttpPost, ActionName("UnitTypeCreate")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateUnitType()
        {
            FormValueProvider formValueProvider = new(BindingSource.Form, Request.Form, CultureInfo.InvariantCulture);
            UnitTypeViewModel unitType = new(0, "", "", false, new byte[0], _cryptoParams);
            await TryUpdateModelAsync(unitType, "", formValueProvider, p => p.Name, p => p.Code, p => p.IsBaseUnit);
            TryValidateModel(unitType);
            if (ModelState.IsValid)
            {
                await _unitTypeService.InsertUnitTypeAsync(new UnitType(unitType.Code, unitType.Name.Trim(), unitType.IsBaseUnit) { CreatedDate = DateTime.Now,ModifiedDate=DateTime.Now });
                return RedirectToAction("UnitTypeList");
            }
            return View("UnitTypeCreate", unitType);
        }

        [HttpGet]
        [CryptoValueProvider]
        public async Task<ActionResult> UnitTypeEdit(int? id)
        {             
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "unit type Error");
            }

            UnitType unitTypeObj = (UnitType)await _unitTypeService.GetSingleAsync(id.Value);
            if (unitTypeObj == null)
            {
                return new NotFoundViewResult("UnitTypesNotFound");
            }
            UnitTypeViewModel unitType = new UnitTypeViewModel(unitTypeObj.ID, unitTypeObj.Code, unitTypeObj.Name, unitTypeObj.IsBaseUnit, unitTypeObj.RowVersion, _cryptoParams)
            {
                IsDeleted = unitTypeObj.IsDeleted,
                CreatedDate = unitTypeObj.CreatedDate,
                ModifiedDate = unitTypeObj.ModifiedDate,
                RowVersion = unitTypeObj.RowVersion
            }; 
             
            return View(unitType);
        }

        [HttpPost, ActionName("UnitTypeEdit")]
        [ValidateAntiForgeryToken]
        [CryptoValueProvider]
        public async Task<ActionResult> EditUnitType([ModelBinder(typeof(EncryptDataBinder))] int id, IFormCollection formCollection)
        {
            var formValueProvider = new Microsoft.AspNetCore.Mvc.ModelBinding.FormValueProvider(Microsoft.AspNetCore.Mvc.ModelBinding.BindingSource.Form, formCollection, System.Globalization.CultureInfo.CurrentCulture);

            UnitTypeViewModel unitType = new(id, "", "", false, new byte[0], _cryptoParams);
            FormValueProvider formValProvider = new(BindingSource.Form, HttpContext.Request.Form, CultureInfo.InvariantCulture);
            await TryUpdateModelAsync<UnitTypeViewModel>(unitType, "", formValueProvider,p=>p.Code, p => p.Name, p => p.IsBaseUnit, p => p.IsDeleted, p => p.ModifiedDate, p => p.RowVersion, p => p.CreatedDate);
            TryValidateModel(unitType);

            if (ModelState.IsValid)
            {
                await _unitTypeService.UpdateUnitTypeAsync(new UnitType(unitType.Code, unitType.Name.Trim(), unitType.IsBaseUnit) { RowVersion = unitType.RowVersion,ID=id });
                return RedirectToAction("UnitTypeList", new { area = "Admin", controller = "UnitTypes" });
            }
            else
            {
                return View("UnitTypeEdit", unitType);
            }
        }

        [CryptoValueProvider]
        [HttpGet]
        public async Task<ActionResult> UnitTypeDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeWithBodyResult((int)HttpStatusCode.BadRequest, "Unit Type Error");
            } 
            UnitType unittypeObj = (UnitType)await _unitTypeService.GetSingleAsync(id.Value);
            if (unittypeObj == null)
            {
                return new NotFoundViewResult("UnitTypeNotFound");
            }
            UnitTypeViewModel unittype = new UnitTypeViewModel(unittypeObj.ID, unittypeObj.Code, unittypeObj.Name, unittypeObj.IsBaseUnit, unittypeObj.RowVersion, _cryptoParams)
            {
                CreatedDate = unittypeObj.CreatedDate,
                IsDeleted = unittypeObj.IsDeleted
            };
           
            return View(unittype);
        }

        [CryptoValueProvider]
        [HttpPost, ActionName("UnitTypeDelete")]
        [ValidateAntiForgeryToken]
        public async Task<RedirectToActionResult> DeleteConfirmed(int id)
        { 
            await _unitTypeService.DeleteAsync(id);
            return RedirectToAction("UnitTypeList");
        } 
    }
}
