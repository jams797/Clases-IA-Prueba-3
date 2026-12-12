using System.ComponentModel.DataAnnotations;

namespace FacturaPdfService.Models;

public class InvoiceRequestModel
{
    [Required, RegularExpression(@"^[0-9A-Za-z\-]{1,50}$", ErrorMessage = "Número de factura inválido")]
    public string invoiceNumber { get; set; } = null!;

    [Required]
    public DateTime date { get; set; }

    [Required] public string clientName { get; set; } = null!;
    public string? clientIdentification { get; set; }
    public string? branchName { get; set; }
    public string? sellerName { get; set; }

    [Required, MinLength(1)]
    public List<InvoiceItemModel> items { get; set; } = new();
}

public class InvoiceItemModel
{
    [Required] public string description { get; set; } = null!;
    [Range(1, int.MaxValue)] public int units { get; set; }
    [Range(0, double.MaxValue)] public decimal unitPrice { get; set; }
}
