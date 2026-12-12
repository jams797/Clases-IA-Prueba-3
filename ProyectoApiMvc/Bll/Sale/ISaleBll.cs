using System;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.Sale;

namespace ProyectoApiMvc.Bll.Sale;

public interface ISaleBll
{
    ResponseGeneralModel<SaveSaleResponseModel?> SaveSale(SaveSaleRequestModel requestModel);
}
