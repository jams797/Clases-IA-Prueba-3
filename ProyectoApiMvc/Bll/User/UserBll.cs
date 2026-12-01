using System;
using ConexionDB.Models;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Bll.User;

public class UserBll
{
    public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams)
    {
        using (PruebaContext conexion = new PruebaContext())
        {
            conexion.Usuarios.Add(new ConexionDB.Models.Usuario()
            {
                Username = requestParams.userName,
                Nombre = requestParams.name,
                Password = requestParams.password
            });
            conexion.SaveChanges();
        }
        return new ResponseGeneralModel<string?>(true, null, "Usuario creado correctamente", null);
    }
}
