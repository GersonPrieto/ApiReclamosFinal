Imports System.Collections.Generic
Imports System.Linq
Imports Microsoft.EntityFrameworkCore
Imports ApiReclamos.Data
Imports ApiReclamos.Models

Namespace Repositories
    Public Class CatalogoRepository
        Implements ICatalogoRepository
        Private ReadOnly _contexto As AppDbContext

        Public Sub New(contexto As AppDbContext)
            _contexto = contexto
        End Sub

        Public Function CategoriasActivas() As List(Of CategoriaReclamo) Implements ICatalogoRepository.CategoriasActivas
            Return _contexto.CategoriasReclamos.AsNoTracking().Where(Function(c) c.Estado).
                OrderBy(Function(c) c.CategoriaID).ToList()
        End Function

        Public Function CategoriaPorId(id As Integer) As CategoriaReclamo Implements ICatalogoRepository.CategoriaPorId
            Return _contexto.CategoriasReclamos.Find(id)
        End Function

        Public Function EstadosDisponibles() As List(Of EstadoReclamo) Implements ICatalogoRepository.EstadosDisponibles
            Return _contexto.EstadosReclamos.AsNoTracking().OrderBy(Function(e) e.EstadoID).ToList()
        End Function

        Public Function EstadoPorId(id As Integer) As EstadoReclamo Implements ICatalogoRepository.EstadoPorId
            Return _contexto.EstadosReclamos.Find(id)
        End Function

        Public Function EstadoPendiente() As EstadoReclamo Implements ICatalogoRepository.EstadoPendiente
            Return _contexto.EstadosReclamos.SingleOrDefault(Function(e) e.Descripcion = "Pendiente")
        End Function
    End Class
End Namespace
