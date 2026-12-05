using System;

namespace ProyectoApiMvc.Models.User;

public class ResetPasswordUserRequestModel
{
    public string userName { get; set; }
    public string code { get; set; }
    public string newPassword { get; set; }
}
