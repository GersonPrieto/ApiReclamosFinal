Imports System.Collections.Generic
Imports System.Linq
Imports Microsoft.EntityFrameworkCore
Imports ApiReclamos.Data
Imports ApiReclamos.Models

Namespace Repositories
    Public Class ReclamoRepository
        Implements IReclamoRepository
        Private ReadOnly _contexto As AppDbContext

        Public Sub New(contexto As AppDbContext)
            _contexto = contexto
        End Sub

        Public Function ObtenerTodos() As List(Of Reclamo) Implements IReclamoRepository.ObtenerTodos
            Return _contexto.Reclamos.AsNoTracking().Include(Function(r) r.Categoria).
                Include(Function(r) r.Estado).OrderByDescending(Function(r) r.ReclamoID).ToList()
        End Function

        Public Function ObtenerPorId(id As Integer) As Reclamo Implements IReclamoRepository.ObtenerPorId
            Return _contexto.Reclamos.Include(Function(r) r.Categoria).Include(Function(r) r.Estado).
                SingleOrDefault(Function(r) r.ReclamoID = id)
        End Function

        Public Sub Agregar(reclamo As Reclamo) Implements IReclamoRepository.Agregar
            _contexto.Reclamos.Add(reclamo)
            _contexto.SaveChanges()
        End Sub

        Public Sub Guardar() Implements IReclamoRepository.Guardar
            _contexto.SaveChanges()
        End Sub
    End Class
End Namespace
