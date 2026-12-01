using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.Bll.User;
using ProyectoApiMvc.Models.General;
using ProyectoApiMvc.Models.User;

namespace ProyectoApiMvc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost("CreateUser", Name = "CreateUser")]
        public ResponseGeneralModel<string?> CreateUser(CreateUserRequestModel requestParams)
        {
            try
            {
                return new UserBll().CreateUser(requestParams);
            } catch (Exception ex)
            {
                return new ResponseGeneralModel<string?>(false, null, "Ocurrio un error", ex.Message.ToString());
            }
        }
    }
}
