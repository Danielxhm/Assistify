using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class HistorialAccione
{
    public int AccionId { get; set; }

    public DateTime? FechaHora { get; set; }

    public int AgenteId { get; set; }

    public string Accion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual Agente Agente { get; set; } = null!;
}
