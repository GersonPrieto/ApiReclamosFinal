Imports System.Collections.Generic
Imports Microsoft.AspNetCore.Mvc
Imports ApiReclamos.DTOs
Imports ApiReclamos.Services

Namespace Controllers
    <ApiController, Route("api/reclamos"), Produces("application/json")>
    <ProducesResponseType(GetType(ErrorRespuestaDto), 500)>
    Public Class ReclamosController
        Inherits ControllerBase
        Private ReadOnly _servicio As IReclamoService

        Public Sub New(servicio As IReclamoService)
            _servicio = servicio
        End Sub

        ''' <summary>Registrar un reclamo. El número, el estado Pendiente y la fecha se asignan automáticamente.</summary>
        ''' <remarks>Solo se aceptan nombreSolicitante, documento, asunto, categoriaID y descripcion.</remarks>
        <HttpPost, ProducesResponseType(GetType(ReclamoRespuestaDto), 201)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 400), ProducesResponseType(GetType(ErrorRespuestaDto), 404)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 409)>
        Public Function Crear(<FromBody> dto As ReclamoCrearDto) As IActionResult
            Dim creado = _servicio.Crear(dto)
            Return CreatedAtAction(NameOf(ObtenerPorId), New With {.id = creado.ReclamoID}, creado)
        End Function

        ''' <summary>Listar los reclamos con el nombre de su categoría y estado.</summary>
        <HttpGet, ProducesResponseType(GetType(List(Of ReclamoRespuestaDto)), 200)>
        Public Function ObtenerTodos() As IActionResult
            Return Ok(_servicio.ObtenerTodos())
        End Function

        ''' <summary>Consultar el detalle completo de un reclamo. Devuelve 404 si no existe.</summary>
        <HttpGet("{id:int}"), ProducesResponseType(GetType(ReclamoRespuestaDto), 200)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 400), ProducesResponseType(GetType(ErrorRespuestaDto), 404)>
        Public Function ObtenerPorId(id As Integer) As IActionResult
            Return Ok(_servicio.ObtenerPorId(id))
        End Function

        ''' <summary>Actualizar únicamente el estado de un reclamo existente.</summary>
        ''' <remarks>El cuerpo debe contener estadoID. Se conservan el número, la fecha y los demás datos.</remarks>
        <HttpPatch("{id:int}/estado"), ProducesResponseType(GetType(ReclamoRespuestaDto), 200)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 400), ProducesResponseType(GetType(ErrorRespuestaDto), 404)>
        <ProducesResponseType(GetType(ErrorRespuestaDto), 409)>
        Public Function ActualizarEstado(id As Integer, <FromBody> dto As ActualizarEstadoDto) As IActionResult
            Return Ok(_servicio.ActualizarEstado(id, dto))
        End Function
    End Class
End Namespace
