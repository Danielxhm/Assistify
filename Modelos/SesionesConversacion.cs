using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class SesionesConversacion
{
    public string TelefonoUsuario { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public string? DatosTemporales { get; set; }

    public DateTime UltimaActualizacion { get; set; }
}
