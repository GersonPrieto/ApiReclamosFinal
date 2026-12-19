Imports Microsoft.EntityFrameworkCore
Imports ApiReclamos.Models

Namespace Data
    Public Class AppDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of AppDbContext))
            MyBase.New(options)
        End Sub

        Public Property CategoriasReclamos As DbSet(Of CategoriaReclamo)
        Public Property EstadosReclamos As DbSet(Of EstadoReclamo)
        Public Property Reclamos As DbSet(Of Reclamo)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            Dim categorias = modelBuilder.Entity(Of CategoriaReclamo)()
            categorias.ToTable("CategoriasReclamos")
            categorias.HasKey(Function(c) c.CategoriaID)
            categorias.Property(Function(c) c.CategoriaID).ValueGeneratedOnAdd()
            categorias.Property(Function(c) c.Nombre).HasMaxLength(100).IsRequired()
            categorias.Property(Function(c) c.Descripcion).HasMaxLength(100).IsRequired()
            categorias.Property(Function(c) c.Estado).IsRequired()
            categorias.HasData(
                New CategoriaReclamo With {.CategoriaID = 1, .Nombre = "Servicios digitales", .Descripcion = "Acceso y funcionamiento de plataformas", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 2, .Nombre = "Atención al usuario", .Descripcion = "Consultas sobre la atención recibida", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 3, .Nombre = "Equipamiento", .Descripcion = "Incidentes con equipos e instalaciones", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 4, .Nombre = "Servicios discontinuados", .Descripcion = "Categoría inactiva conservada para consultas", .Estado = False})

            Dim estados = modelBuilder.Entity(Of EstadoReclamo)()
            estados.ToTable("EstadosReclamos")
            estados.HasKey(Function(e) e.EstadoID)
            estados.Property(Function(e) e.EstadoID).ValueGeneratedOnAdd()
            estados.Property(Function(e) e.Descripcion).HasMaxLength(100).IsRequired()
            estados.HasIndex(Function(e) e.Descripcion).IsUnique()
            estados.HasData(
                New EstadoReclamo With {.EstadoID = 1, .Descripcion = "Pendiente"},
                New EstadoReclamo With {.EstadoID = 2, .Descripcion = "En proceso"},
                New EstadoReclamo With {.EstadoID = 3, .Descripcion = "Resuelto"},
                New EstadoReclamo With {.EstadoID = 4, .Descripcion = "Cerrado"})

            Dim reclamos = modelBuilder.Entity(Of Reclamo)()
            reclamos.ToTable("Reclamos")
            reclamos.HasKey(Function(r) r.ReclamoID)
            reclamos.Property(Function(r) r.ReclamoID).ValueGeneratedOnAdd()
            reclamos.Property(Function(r) r.NumeroReclamo).HasMaxLength(30).IsRequired()
            reclamos.HasAlternateKey(Function(r) r.NumeroReclamo).HasName("UQ_Reclamos_NumeroReclamo")
            reclamos.Property(Function(r) r.NombreSolicitante).HasMaxLength(150).IsRequired()
            reclamos.Property(Function(r) r.Documento).HasMaxLength(30).IsRequired()
            reclamos.Property(Function(r) r.Asunto).HasMaxLength(150).IsRequired()
            reclamos.Property(Function(r) r.Descripcion).IsRequired()
            reclamos.Property(Function(r) r.FechaRegistro).HasColumnType("datetime").IsRequired()
            reclamos.HasOne(Function(r) r.Categoria).WithMany(Function(c) c.Reclamos).
                HasForeignKey(Function(r) r.CategoriaID).IsRequired().OnDelete(DeleteBehavior.Restrict)
            reclamos.HasOne(Function(r) r.Estado).WithMany(Function(e) e.Reclamos).
                HasForeignKey(Function(r) r.EstadoID).IsRequired().OnDelete(DeleteBehavior.Restrict)
        End Sub
    End Class
End Namespace
