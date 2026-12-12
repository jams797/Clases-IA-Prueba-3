using System;
using ConexionDB.Models;
using ProyectoApiMvc.Helpers;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Bll.User;

public class UserBll : IUserBll
{
    private readonly HttpContext _httpContext;

    public UserBll(IHttpContextAccessor httpContextAccessor)
    {
        _httpContext = httpContextAccessor.HttpContext;
    }

    public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams)
    {
        using (PruebaContext conexion = new PruebaContext())
        {
            var aes = new AesEncryptionService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=");
            string passwordEncrypt = aes.Encrypt(requestParams.password);
            var nuevo = new ConexionDB.Models.Usuario()
            {
                Username = requestParams.userName,
                Nombre = requestParams.name,
                Password = passwordEncrypt
            };
            nuevo.HistorialPasswords.Add(new HistorialPassword { Password = passwordEncrypt, Fecha = DateTime.Now });
            conexion.Usuarios.Add(nuevo);
            conexion.SaveChanges();
        }
        return new ResponseGeneralModel<string?>(true, null, "Usuario creado correctamente", null);
    }
    
    public ResponseGeneralModel<LoginResponseModel?> LoginUser(string userName, string password){
        using (PruebaContext conexion = new PruebaContext()) {
            var aes = new AesEncryptionService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=");
            Usuario? user = conexion.Usuarios.FirstOrDefault(u => u.Username == userName);
            if(user != null)
            {
                string passwordDecrypt = aes.Decrypt(user.Password);
                if(passwordDecrypt == password)
                {
                    JWTUserModel jwtUser = new JWTUserModel()
                    {
                        id = user.Id
                    };
                    JwtService jwtService = new JwtService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=", "ProyectoApiMvc", "ProyectoApiMvc");
                    string token = jwtService.Create<JWTUserModel>(jwtUser, TimeSpan.FromHours(1));
                    return new ResponseGeneralModel<LoginResponseModel?>(true, new LoginResponseModel
                    {
                        id = user.Id,
                        token = token,
                    }, "Login exitoso", null);
                }
            }
        }
        return new ResponseGeneralModel<LoginResponseModel?>(false, null, "Usuario y/o contraseña incorrectos", null);
    }

    public ResponseGeneralModel<string?> GetDataUser(string token){
        string? nameUser = null;
        using (PruebaContext conexion = new PruebaContext()) {
            Usuario? user = conexion.Usuarios.FirstOrDefault(u => u.Id == int.Parse(_httpContext.Items["UserId"].ToString()));
            if(user != null)
            {
                nameUser = user.Nombre;
            }
        }
        return new ResponseGeneralModel<string?>(true, nameUser, "Usuario valido", null);
    }

    public ResponseGeneralModel<string?> GetUserName(string token){
        string? nameUser = null;
        using (PruebaContext conexion = new PruebaContext()) {
            Usuario? user = conexion.Usuarios.FirstOrDefault(u => u.Id == int.Parse(_httpContext.Items["UserId"].ToString()));
            if(user != null)
            {
                nameUser = user.Username;
            }
        }
        return new ResponseGeneralModel<string?>(true, nameUser, "Usuario valido", null);
    }


    public ResponseGeneralModel<string?> SendResetPasswordUser(string userName)
    {
        using (PruebaContext conexion = new PruebaContext())
        {
            Usuario? user = conexion.Usuarios.FirstOrDefault(u => u.Username == userName);
            if(user != null)
            {
                string numberRandom = new Random().Next(100000, 999999).ToString();

                user.Codigo = numberRandom;
                user.Fechacodigovalida = DateTime.Now.AddMinutes(2);
                conexion.SaveChanges();

                // asynctask to send email
                Task.Run(() =>
                {
                    bool mailSent = MethodsHelper.SendMail(user.Correo, "Restablecer contraseña", $"<h1>Hola {user.Nombre}</h1><p>Tu código para restablecer la contraseña es: <strong>{numberRandom}</strong></p>");
                });

            }

            return new ResponseGeneralModel<string?>(true, null, "Se ha enviado un correo electrónico con instrucciones para restablecer la contraseña.", null);
        }
    }

    public ResponseGeneralModel<string?> ResetPasswordUser(string userName, string code, string newPassword)
    {
        using (PruebaContext conexion = new PruebaContext())
        {
            Usuario? user = conexion.Usuarios.FirstOrDefault(u => u.Username == userName && u.Codigo == code && u.Fechacodigovalida >= DateTime.Now);
            if(user != null)
            {
                var aes = new AesEncryptionService("qatVAOdajyaKkOpt6CQnm6AW+fABsPQ6L1zBaWzBtl0=");

                // Ultimas 3 contraseñas usadas (incluye la actual)
                var historial = conexion.HistorialPasswords
                    .Where(h => h.UsuarioId == user.Id)
                    .OrderByDescending(h => h.Fecha).ThenByDescending(h => h.Id)
                    .ToList();

                var recientes = historial.Take(3).Select(h => h.Password).Append(user.Password).Distinct();
                if (recientes.Any(p => aes.Decrypt(p) == newPassword))
                {
                    return new ResponseGeneralModel<string?>(false, null, "La nueva contraseña no puede ser igual a una de tus últimas 3 contraseñas", null);
                }

                // Si la contraseña actual aun no esta en el historial (usuarios antiguos), se agrega
                bool actualEnHistorial = historial.Any(h => h.Password == user.Password);
                if (!actualEnHistorial)
                {
                    conexion.HistorialPasswords.Add(new HistorialPassword { UsuarioId = user.Id, Password = user.Password, Fecha = DateTime.Now.AddSeconds(-1) });
                }

                string passwordEncrypt = aes.Encrypt(newPassword);
                user.Password = passwordEncrypt;
                conexion.HistorialPasswords.Add(new HistorialPassword { UsuarioId = user.Id, Password = passwordEncrypt, Fecha = DateTime.Now });

                // Conservar solo las ultimas 3 (la nueva + las 2 mas recientes anteriores)
                int conservar = actualEnHistorial ? 2 : 1;
                conexion.HistorialPasswords.RemoveRange(historial.Skip(conservar));
                user.Codigo = null;
                user.Fechacodigovalida = null;
                conexion.SaveChanges();

                return new ResponseGeneralModel<string?>(true, null, "Contraseña restablecida correctamente", null);
            }
            else
            {
                return new ResponseGeneralModel<string?>(false, null, "Código incorrecto u ocurrio un error", null);
            }
        }
    }
}
