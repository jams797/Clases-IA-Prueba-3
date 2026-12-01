using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoApiMvc.Filters;

public class PruebaFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Antes de ejecutar Controlador");
        base.OnActionExecuting(context);
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Después de ejecutar Controlador");
        base.OnActionExecuted(context);
    }
}
