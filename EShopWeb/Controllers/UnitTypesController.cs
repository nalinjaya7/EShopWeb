using EShopModels;
using EShopModels.Common;
using EShopModels.Services;
using EShopWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace EShopWeb.Controllers
{
    [EShopAuthorize(nameof(Roles.User))]
    public class UnitTypesController : Controller
    {
        private readonly IUnitTypeService _unitTypeService; 

        public UnitTypesController(IUnitTypeService unitTypeService, IHttpContextAccessor httpContextAccessor)
        {
            _unitTypeService = unitTypeService; 
        }

        [HttpGet]
        [Route("GetUnitTypes")]
        public async Task<IActionResult> GetUnitTypes()
        {
            try
            {
                return Ok(await _unitTypeService.GetAllAsync());
            }
            catch (Exception ex)
            { 
                return StatusCode(500, ex);
            }
        }
 
        [HttpGet]
        [Produces(typeof(UnitType))]
        [Route("GetUnitType/{id}")]
        [CryptoValueProvider]
        public async Task<IActionResult> GetUnitType(int id)
        {
            try
            {
                return Ok(await _unitTypeService.GetSingleAsync(id));
            }
            catch (Exception ex)
            { 
                return StatusCode(500, ex);
            }
        } 
    }
}