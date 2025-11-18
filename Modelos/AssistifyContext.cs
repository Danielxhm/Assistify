using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Assistify.Modelos;

public partial class AssistifyContext : DbContext
{
    public AssistifyContext()
    {
    }

    public AssistifyContext(DbContextOptions<AssistifyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agente> Agentes { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<HistorialAccione> HistorialAcciones { get; set; }

    public virtual DbSet<RolesAgente> RolesAgentes { get; set; }

    public virtual DbSet<SesionesConversacion> SesionesConversacions { get; set; }

    public virtual DbSet<TicketsSoporte> TicketsSoportes { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VwAgentesRole> VwAgentesRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Assistify;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agente>(entity =>
        {
            entity.HasKey(e => e.AgenteId).HasName("PK__Agentes__0820C5B79F644202");

            entity.HasIndex(e => e.Usuario, "UQ_Agentes_Usuario").IsUnique();

            entity.HasIndex(e => e.Correo, "UQ__Agentes__2A586E0B70C530EC").IsUnique();

            entity.Property(e => e.AgenteId).HasColumnName("agente_id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.ContrasenaHash)
                .HasMaxLength(255)
                .HasColumnName("contrasena_hash");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("correo");
            entity.Property(e => e.Foto).HasColumnName("foto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.RolId).HasColumnName("rol_id");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("telefono");
            entity.Property(e => e.Usuario)
                .HasMaxLength(50)
                .HasColumnName("usuario");

            entity.HasOne(d => d.Rol).WithMany(p => p.Agentes)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Agentes_Roles");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.DepartamentoId).HasName("PK__Departam__75D30A9CA88AA1BE");

            entity.Property(e => e.DepartamentoId).HasColumnName("departamento_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<HistorialAccione>(entity =>
        {
            entity.HasKey(e => e.AccionId).HasName("PK__Historia__48B9911CA05DA0D2");

            entity.Property(e => e.AccionId).HasColumnName("accion_id");
            entity.Property(e => e.Accion)
                .HasMaxLength(100)
                .HasColumnName("accion");
            entity.Property(e => e.AgenteId).HasColumnName("agente_id");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.FechaHora)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora");

            entity.HasOne(d => d.Agente).WithMany(p => p.HistorialAcciones)
                .HasForeignKey(d => d.AgenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialAcciones_Agentes");
        });

        modelBuilder.Entity<RolesAgente>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__Roles_Ag__CF32E4431A58B9F3");

            entity.ToTable("Roles_Agentes");

            entity.Property(e => e.RolId).HasColumnName("rol_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<SesionesConversacion>(entity =>
        {
            entity.HasKey(e => e.TelefonoUsuario).HasName("PK__Sesiones__396EAB7722AEC5C4");

            entity.ToTable("SesionesConversacion");

            entity.Property(e => e.TelefonoUsuario)
                .HasMaxLength(50)
                .HasColumnName("telefono_usuario");
            entity.Property(e => e.DatosTemporales).HasColumnName("datos_temporales");
            entity.Property(e => e.Estado)
                .HasMaxLength(100)
                .HasColumnName("estado");
            entity.Property(e => e.UltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ultima_actualizacion");
        });

        modelBuilder.Entity<TicketsSoporte>(entity =>
        {
            entity.HasKey(e => e.IdTicket).HasName("PK__TicketsS__48C6F523B3ABB79E");

            entity.ToTable("TicketsSoporte");

            entity.Property(e => e.IdTicket).HasColumnName("id_ticket");
            entity.Property(e => e.AgenteAsignado).HasColumnName("agente_asignado");
            entity.Property(e => e.Categoria)
                .HasMaxLength(100)
                .HasColumnName("categoria");
            entity.Property(e => e.DescripcionProblema).HasColumnName("descripcion_problema");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCierre)
                .HasColumnType("datetime")
                .HasColumnName("fecha_cierre");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Gravedad)
                .HasMaxLength(50)
                .HasColumnName("gravedad");
            entity.Property(e => e.Origen)
                .HasMaxLength(20)
                .HasDefaultValue("WhatsApp")
                .HasColumnName("origen");
            entity.Property(e => e.SolucionSugerida)
                .HasMaxLength(1000)
                .HasColumnName("solucion_sugerida");
            entity.Property(e => e.TelefonoUsuario)
                .HasMaxLength(50)
                .HasColumnName("telefono_usuario");
            entity.Property(e => e.TiempoEstimado)
                .HasMaxLength(50)
                .HasColumnName("tiempo_estimado");

            entity.HasOne(d => d.AgenteAsignadoNavigation).WithMany(p => p.TicketsSoportes)
                .HasForeignKey(d => d.AgenteAsignado)
                .HasConstraintName("FK_Tickets_Agentes");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Carnet).HasName("PK__Usuarios__4CDEAA6FB1B90F77");

            entity.HasIndex(e => e.Telefono, "UQ__Usuarios__2A16D945BBF3CA05").IsUnique();

            entity.HasIndex(e => e.Correo, "UQ__Usuarios__2A586E0B09E7A70A").IsUnique();

            entity.Property(e => e.Carnet)
                .HasMaxLength(50)
                .HasColumnName("carnet");
            entity.Property(e => e.ContrasenaWhatsapp)
                .HasMaxLength(100)
                .HasColumnName("contrasena_whatsapp");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("correo");
            entity.Property(e => e.DepartamentoId).HasColumnName("departamento_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("telefono");

            entity.HasOne(d => d.Departamento).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuarios_Departamentos");
        });

        modelBuilder.Entity<VwAgentesRole>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_AgentesRoles");

            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .HasColumnName("correo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.NombreDelRol).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
