using System;

namespace ProyectoApiMvc.Models.City;

public class GetCitiesResponseModel
{
    public int id {get; set;}
    public string name {get; set;}
    public bool isActive {get; set;}
    public DateTime? dateCreate {get; set;}
}
