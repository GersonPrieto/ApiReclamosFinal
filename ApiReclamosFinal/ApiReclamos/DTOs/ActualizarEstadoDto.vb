Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json.Serialization

Namespace DTOs
    <JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)>
    Public Class ActualizarEstadoDto
        <Required(ErrorMessage:="El estado es obligatorio.")>
        <Range(1, Integer.MaxValue, ErrorMessage:="El identificador de estado debe ser positivo.")>
        Public Property EstadoID As Integer?
    End Class
End Namespace
