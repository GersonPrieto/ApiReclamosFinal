Imports System.Collections.Generic
Imports ApiReclamos.DTOs

Namespace Services
    Public Interface ICatalogoService
        Function CategoriasActivas() As List(Of CategoriaRespuestaDto)
        Function CategoriaPorId(id As Integer) As CategoriaRespuestaDto
        Function EstadosDisponibles() As List(Of EstadoRespuestaDto)
        Function EstadoPorId(id As Integer) As EstadoRespuestaDto
    End Interface
End Namespace
