using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class Agente
{
    public int AgenteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Telefono { get; set; }

    public int RolId { get; set; }

    public bool Activo { get; set; }

    public byte[]? Foto { get; set; }

    public string Usuario { get; set; } = null!;

    public string ContrasenaHash { get; set; } = null!;

    public virtual ICollection<HistorialAccione> HistorialAcciones { get; set; } = new List<HistorialAccione>();

    public virtual RolesAgente Rol { get; set; } = null!;

    public virtual ICollection<TicketsSoporte> TicketsSoportes { get; set; } = new List<TicketsSoporte>();
}
