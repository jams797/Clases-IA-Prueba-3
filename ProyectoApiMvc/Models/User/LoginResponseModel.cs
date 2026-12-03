using System;

namespace ProyectoApiMvc.Models.User;

public class LoginResponseModel
{
    public int id { get; set; }
    public string token { get; set; } = string.Empty;
}
