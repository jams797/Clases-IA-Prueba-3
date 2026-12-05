using System;
using ConexionDB.Models;
using ProyectoApiMvc.Helpers;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Bll.User;

public interface IUserBll
{

    public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams);
    
    public ResponseGeneralModel<LoginResponseModel?> LoginUser(string userName, string password);

    public ResponseGeneralModel<string?> GetDataUser(string token);

    public ResponseGeneralModel<string?> GetUserName(string token);

    public ResponseGeneralModel<string?> SendResetPasswordUser(string userName);

    public ResponseGeneralModel<string?> ResetPasswordUser(string userName, string code, string newPassword);
}
