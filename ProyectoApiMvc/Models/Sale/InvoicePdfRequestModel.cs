namespace ProyectoApiMvc.Models.Sale;

public class InvoicePdfRequestModel
{
    public string invoiceNumber { get; set; }
    public DateTime date { get; set; }
    public string clientName { get; set; }
    public string? clientIdentification { get; set; }
    public string? branchName { get; set; }
    public string? sellerName { get; set; }
    public List<InvoicePdfItemModel> items { get; set; } = new();
}

public class InvoicePdfItemModel
{
    public string description { get; set; }
    public int units { get; set; }
    public decimal unitPrice { get; set; }
}
