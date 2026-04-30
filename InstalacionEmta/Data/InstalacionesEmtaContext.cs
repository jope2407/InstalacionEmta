using System;
using System.Collections.Generic;
using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;

namespace InstalacionEmta.Data;

public partial class InstalacionesEmtaContext : DbContext
{
    public InstalacionesEmtaContext()
    {
    }

    public InstalacionesEmtaContext(DbContextOptions<InstalacionesEmtaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Acometida> Acometidas { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<CheckList> CheckLists { get; set; }

    public virtual DbSet<EmpresasInstaladora> EmpresasInstaladoras { get; set; }

    public virtual DbSet<Instalacione> Instalaciones { get; set; }

    public virtual DbSet<InstalacionesTecnicos> InstalacionesTecnicos { get; set; }

    public virtual DbSet<Tecnico> Tecnicos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=PAOLITA\\SQLEXPRESS;Initial Catalog=InstalacionesEmta;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Acometida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Acometid__3214EC0745381436");

            entity.Property(e => e.FechaEjecucion)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Ejecucion");
            entity.Property(e => e.FechaSolicitud)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Solicitud");
            entity.Property(e => e.IdInstalaciones).HasColumnName("Id_Instalaciones");
            entity.Property(e => e.Imprimir).HasDefaultValue(false);
            entity.Property(e => e.SubirArchivo)
                .HasMaxLength(255)
                .HasColumnName("Subir_Archivo");

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.Acometida)
                .HasForeignKey(d => d.IdInstalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Acometidas_Instalaciones");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07D308C6E7");

            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CheckList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CheckLis__3214EC076D7EDE1C");

            entity.Property(e => e.IdInstalaciones).HasColumnName("Id_Instalaciones");
            entity.Property(e => e.IdUsuarios).HasColumnName("Id_Usuarios");
            entity.Property(e => e.Observacion).HasMaxLength(255);

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.CheckLists)
                .HasForeignKey(d => d.IdInstalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CheckLists_Instalaciones");

            entity.HasOne(d => d.IdUsuariosNavigation).WithMany(p => p.CheckLists)
                .HasForeignKey(d => d.IdUsuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CheckLists_Usuarios");
        });

        modelBuilder.Entity<EmpresasInstaladora>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Empresas__3214EC07E744ECBE");

            entity.ToTable("Empresas_Instaladoras");

            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("Razon_Social");
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Instalacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Instalac__3214EC07CA190DBC");

            entity.Property(e => e.Barrio).HasMaxLength(100);
            entity.Property(e => e.Ci).HasMaxLength(20);
            entity.Property(e => e.CodigoPlus)
                .HasMaxLength(50)
                .HasColumnName("Codigo_Plus");
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Ingreso");
            entity.Property(e => e.IdCategorias).HasColumnName("Id_Categorias");
            entity.Property(e => e.IdEmpresas).HasColumnName("Id_Empresas");
            entity.Property(e => e.IdUsuarios).HasColumnName("Id_Usuarios");
            entity.Property(e => e.Nombres).HasMaxLength(150);
            entity.Property(e => e.NumeroInstalacion)
                .HasMaxLength(50)
                .HasColumnName("Numero_Instalacion");
            entity.Property(e => e.Piso).HasMaxLength(20);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("Razon_Social");

            entity.HasOne(d => d.IdCategoriasNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.IdCategorias)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instalacion_Categoria");

            entity.HasOne(d => d.IdEmpresasNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.IdEmpresas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instalacion_Empresa");

            entity.HasOne(d => d.IdUsuariosNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.IdUsuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instalacion_Usuarios");
        });

        modelBuilder.Entity<InstalacionesTecnico>(entity =>
        {
            entity.HasKey(e => new { e.IdInstalaciones, e.IdTecnicos });

            entity.ToTable("Instalaciones_Tecnicos");

            entity.Property(e => e.IdInstalaciones).HasColumnName("Id_Instalaciones");
            entity.Property(e => e.IdTecnicos).HasColumnName("Id_Tecnicos");
            entity.Property(e => e.TipoTecnico)
                .HasMaxLength(100)
                .HasColumnName("Tipo_Tecnico");

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.InstalacionesTecnicos)
                .HasForeignKey(d => d.IdInstalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IT_Instalaciones");

            entity.HasOne(d => d.IdTecnicosNavigation).WithMany(p => p.InstalacionesTecnicos)
                .HasForeignKey(d => d.IdTecnicos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IT_Tecnicos");
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tecnicos__3214EC0775A9B424");

            entity.Property(e => e.Apellido).HasMaxLength(100);
            entity.Property(e => e.Especialidad).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC0757881422");

            entity.HasIndex(e => e.Correo, "UQ__Usuarios__60695A1968F6BBC2").IsUnique();

            entity.Property(e => e.Apellido).HasMaxLength(150);
            entity.Property(e => e.Carnet).HasMaxLength(255);
            entity.Property(e => e.Clave).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Rol).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
