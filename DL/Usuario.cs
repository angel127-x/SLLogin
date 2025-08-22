using System;
using System.Collections.Generic;

namespace DL;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? UserName { get; set; }

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public string Telefono { get; set; } = null!;

    public string Sexo { get; set; } = null!;

    public DateOnly FechaDeNacimiento { get; set; }

    public byte[]? Imagen { get; set; }

    public int? IdAuth { get; set; }

    public virtual ICollection<Direccion> Direccions { get; set; } = new List<Direccion>();

    public virtual Auth? IdAuthNavigation { get; set; }
}
