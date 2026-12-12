using System;

namespace ProyectoApiMvc.Models.Sale;

public class SaveSaleResponseModel
{
    public int id { get; set; }
    public string invoiceNumber { get; set; }
    public decimal unitPrice { get; set; }
    public int units { get; set; }
    public decimal total { get; set; }
    public DateTime date { get; set; }
}
