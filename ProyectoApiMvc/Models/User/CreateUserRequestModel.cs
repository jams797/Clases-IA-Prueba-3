using System;

namespace ProyectoApiMvc.Models.User;

public class CreateUserRequestModel
{
    public string name {get; set;}
    public string userName {get; set;}
    public string password {get;set;}
}
