Imports System

Namespace DTOs
    Public Class ReclamoRespuestaDto
        Public Property ReclamoID As Integer
        Public Property NumeroReclamo As String
        Public Property NombreSolicitante As String
        Public Property Documento As String
        Public Property Asunto As String
        Public Property CategoriaID As Integer
        Public Property NombreCategoria As String
        Public Property Descripcion As String
        Public Property EstadoID As Integer
        Public Property NombreEstado As String
        Public Property FechaRegistro As DateTime
    End Class
End Namespace
