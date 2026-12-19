Imports System.Collections.Generic
Imports System.Linq
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions
Imports ApiReclamos.Models
Imports ApiReclamos.Repositories

Namespace Services
    Public Class CatalogoService
        Implements ICatalogoService
        Private ReadOnly _catalogo As ICatalogoRepository

        Public Sub New(catalogo As ICatalogoRepository)
            _catalogo = catalogo
        End Sub

        Public Function CategoriasActivas() As List(Of CategoriaRespuestaDto) Implements ICatalogoService.CategoriasActivas
            Return _catalogo.CategoriasActivas().Select(Function(c) CategoriaDto(c)).ToList()
        End Function

        Public Function CategoriaPorId(id As Integer) As CategoriaRespuestaDto Implements ICatalogoService.CategoriaPorId
            Validaciones.Identificador(id)
            Dim entidad = _catalogo.CategoriaPorId(id)
            If entidad Is Nothing Then Throw New ApiException(404, "No se encontró la categoría.")
            Return CategoriaDto(entidad)
        End Function

        Public Function EstadosDisponibles() As List(Of EstadoRespuestaDto) Implements ICatalogoService.EstadosDisponibles
            Return _catalogo.EstadosDisponibles().Select(Function(e) EstadoDto(e)).ToList()
        End Function

        Public Function EstadoPorId(id As Integer) As EstadoRespuestaDto Implements ICatalogoService.EstadoPorId
            Validaciones.Identificador(id)
            Dim entidad = _catalogo.EstadoPorId(id)
            If entidad Is Nothing Then Throw New ApiException(404, "No se encontró el estado.")
            Return EstadoDto(entidad)
        End Function

        Private Shared Function CategoriaDto(c As CategoriaReclamo) As CategoriaRespuestaDto
            Return New CategoriaRespuestaDto With {
                .CategoriaID = c.CategoriaID, .Nombre = c.Nombre, .Descripcion = c.Descripcion, .Estado = c.Estado}
        End Function

        Private Shared Function EstadoDto(e As EstadoReclamo) As EstadoRespuestaDto
            Return New EstadoRespuestaDto With {.EstadoID = e.EstadoID, .Descripcion = e.Descripcion}
        End Function
    End Class
End Namespace
