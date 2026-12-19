Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json.Serialization

Namespace DTOs
    ' Rechaza estadoID, fechaRegistro y cualquier otro campo ajeno al contrato de creación.
    <JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)>
    Public Class ReclamoCrearDto
        <Required(ErrorMessage:="El nombre del solicitante es obligatorio.")>
        <StringLength(150, ErrorMessage:="El nombre del solicitante admite hasta 150 caracteres.")>
        Public Property NombreSolicitante As String

        <Required(ErrorMessage:="El documento es obligatorio.")>
        <StringLength(30, ErrorMessage:="El documento admite hasta 30 caracteres.")>
        Public Property Documento As String

        <Required(ErrorMessage:="El asunto es obligatorio.")>
        <StringLength(150, ErrorMessage:="El asunto admite hasta 150 caracteres.")>
        Public Property Asunto As String

        <Required(ErrorMessage:="La categoría es obligatoria.")>
        <Range(1, Integer.MaxValue, ErrorMessage:="El identificador de categoría debe ser positivo.")>
        Public Property CategoriaID As Integer?

        <Required(ErrorMessage:="La descripción del reclamo es obligatoria.")>
        Public Property Descripcion As String
    End Class
End Namespace
