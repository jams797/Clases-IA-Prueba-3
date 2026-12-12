using System;
using System.Collections.Generic;

namespace ConexionDB.Models;

public partial class HistorialPassword
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Password { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
