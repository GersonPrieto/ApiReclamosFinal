Imports System.Collections.Generic
Imports Microsoft.AspNetCore.Mvc
Imports ApiReclamos.DTOs
Imports ApiReclamos.Services

Namespace Controllers
    <ApiController, Route("api/estados"), Produces("application/json")>
    <ProducesResponseType(GetType(ErrorRespuestaDto), 500)>
    Public Class EstadosController
        Inherits ControllerBase
        Private ReadOnly _servicio As ICatalogoService

        Public Sub New(servicio As ICatalogoService)
            _servicio = servicio
        End Sub

        ''' <summary>Obtener todos los estados disponibles para los reclamos.</summary>
        <HttpGet, ProducesResponseType(GetType(List(Of EstadoRespuestaDto)), 200)>
        Public Function ObtenerTodos() As IActionResult
            Return Ok(_servicio.EstadosDisponibles())
        End Function

        ''' <summary>Consultar un estado por identificador.</summary>
        <HttpGet("{id:int}"), ProducesResponseType(GetType(EstadoRespuestaDto), 200)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 400), ProducesResponseType(GetType(ErrorRespuestaDto), 404)>
        Public Function ObtenerPorId(id As Integer) As IActionResult
            Return Ok(_servicio.EstadoPorId(id))
        End Function
    End Class
End Namespace
