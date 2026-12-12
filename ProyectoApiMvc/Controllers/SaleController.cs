using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.Bll.Sale;
using ProyectoApiMvc.Filters;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.Sale;

namespace ProyectoApiMvc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleBll _saleBll;
        public SaleController(ISaleBll saleBll)
        {
            _saleBll = saleBll;
        }

        // [ValidateJwtSesionFilter]
        [HttpPost("SaveSale", Name = "SaveSale")]
        public ResponseGeneralModel<SaveSaleResponseModel?> SaveSale(SaveSaleRequestModel requestModel)
        {
            try
            {
                return _saleBll.SaveSale(requestModel);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<SaveSaleResponseModel?>(false, null, "Ocurrio un error", ex.StackTrace.ToString());
            }
        }
    }
}
