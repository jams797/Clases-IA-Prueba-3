using System.Globalization;
using System.Net;
using FacturaPdfService.Models;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace FacturaPdfService.Services;

// Arma el HTML/CSS desde Templates/invoice.html y lo convierte a PDF con Chromium headless
public class InvoicePdfGenerator : IAsyncDisposable
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-EC");
    private readonly string _template;
    private readonly string? _chromePath;
    private readonly SemaphoreSlim _browserLock = new(1, 1);
    private IBrowser? _browser;

    public InvoicePdfGenerator(IConfiguration configuration, IWebHostEnvironment env)
    {
        _template = File.ReadAllText(Path.Combine(env.ContentRootPath, "Templates", "invoice.html"));
        _chromePath = configuration["Browser:ExecutablePath"];
    }

    public async Task<byte[]> GenerateAsync(InvoiceRequestModel inv)
    {
        string html = RenderHtml(inv);
        IBrowser browser = await GetBrowserAsync();
        await using IPage page = await browser.NewPageAsync();
        await page.SetContentAsync(html);
        return await page.PdfDataAsync(new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions { Top = "15mm", Bottom = "20mm", Left = "15mm", Right = "15mm" }
        });
    }

    private string RenderHtml(InvoiceRequestModel inv)
    {
        string Enc(string? v) => WebUtility.HtmlEncode(v ?? "-");

        var rows = string.Concat(inv.items.Select(i =>
            $"<tr><td>{Enc(i.description)}</td><td class=\"num\">{i.units}</td>" +
            $"<td class=\"num\">{i.unitPrice.ToString("N2", Culture)}</td>" +
            $"<td class=\"num\">{(i.units * i.unitPrice).ToString("N2", Culture)}</td></tr>"));

        decimal total = inv.items.Sum(i => i.units * i.unitPrice);

        return _template
            .Replace("{{invoiceNumber}}", Enc(inv.invoiceNumber))
            .Replace("{{date}}", inv.date.ToString("dd/MM/yyyy HH:mm"))
            .Replace("{{clientName}}", Enc(inv.clientName))
            .Replace("{{clientIdentification}}", Enc(inv.clientIdentification))
            .Replace("{{branchName}}", Enc(inv.branchName))
            .Replace("{{sellerName}}", Enc(inv.sellerName))
            .Replace("{{items}}", rows)
            .Replace("{{total}}", total.ToString("N2", Culture));
    }

    private async Task<IBrowser> GetBrowserAsync()
    {
        if (_browser is { IsConnected: true }) return _browser;

        await _browserLock.WaitAsync();
        try
        {
            if (_browser is { IsConnected: true }) return _browser;

            string? path = _chromePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                // Sin Chrome configurado: descarga Chromium una sola vez
                var installed = await new BrowserFetcher().DownloadAsync();
                path = installed.GetExecutablePath();
            }

            _browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true,
                ExecutablePath = path,
                Args = new[] { "--no-sandbox", "--disable-gpu" }
            });
            return _browser;
        }
        finally
        {
            _browserLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser != null) await _browser.DisposeAsync();
    }
}
