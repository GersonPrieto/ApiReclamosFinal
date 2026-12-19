Imports System.Collections.Generic
Imports ApiReclamos.Models

Namespace Repositories
    Public Interface ICatalogoRepository
        Function CategoriasActivas() As List(Of CategoriaReclamo)
        Function CategoriaPorId(id As Integer) As CategoriaReclamo
        Function EstadosDisponibles() As List(Of EstadoReclamo)
        Function EstadoPorId(id As Integer) As EstadoReclamo
        Function EstadoPendiente() As EstadoReclamo
    End Interface
End Namespace
