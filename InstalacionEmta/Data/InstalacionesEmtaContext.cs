using InstalacionEmta.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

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

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<EmpresasInstaladora> EmpresasInstaladoras { get; set; }

    public virtual DbSet<Instalaciones> Instalaciones { get; set; }

    public virtual DbSet<InstalacionesTecnicos> InstalacionesTecnicos { get; set; }

    public virtual DbSet<Tecnico> Tecnicos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Acometida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKAcometid3214EC07CA03219F");

            entity.Property(e => e.Fecha_Ejecucion).HasColumnType("datetime");
            entity.Property(e => e.Fecha_Solicitud).HasColumnType("datetime");
            entity.Property(e => e.Imprimir).HasDefaultValue(false);
            entity.Property(e => e.Subir_Archivo).HasMaxLength(255);

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.Acometida)
                .HasForeignKey(d => d.Id_Instalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKAcometidasInstalaciones");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKCategori3214EC07834AC274");

            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CheckList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKCheckLis3214EC07B2FF6F15");

            entity.Property(e => e.Observacion).HasMaxLength(255);

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.CheckLists)
                .HasForeignKey(d => d.Id_Instalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKCheckListsInstalaciones");

            entity.HasOne(d => d.IdUsuariosNavigation).WithMany(p => p.CheckLists)
                .HasForeignKey(d => d.Id_Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKCheckListsUsuarios");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKClientes3214EC073C7E87F6");

            entity.Property(e => e.Apellidos).HasMaxLength(150);
            entity.Property(e => e.Barrio).HasMaxLength(100);
            entity.Property(e => e.Ci).HasMaxLength(20);
            entity.Property(e => e.CodigoPlus).HasMaxLength(50);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Nombres).HasMaxLength(150);
            entity.Property(e => e.Piso).HasMaxLength(20);
            entity.Property(e => e.Razon_Social).HasMaxLength(150);
        });

        modelBuilder.Entity<EmpresasInstaladora>(entity =>
        {
            entity.ToTable("Empresas_Instaladoras");
            entity.HasKey(e => e.Id).HasName("PKEmpresas3214EC076F86A3F0");

            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Razon_Social).HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Instalaciones>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKInstalac3214EC07F0E6C8B2");

            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.Fecha_Ingreso).HasColumnType("datetime");
            entity.Property(e => e.Numero_Instalacion).HasMaxLength(50);

            entity.HasOne(d => d.IdCategoriasNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.Id_Categorias)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKInstalacionCategorias");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.Id_Cliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKInstalacionCliente");

            entity.HasOne(d => d.IdEmpresasNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.Id_Empresas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKInstalacionesEmpresas");

            entity.HasOne(d => d.IdUsuariosNavigation).WithMany(p => p.Instalaciones)
                .HasForeignKey(d => d.Id_Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKInstalacionesUsuarios");
        });

        modelBuilder.Entity<InstalacionesTecnicos>(entity =>
        {
            entity.ToTable("Instalaciones_Tecnicos");
            entity.HasKey(e => e.Id).HasName("PKInstalac3214EC072C737F14");

            entity.Property(e => e.Tipo_Tecnico).HasMaxLength(100);

            entity.HasOne(d => d.IdInstalacionesNavigation).WithMany(p => p.InstalacionesTecnicos)
                .HasForeignKey(d => d.Id_Instalaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKITInstalaciones");

            entity.HasOne(d => d.IdTecnicosNavigation).WithMany(p => p.InstalacionesTecnicos)
                .HasForeignKey(d => d.Id_Tecnicos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKITTecnicos");
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKTecnicos3214EC07ABE66C9F");

            entity.Property(e => e.Apellido).HasMaxLength(100);
            entity.Property(e => e.Especialidad).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PKUsuarios3214EC07147D70E1");

            entity.HasIndex(e => e.Correo, "UQUsuarios60695A199C4BDBD0").IsUnique();

            entity.Property(e => e.Apellido).HasMaxLength(150);
            entity.Property(e => e.Carnet).HasMaxLength(50);
            entity.Property(e => e.Clave).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Rol).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
