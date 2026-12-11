using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DemoExzamWdyb.Models;

public partial class DemoEkzamWdybContext : DbContext
{
    public DemoEkzamWdybContext()
    {
    }

    public DemoEkzamWdybContext(DbContextOptions<DemoEkzamWdybContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adre> Adres { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Users> Userss { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=DemoEkzamWdyb;User ID=user10;Password=user10;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adre>(entity =>
        {
            entity.HasKey(e => e.Idadress);

            entity.ToTable("adres");

            entity.Property(e => e.Idadress).HasColumnName("idadress");
            entity.Property(e => e.Adress)
                .HasMaxLength(50)
                .HasColumnName("adress");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articl)
                .HasMaxLength(50)
                .HasColumnName("articl");
            entity.Property(e => e.Cod).HasColumnName("cod");
            entity.Property(e => e.Datedelever).HasColumnName("datedelever");
            entity.Property(e => e.Dateorder).HasColumnName("dateorder");
            entity.Property(e => e.Idadress).HasColumnName("idadress");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.ArticlNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Articl)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_product");

            entity.HasOne(d => d.IdadressNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Idadress)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_adres");

            entity.HasOne(d => d.LoginNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Login)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_users");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Articl);

            entity.ToTable("product");

            entity.Property(e => e.Articl)
                .HasMaxLength(50)
                .HasColumnName("articl");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.Decription)
                .HasMaxLength(150)
                .HasColumnName("decription");
            entity.Property(e => e.Edinicaizm)
                .HasMaxLength(50)
                .HasColumnName("edinicaizm");
            entity.Property(e => e.Fabric)
                .HasMaxLength(50)
                .HasColumnName("fabric");
            entity.Property(e => e.Img)
                .HasMaxLength(50)
                .HasColumnName("img");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Productname)
                .HasMaxLength(50)
                .HasColumnName("productname");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Sale).HasColumnName("sale");
        });

        modelBuilder.Entity<Users>(entity =>
        {
            entity.HasKey(e => e.Login);

            entity.ToTable("users");

            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Flsnames)
                .HasMaxLength(50)
                .HasColumnName("flsnames");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
