Imports System.Collections.Generic

Namespace Models
    Public Class EstadoReclamo
        Public Property EstadoID As Integer
        Public Property Descripcion As String
        Public Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()
    End Class
End Namespace
