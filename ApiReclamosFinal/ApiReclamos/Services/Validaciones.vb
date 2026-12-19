Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Linq
Imports ApiReclamos.Exceptions

Namespace Services
    Friend Module Validaciones
        Public Sub Identificador(id As Integer)
            If id <= 0 Then Throw New ApiException(400, "El identificador debe ser mayor que cero.")
        End Sub

        Public Sub Entrada(dto As Object)
            If dto Is Nothing Then Throw New ApiException(400, "El cuerpo de la solicitud es obligatorio.")
            Dim resultados As New List(Of ValidationResult)()
            If Not Validator.TryValidateObject(dto, New ValidationContext(dto), resultados, validateAllProperties:=True) Then
                Throw New ApiException(400, String.Join(" ", resultados.Select(Function(r) r.ErrorMessage)))
            End If
        End Sub
    End Module
End Namespace
