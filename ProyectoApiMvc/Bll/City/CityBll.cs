using System;
using ConexionDB.Models;
using ProyectoApiMvc.Models.City;
using ProyectoApiMvc.Models.General;

namespace ProyectoApiMvc.Bll.City;

public class CityBll
{
    public ResponseGeneralModel<List<GetCitiesResponseModel>> GetCities(bool filterActive = false)
    {
        using(PruebaContext pruebaContext = new PruebaContext())
        {
            IQueryable<Ciudad> listCities = pruebaContext.Ciudades;

            if(filterActive)
            {
                listCities = listCities.Where((x) => x.Estado == 1);
            }

            return new ResponseGeneralModel<List<GetCitiesResponseModel>>(true, listCities.Select(
                (x) => new GetCitiesResponseModel()
                {
                    id = x.CiudadId,
                    name = x.CiudadNombre,
                    isActive = x.Estado == 1,
                    dateCreate = x.FechaHoraReg
                }
            ).ToList(), "", null);
        }
    }

    public ResponseGeneralModel<string?> SaveCity(SaveCityRequestModel requestModel)
    {
        using(PruebaContext pruebaContext = new PruebaContext())
        {
            pruebaContext.Ciudades.Add(new Ciudad()
            {
                CiudadNombre = requestModel.name,
                Estado = 1,
                FechaHoraReg = DateTime.Now
            });
            pruebaContext.SaveChanges();
            
        }
        return new ResponseGeneralModel<string?>(true, null, "Ciudad creada", null);
    }

    public ResponseGeneralModel<string?> DeleteCities(List<int> ids)
    {
        using(PruebaContext pruebaContext = new PruebaContext())
        {
            IQueryable<Ciudad> citiesFind = pruebaContext.Ciudades.Where((x) => ids.Contains(x.CiudadId));
            if(citiesFind.Count() > 0)
            {
                pruebaContext.Ciudades.RemoveRange(citiesFind);
                pruebaContext.SaveChanges();
                return new ResponseGeneralModel<string?>(true, null, "Ciudad eliminada", null);
            } else
            {
                return new ResponseGeneralModel<string?>(false, null, "Ciudad no encontrada", null);
            }
        }
    }

    public ResponseGeneralModel<string?> UpdateNameCity(int id, string name)
    {
        using(PruebaContext pruebaContext = new PruebaContext())
        {
            Ciudad? cityFind = pruebaContext.Ciudades.FirstOrDefault((x) => x.CiudadId == id);
            if(cityFind != null)
            {
                cityFind.CiudadNombre = name;
                pruebaContext.SaveChanges();
                return new ResponseGeneralModel<string?>(true, null, "Ciudad actualizada", null);
            } else
            {
                return new ResponseGeneralModel<string?>(false, null, "Ciudad no encontrada", null);
            }
        }
    }

    public ResponseGeneralModel<string?> ChangeStatusCity(int id)
    {
        using(PruebaContext pruebaContext = new PruebaContext())
        {
            Ciudad? cityFind = pruebaContext.Ciudades.FirstOrDefault((x) => x.CiudadId == id);
            if(cityFind != null)
            {
                cityFind.Estado = cityFind.Estado == 1 ? 0 : 1;
                pruebaContext.SaveChanges();
                return new ResponseGeneralModel<string?>(true, null, "Ciudad actualizada el estado", null);
            } else
            {
                return new ResponseGeneralModel<string?>(false, null, "Ciudad no encontrada", null);
            }
        }
    }
}
