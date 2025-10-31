using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SistemaVenta.Model.Entities;

namespace SistemaVenta.DAL.DBContext;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<Detalleventa> Detalleventa { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Menurol> Menurols { get; set; }

    public virtual DbSet<Numerodocumento> Numerodocumentos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Idcategoria).HasName("categoria_pkey");

            entity.Property(e => e.Esactivo).HasDefaultValue(true);
            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Detalleventa>(entity =>
        {
            entity.HasKey(e => e.Iddetalleventa).HasName("detalleventa_pkey");

            entity.HasOne(d => d.IdproductoNavigation).WithMany(p => p.Detalleventa).HasConstraintName("detalleventa_idproducto_fkey");

            entity.HasOne(d => d.IdventaNavigation).WithMany(p => p.Detalleventa).HasConstraintName("detalleventa_idventa_fkey");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Idmenu).HasName("menu_pkey");
        });

        modelBuilder.Entity<Menurol>(entity =>
        {
            entity.HasKey(e => e.Idmenurol).HasName("menurol_pkey");

            entity.HasOne(d => d.IdmenuNavigation).WithMany(p => p.Menurols).HasConstraintName("menurol_idmenu_fkey");

            entity.HasOne(d => d.IdrolNavigation).WithMany(p => p.Menurols).HasConstraintName("menurol_idrol_fkey");
        });

        modelBuilder.Entity<Numerodocumento>(entity =>
        {
            entity.HasKey(e => e.Idnumerodocumento).HasName("numerodocumento_pkey");

            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Idproducto).HasName("producto_pkey");

            entity.Property(e => e.Esactivo).HasDefaultValue(true);
            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdcategoriaNavigation).WithMany(p => p.Productos).HasConstraintName("producto_idcategoria_fkey");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Idrol).HasName("rol_pkey");

            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Idusuario).HasName("usuario_pkey");

            entity.Property(e => e.Esactivo).HasDefaultValue(true);
            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdrolNavigation).WithMany(p => p.Usuarios).HasConstraintName("usuario_idrol_fkey");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Idventa).HasName("venta_pkey");

            entity.Property(e => e.Fecharegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
