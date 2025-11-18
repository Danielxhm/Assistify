using System;
using System.Collections.Generic;

namespace Assistify.Modelos;

public partial class RolesAgente
{
    public int RolId { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Agente> Agentes { get; set; } = new List<Agente>();
}
