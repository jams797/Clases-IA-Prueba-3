using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoApiMvc.Models.City;

public class SaveCityRequestModel
{
    [Required(ErrorMessage = "EL nombre es requerido")]
    [StringLength(25, MinimumLength = 4, ErrorMessage = "El nombre debe tener entre 4 a 25 caracteres")]
    public string name {get; set;}
}
