using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class TicketsSoporte
{
    public int IdTicket { get; set; }

    public string TelefonoUsuario { get; set; } = null!;

    public string? Categoria { get; set; }

    public string? DescripcionProblema { get; set; }

    public string? Gravedad { get; set; }

    public int? AgenteAsignado { get; set; }

    public string? SolucionSugerida { get; set; }

    public string? TiempoEstimado { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string Origen { get; set; } = null!;

    public DateTime? FechaCierre { get; set; }

    public virtual Agente? AgenteAsignadoNavigation { get; set; }
}
