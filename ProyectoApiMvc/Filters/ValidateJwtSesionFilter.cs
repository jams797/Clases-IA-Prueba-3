using System;
using ConexionDB.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProyectoApiMvc.Helpers;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Filters;

public class ValidateJwtSesionFilter :ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Antes de ejecutar Controlador");
        base.OnActionExecuting(context);
        JwtService jwtService = new JwtService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=", "ProyectoApiMvc", "ProyectoApiMvc");
        string token = context.HttpContext.Request.Headers["Authorization"].ToString();
        JWTUserModel jwtData = jwtService.Decode<JWTUserModel>(token);
        if(jwtData == null)
        {
            var response = new ResponseGeneralModel<object>(
                false,
                null,
                "Existen errores de validación",
                null
            );

            //return new BadRequestObjectResult(response);
            context.Result = new BadRequestObjectResult(response);

        } else
        {
            // adicionar datos del usuario
            context.HttpContext.Items["UserId"] = jwtData.id;
        }
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Después de ejecutar Controlador");
        base.OnActionExecuted(context);
    }
}
