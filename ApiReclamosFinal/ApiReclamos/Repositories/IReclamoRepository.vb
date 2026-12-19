Imports System.Collections.Generic
Imports ApiReclamos.Models

Namespace Repositories
    Public Interface IReclamoRepository
        Function ObtenerTodos() As List(Of Reclamo)
        Function ObtenerPorId(id As Integer) As Reclamo
        Sub Agregar(reclamo As Reclamo)
        Sub Guardar()
    End Interface
End Namespace
