using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoApiMvc.Models.Sale;

public class SaveSaleRequestModel
{
    [Required(ErrorMessage = "El cliente es requerido")]
    public int? clientId { get; set; }

    [Required(ErrorMessage = "El producto es requerido")]
    public int? productId { get; set; }

    [Required(ErrorMessage = "La sucursal es requerida")]
    public int? branchId { get; set; }

    public int? cashRegisterId { get; set; }

    [Required(ErrorMessage = "Las unidades son requeridas")]
    [Range(1, 10000, ErrorMessage = "Las unidades deben estar entre 1 y 10000")]
    public int? units { get; set; }
}
