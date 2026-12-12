using FacturaPdfService.Models;
using FacturaPdfService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FacturaPdfService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly InvoicePdfGenerator _generator;
    private readonly string _storagePath;

    public InvoiceController(InvoicePdfGenerator generator, IConfiguration configuration)
    {
        _generator = generator;
        _storagePath = Path.GetFullPath(configuration["Storage:Path"] ?? "Pdfs");
    }

    // Genera y guarda el PDF de la factura. Si ya existe, lo reemplaza (idempotente).
    [HttpPost("Generate")]
    public async Task<IActionResult> Generate(InvoiceRequestModel request)
    {
        Directory.CreateDirectory(_storagePath);
        byte[] pdf = await _generator.GenerateAsync(request);
        Console.WriteLine($"Generando PDF para la factura {request.invoiceNumber} en {_storagePath}");
        await System.IO.File.WriteAllBytesAsync(FilePath(request.invoiceNumber), pdf);
        return Ok(new { success = true, invoiceNumber = request.invoiceNumber, message = "PDF generado" });
    }

    [HttpGet("{invoiceNumber}")]
    public IActionResult Download(string invoiceNumber)
    {
        string path = FilePath(invoiceNumber);
        if (!System.IO.File.Exists(path))
            return NotFound(new { success = false, message = "Factura no encontrada" });
        return PhysicalFile(path, "application/pdf", $"factura-{invoiceNumber}.pdf");
    }

    // Path.GetFileName evita path traversal en el número de factura
    private string FilePath(string invoiceNumber) =>
        Path.Combine(_storagePath, Path.GetFileName(invoiceNumber) + ".pdf");
}
