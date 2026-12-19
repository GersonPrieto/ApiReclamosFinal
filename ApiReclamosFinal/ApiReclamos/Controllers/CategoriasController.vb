Imports System.Collections.Generic
Imports Microsoft.AspNetCore.Mvc
Imports ApiReclamos.DTOs
Imports ApiReclamos.Services

Namespace Controllers
    <ApiController, Route("api/categorias"), Produces("application/json")>
    <ProducesResponseType(GetType(ErrorRespuestaDto), 500)>
    Public Class CategoriasController
        Inherits ControllerBase
        Private ReadOnly _servicio As ICatalogoService

        Public Sub New(servicio As ICatalogoService)
            _servicio = servicio
        End Sub

        ''' <summary>Obtener todas las categorías activas.</summary>
        <HttpGet, ProducesResponseType(GetType(List(Of CategoriaRespuestaDto)), 200)>
        Public Function ObtenerTodas() As IActionResult
            Return Ok(_servicio.CategoriasActivas())
        End Function

        ''' <summary>Consultar una categoría por identificador, incluyendo su indicador de actividad.</summary>
        <HttpGet("{id:int}"), ProducesResponseType(GetType(CategoriaRespuestaDto), 200)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 400), ProducesResponseType(GetType(ErrorRespuestaDto), 404)>
        Public Function ObtenerPorId(id As Integer) As IActionResult
            Return Ok(_servicio.CategoriaPorId(id))
        End Function
    End Class
End Namespace
