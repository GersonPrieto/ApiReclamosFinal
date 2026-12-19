Imports System
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.Data.SqlClient
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Logging
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions

Namespace Middleware
    Public Class ExceptionMiddleware
        Private ReadOnly _siguiente As RequestDelegate
        Private ReadOnly _logger As ILogger(Of ExceptionMiddleware)

        Public Sub New(siguiente As RequestDelegate, logger As ILogger(Of ExceptionMiddleware))
            _siguiente = siguiente
            _logger = logger
        End Sub

        Public Async Function InvokeAsync(contexto As HttpContext) As Task
            Dim respuesta As ErrorRespuestaDto = Nothing
            Try
                Await _siguiente(contexto)
            Catch ex As Exception
                If contexto.Response.HasStarted Then Throw
                Dim codigo = 500
                Dim mensaje = "Ocurrió un error inesperado. Intente nuevamente."
                Dim negocio = TryCast(ex, ApiException)
                Dim sql = TryCast(ex.GetBaseException(), SqlException)
                If negocio IsNot Nothing Then
                    codigo = negocio.Codigo
                    mensaje = negocio.Message
                ElseIf TypeOf ex Is DbUpdateException AndAlso sql IsNot Nothing Then
                    Select Case sql.Number
                        Case 2601, 2627
                            codigo = 409
                            mensaje = "No se pudo asignar un número de reclamo único. Intente nuevamente."
                        Case 547
                            codigo = 409
                            mensaje = "La operación entra en conflicto con los datos relacionados."
                    End Select
                ElseIf TypeOf ex Is BadHttpRequestException Then
                    codigo = 400
                    mensaje = "La solicitud enviada no es válida."
                End If
                If codigo = 500 Then _logger.LogError(ex, "Error inesperado. TraceId: {TraceId}", contexto.TraceIdentifier)
                respuesta = New ErrorRespuestaDto With {
                    .Codigo = codigo, .Mensaje = mensaje, .TraceId = contexto.TraceIdentifier}
            End Try
            If respuesta IsNot Nothing Then
                contexto.Response.Clear()
                contexto.Response.StatusCode = respuesta.Codigo
                Await contexto.Response.WriteAsJsonAsync(respuesta)
            End If
        End Function
    End Class
End Namespace
