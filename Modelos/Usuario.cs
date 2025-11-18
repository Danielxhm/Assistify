using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class Usuario
{
    public string Carnet { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Telefono { get; set; }

    public string ContrasenaWhatsapp { get; set; } = null!;

    public int DepartamentoId { get; set; }

    public virtual Departamento Departamento { get; set; } = null!;
}
