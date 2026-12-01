using ConexionDB.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.Bll.City;
using ProyectoApiMvc.Filters;
using ProyectoApiMvc.Models.City;
using ProyectoApiMvc.Models.General;

namespace ProyectoApiMvc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        [HttpGet("GetCities", Name = "GetCities")]
        public ResponseGeneralModel<List<GetCitiesResponseModel>> GetCities()
        {
            try
            {
                return new CityBll().GetCities();
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<List<GetCitiesResponseModel>>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpGet("GetCitiesActive", Name = "GetCitiesActive")]
        public ResponseGeneralModel<List<GetCitiesResponseModel>> GetCitiesActive()
        {
            try
            {
                return new CityBll().GetCities(true);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<List<GetCitiesResponseModel>>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        // [Metodo][Req/Resp][Model]

        // Eliminar una ciudad en base a su ID
        // Actualizar el nombre de una cidudad en base a su ID
        // Activar y desactivar ciudad en base a su ID


        // Liste las ciudades activas
        // Me Elimine varias ciudades en base a un listado de IDs



        [HttpPost("SaveCity", Name = "SaveCity")]
        public ResponseGeneralModel<string?> SaveCity(SaveCityRequestModel requestModel)
        {
            try
            {
                return new CityBll().SaveCity(requestModel);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpDelete("DeleteCity/{id}", Name = "DeleteCity")]
        public ResponseGeneralModel<string?> DeleteCity(int id)
        {
            try
            {
                return new CityBll().DeleteCities(new List<int>(){ id });
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpDelete("DeleteCities", Name = "DeleteCities")]
        public ResponseGeneralModel<string?> DeleteCities(List<int> ids)
        {
            try
            {
                return new CityBll().DeleteCities(ids);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpPut("UpdateNameCity/{id}", Name = "UpdateNameCity")]
        public ResponseGeneralModel<string?> UpdateNameCity(int id, UpdateNameCityRequestModel requestModel)
        {
            try
            {
                return new CityBll().UpdateNameCity(id, requestModel.name);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpPut("ChangeStatusCity/{id}", Name = "ChangeStatusCity")]
        public ResponseGeneralModel<string?> ChangeStatusCity(int id)
        {
            try
            {
                return new CityBll().ChangeStatusCity(id);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }
    }
}
