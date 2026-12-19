Imports System
Imports System.Collections.Generic
Imports System.Data.SqlTypes
Imports System.Linq
Imports ApiReclamos.DTOs
Imports ApiReclamos.Exceptions
Imports ApiReclamos.Models
Imports ApiReclamos.Repositories

Namespace Services
    Public Class ReclamoService
        Implements IReclamoService
        Private ReadOnly _reclamos As IReclamoRepository
        Private ReadOnly _catalogo As ICatalogoRepository

        Public Sub New(reclamos As IReclamoRepository, catalogo As ICatalogoRepository)
            _reclamos = reclamos
            _catalogo = catalogo
        End Sub

        Public Function Crear(dto As ReclamoCrearDto) As ReclamoRespuestaDto Implements IReclamoService.Crear
            Validaciones.Entrada(dto)
            Dim categoria = _catalogo.CategoriaPorId(dto.CategoriaID.Value)
            If categoria Is Nothing Then Throw New ApiException(404, "La categoría indicada no existe.")
            If Not categoria.Estado Then Throw New ApiException(409, "La categoría indicada está inactiva.")
            Dim pendiente = _catalogo.EstadoPendiente()
            If pendiente Is Nothing Then Throw New InvalidOperationException("No se configuró el estado inicial Pendiente.")

            ' La precisión se ajusta al tipo DATETIME definido en la consigna.
            Dim fecha = DateTime.SpecifyKind(New SqlDateTime(DateTime.UtcNow).Value, DateTimeKind.Utc)
            Dim entidad As New Reclamo With {
                .NumeroReclamo = "REC-" & Guid.NewGuid().ToString("N").Substring(0, 26).ToUpperInvariant(),
                .NombreSolicitante = dto.NombreSolicitante.Trim(),
                .Documento = dto.Documento.Trim(), .Asunto = dto.Asunto.Trim(),
                .CategoriaID = categoria.CategoriaID, .Categoria = categoria,
                .Descripcion = dto.Descripcion.Trim(),
                .EstadoID = pendiente.EstadoID, .Estado = pendiente, .FechaRegistro = fecha}
            _reclamos.Agregar(entidad)
            Return Respuesta(entidad)
        End Function

        Public Function ObtenerTodos() As List(Of ReclamoRespuestaDto) Implements IReclamoService.ObtenerTodos
            Return _reclamos.ObtenerTodos().Select(Function(r) Respuesta(r)).ToList()
        End Function

        Public Function ObtenerPorId(id As Integer) As ReclamoRespuestaDto Implements IReclamoService.ObtenerPorId
            Validaciones.Identificador(id)
            Return Respuesta(Buscar(id))
        End Function

        Public Function ActualizarEstado(id As Integer, dto As ActualizarEstadoDto) As ReclamoRespuestaDto _
            Implements IReclamoService.ActualizarEstado
            Validaciones.Identificador(id)
            Validaciones.Entrada(dto)
            Dim entidad = Buscar(id)
            Dim estado = _catalogo.EstadoPorId(dto.EstadoID.Value)
            If estado Is Nothing Then Throw New ApiException(404, "El estado indicado no existe.")
            entidad.EstadoID = estado.EstadoID
            entidad.Estado = estado
            _reclamos.Guardar()
            Return Respuesta(entidad)
        End Function

        Private Function Buscar(id As Integer) As Reclamo
            Dim entidad = _reclamos.ObtenerPorId(id)
            If entidad Is Nothing Then Throw New ApiException(404, "No se encontró el reclamo.")
            Return entidad
        End Function

        Private Shared Function Respuesta(r As Reclamo) As ReclamoRespuestaDto
            Return New ReclamoRespuestaDto With {
                .ReclamoID = r.ReclamoID, .NumeroReclamo = r.NumeroReclamo,
                .NombreSolicitante = r.NombreSolicitante, .Documento = r.Documento,
                .Asunto = r.Asunto, .CategoriaID = r.CategoriaID, .NombreCategoria = r.Categoria.Nombre,
                .Descripcion = r.Descripcion, .EstadoID = r.EstadoID, .NombreEstado = r.Estado.Descripcion,
                .FechaRegistro = DateTime.SpecifyKind(r.FechaRegistro, DateTimeKind.Utc)}
        End Function
    End Class
End Namespace
