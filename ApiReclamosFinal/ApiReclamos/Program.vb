Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.OpenApi
Imports ApiReclamos.Data
Imports ApiReclamos.DTOs
Imports ApiReclamos.Middleware
Imports ApiReclamos.Repositories
Imports ApiReclamos.Services

Public Class Program
    Public Shared Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        Dim conexion = builder.Configuration.GetConnectionString("ReclamosDB")
        If String.IsNullOrWhiteSpace(conexion) Then Throw New InvalidOperationException("Falta la conexión ReclamosDB.")
        builder.Services.AddDbContext(Of AppDbContext)(Sub(o) o.UseSqlServer(conexion))
        builder.Services.AddScoped(Of ICatalogoRepository, CatalogoRepository)()
        builder.Services.AddScoped(Of IReclamoRepository, ReclamoRepository)()
        builder.Services.AddScoped(Of ICatalogoService, CatalogoService)()
        builder.Services.AddScoped(Of IReclamoService, ReclamoService)()
        builder.Services.AddControllers().ConfigureApiBehaviorOptions(
            Sub(opciones)
                opciones.InvalidModelStateResponseFactory =
                    Function(contexto)
                        Dim errores As New Dictionary(Of String, String())()
                        For Each campo In contexto.ModelState
                            If campo.Value.Errors.Count > 0 Then
                                errores(campo.Key) = campo.Value.Errors.Select(
                                    Function(e) If(e.Exception IsNot Nothing OrElse String.IsNullOrWhiteSpace(e.ErrorMessage),
                                        "El JSON contiene propiedades no permitidas o valores inválidos.", e.ErrorMessage)).ToArray()
                            End If
                        Next
                        Return New BadRequestObjectResult(New ErrorRespuestaDto With {
                            .Codigo = 400, .Mensaje = "Revise los datos enviados.",
                            .TraceId = contexto.HttpContext.TraceIdentifier, .Errores = errores})
                    End Function
            End Sub)
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen(
            Sub(opciones)
                opciones.SwaggerDoc("v1", New OpenApiInfo With {
                    .Title = "API de Reclamos", .Version = "v1",
                    .Description = "Registro y seguimiento de reclamos. Examen final de Programación Orientada por Eventos Avanzada."})
                Dim xml = Path.Combine(AppContext.BaseDirectory, "ApiReclamos.xml")
                If File.Exists(xml) Then opciones.IncludeXmlComments(xml)
            End Sub)

        Dim app = builder.Build()
        If args.Contains("--preparar-db") OrElse args.Contains("--exportar-sql") Then
            Using scope = app.Services.CreateScope()
                Dim contexto = scope.ServiceProvider.GetRequiredService(Of AppDbContext)()
                If args.Contains("--exportar-sql") Then
                    Dim directorio = Path.Combine(Directory.GetCurrentDirectory(), "sql")
                    Directory.CreateDirectory(directorio)
                    Dim ruta = Path.Combine(directorio, "ReclamosDB.sql")
                    Dim encabezado = "-- Script para una base nueva o vacía. Incluye los datos iniciales." & Environment.NewLine &
                        "IF DB_ID(N'ReclamosDB') IS NULL EXEC(N'CREATE DATABASE [ReclamosDB]');" & Environment.NewLine &
                        "GO" & Environment.NewLine & "USE [ReclamosDB];" & Environment.NewLine & "GO" & Environment.NewLine
                    File.WriteAllText(ruta, encabezado & contexto.Database.GenerateCreateScript())
                    Console.WriteLine("Script exportado: " & ruta)
                Else
                    contexto.Database.EnsureCreated()
                    Dim categorias = contexto.CategoriasReclamos.Count()
                    Dim estados = contexto.EstadosReclamos.Count()
                    If Not contexto.EstadosReclamos.Any(Function(e) e.Descripcion = "Pendiente") Then
                        Throw New InvalidOperationException("La base no contiene el estado Pendiente. Revise los datos iniciales.")
                    End If
                    Console.WriteLine($"ReclamosDB preparada. Categorías: {categorias}. Estados: {estados}.")
                End If
            End Using
            Return
        End If
        app.UseMiddleware(Of ExceptionMiddleware)()
        app.UseSwagger()
        app.UseSwaggerUI()
        Dim inicio As Func(Of String) = Function() "API de reclamos en funcionamiento. Documentación en /swagger."
        app.MapGet("/", inicio)
        app.MapControllers()
        app.Run()
    End Sub
End Class
