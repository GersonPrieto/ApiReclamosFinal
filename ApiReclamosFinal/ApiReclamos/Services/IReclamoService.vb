Imports System.Collections.Generic
Imports ApiReclamos.DTOs

Namespace Services
    Public Interface IReclamoService
        Function Crear(dto As ReclamoCrearDto) As ReclamoRespuestaDto
        Function ObtenerTodos() As List(Of ReclamoRespuestaDto)
        Function ObtenerPorId(id As Integer) As ReclamoRespuestaDto
        Function ActualizarEstado(id As Integer, dto As ActualizarEstadoDto) As ReclamoRespuestaDto
    End Interface
End Namespace
