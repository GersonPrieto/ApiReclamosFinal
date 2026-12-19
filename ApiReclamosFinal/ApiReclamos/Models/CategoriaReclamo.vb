Imports System.Collections.Generic

Namespace Models
    Public Class CategoriaReclamo
        Public Property CategoriaID As Integer
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property Estado As Boolean
        Public Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()
    End Class
End Namespace
