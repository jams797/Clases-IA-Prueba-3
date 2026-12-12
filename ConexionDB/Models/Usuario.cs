using System;
using System.Collections.Generic;

namespace ConexionDB.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Codigo { get; set; }

    public DateTime? Fechacodigovalida { get; set; }

    public string? Correo { get; set; }

    public virtual ICollection<HistorialPassword> HistorialPasswords { get; set; } = new List<HistorialPassword>();
}
