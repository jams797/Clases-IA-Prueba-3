using System.Net.Http.Json;
using ProyectoApiMvc.Models.Sale;

namespace ProyectoApiMvc.Services;

public interface IInvoicePdfClient
{
    // Dispara la peticion al microservicio sin esperar la respuesta
    void SendInBackground(InvoicePdfRequestModel request);
}

public class InvoicePdfClient : IInvoicePdfClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<InvoicePdfClient> _logger;

    public InvoicePdfClient(IHttpClientFactory httpClientFactory, ILogger<InvoicePdfClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public void SendInBackground(InvoicePdfRequestModel request)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("InvoicePdf");
                HttpResponseMessage response = await client.PostAsJsonAsync("api/Invoice/Generate", request);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("El servicio de PDF respondio {Status} para la factura {Invoice}", (int)response.StatusCode, request.invoiceNumber);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo enviar la factura {Invoice} al servicio de PDF", request.invoiceNumber);
            }
        });
    }
}
