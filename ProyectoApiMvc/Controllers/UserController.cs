using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.Bll.User;
using ProyectoApiMvc.Filters;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserBll _userBll;
        public UserController(IUserBll userBll)
        {
            _userBll = userBll;
        }

        [HttpPost("CreateUser", Name = "CreateUser")]
        public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams)
        {
            try
            {
                return _userBll.CreateUser(requestParams);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpPost("LoginUser", Name = "LoginUser")]
        public ResponseGeneralModel<LoginResponseModel?> Login(LoginRequestModel requestParams)
        {
            try
            {
                return _userBll.LoginUser(requestParams.userName, requestParams.password);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<LoginResponseModel?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [ValidateJwtSesionFilter]
        [HttpGet("GetDataUser", Name = "GetDataUser")]
        public ResponseGeneralModel<string?> GetDataUser([FromHeader(Name = "Authorization")] string token)
        {
            try
            {
                return _userBll.GetDataUser(token);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [ValidateJwtSesionFilter]
        [HttpGet("GetUserName", Name = "GetUserName")]
        public ResponseGeneralModel<string?> GetUserName([FromHeader(Name = "Authorization")] string token)
        {
            try
            {
                return _userBll.GetUserName(token);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        
        [HttpPost("SendResetPasswordUser", Name = "SendResetPasswordUser")]
        public ResponseGeneralModel<string?> SendResetPasswordUser(SendResetPasswordUserRequestModel requestParams)
        {
            try
            {
                return _userBll.SendResetPasswordUser(requestParams.userName);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }

        [HttpPost("ResetPasswordUser", Name = "ResetPasswordUser")]
        public ResponseGeneralModel<string?> ResetPasswordUser(ResetPasswordUserRequestModel requestParams)
        {
            try
            {
                return _userBll.ResetPasswordUser(requestParams.userName, requestParams.code, requestParams.newPassword);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }
    }
}
