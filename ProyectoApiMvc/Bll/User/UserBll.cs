using System;
using ConexionDB.Models;
using ProyectoApiMvc.Helpers;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Bll.User;

public class UserBll
{
    public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams)
    {
        using (PruebaContext conexion = new PruebaContext())
        {
            var aes = new AesEncryptionService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=");
            string passwordEncrypt = aes.Encrypt(requestParams.password);
            conexion.Usuarios.Add(new ConexionDB.Models.Usuario()
            {
                Username = requestParams.userName,
                Nombre = requestParams.name,
                Password = passwordEncrypt
            });
            conexion.SaveChanges();
        }
        return new ResponseGeneralModel<string?>(true, null, "Usuario creado correctamente", null);
    }
}
