using System;
using ConexionDB.Models;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.Sale;
using ProyectoApiMvc.Services;

namespace ProyectoApiMvc.Bll.Sale;

public class SaleBll : ISaleBll
{
    private readonly HttpContext _httpContext;
    private readonly IInvoicePdfClient _invoicePdfClient;

    public SaleBll(IHttpContextAccessor httpContextAccessor, IInvoicePdfClient invoicePdfClient)
    {
        _httpContext = httpContextAccessor.HttpContext;
        _invoicePdfClient = invoicePdfClient;
    }

    public ResponseGeneralModel<SaveSaleResponseModel?> SaveSale(SaveSaleRequestModel requestModel)
    {
        int sellerId = 1; //int.Parse(_httpContext.Items["UserId"]!.ToString()!);

        using (PruebaContext conexion = new PruebaContext())
        {
            Cliente? client = conexion.Clientes.FirstOrDefault(c => c.ClienteId == requestModel.clientId);
            if (client == null || client.Estado != 1)
                return new ResponseGeneralModel<SaveSaleResponseModel?>(false, null, "Cliente no encontrado o inactivo", null);

            Producto? product = conexion.Productos.FirstOrDefault(p => p.ProductoId == requestModel.productId);
            if (product == null || product.Estado != 1)
                return new ResponseGeneralModel<SaveSaleResponseModel?>(false, null, "Producto no encontrado o inactivo", null);

            if (product.Precio == null)
                return new ResponseGeneralModel<SaveSaleResponseModel?>(false, null, "El producto no tiene precio definido", null);

            Sucursal? branch = conexion.Sucursals.FirstOrDefault(s => s.SucursalId == requestModel.branchId);
            if (branch == null || branch.Estado != 1)
                return new ResponseGeneralModel<SaveSaleResponseModel?>(false, null, "Sucursal no encontrada o inactiva", null);

            using (var transaction = conexion.Database.BeginTransaction())
            {
                // El precio se toma del producto (no del cliente de la API)
                int invoiceId = (conexion.Ventas.Max(v => v.FacturaId) ?? 0) + 1;
                Venta sale = new Venta()
                {
                    FacturaId = invoiceId,
                    NumFact = $"001-001-{invoiceId:D9}",
                    FechaHora = DateTime.Now,
                    ClienteId = client.ClienteId,
                    ProductoId = product.ProductoId,
                    SucursalId = branch.SucursalId,
                    CajaId = requestModel.cashRegisterId,
                    VendedorId = sellerId,
                    Precio = product.Precio,
                    Unidades = requestModel.units,
                    Estado = 1
                };
                conexion.Ventas.Add(sale);
                conexion.SaveChanges();
                transaction.Commit();

                // Generacion del PDF en el microservicio, en segundo plano (no bloquea la respuesta)
                _invoicePdfClient.SendInBackground(new InvoicePdfRequestModel()
                {
                    invoiceNumber = sale.NumFact,
                    date = sale.FechaHora!.Value,
                    clientName = client.ClienteNombre ?? "",
                    clientIdentification = client.Cedula,
                    branchName = branch.SucursalNombre,
                    sellerName = conexion.Usuarios.Where(u => u.Id == sellerId).Select(u => u.Nombre).FirstOrDefault(),
                    items = new List<InvoicePdfItemModel>()
                    {
                        new InvoicePdfItemModel()
                        {
                            description = product.ProductoDescrip ?? "",
                            units = sale.Unidades!.Value,
                            unitPrice = sale.Precio!.Value
                        }
                    }
                });

                return new ResponseGeneralModel<SaveSaleResponseModel?>(true, new SaveSaleResponseModel()
                {
                    id = sale.VentaId,
                    invoiceNumber = sale.NumFact,
                    unitPrice = sale.Precio!.Value,
                    units = sale.Unidades!.Value,
                    total = sale.Precio!.Value * sale.Unidades!.Value,
                    date = sale.FechaHora!.Value
                }, "Venta registrada correctamente", null);
            }
        }
    }
}
