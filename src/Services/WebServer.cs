using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using MonitoringFieldTeam.Models;
using MonitoringFieldTeam.Entities;
using MonitoringFieldTeam.WebScraper;
using MonitoringFieldTeam.Helpers;

namespace MonitoringFieldTeam.Service;

public static class WebServer
{
  private static readonly object _lock = new();
  private static readonly string ROOT = Configuration.GetString("DATAPATH");
  public static string BuildFileUrl(HttpRequest request, string fullPath)
  {
    if (!fullPath.StartsWith(ROOT, StringComparison.OrdinalIgnoreCase))
      throw new Exception("O arquivo exportado foi salvo fora da pasta compartilhada!");
    var relativePath = Path.GetRelativePath(ROOT, fullPath).Replace('\\', '/');
    return $"{request.Scheme}://{request.Host}/{relativePath}";
  }
  public static void Run(WebHandler.WebHandler handler)
  {
    // DONE - Implement multi-port instance
    var builder = WebApplication.CreateBuilder();
    var app = builder.Build();
    app.UseStaticFiles(new StaticFileOptions
    {
      RequestPath = "",
      FileProvider = new PhysicalFileProvider(ROOT)
    });
    app.MapGet("/", async (HttpContext context) =>
    {
      try
      {
        using var reader = new StreamReader(context.Request.Body);
        var payload = await reader.ReadToEndAsync();
        if (string.IsNullOrEmpty(payload))
        {
          if (!handler.GetElements("SEARCHBAR_LOGO", WebHandler.WAITSEC.Medio).Any())
            return Results.Problem("A página está inacessível!", statusCode: 500);
          return Results.Ok();
        }
        var requestInfo = JsonSerializer.Deserialize<RequestInfo>(payload);
        if (requestInfo is null)
          return Results.Ok();
        lock (_lock)
        {
          var responseInfo = new ResponseInfo();
          var workHandler = new ServicoHandler(handler, requestInfo.nota, requestInfo.aid);
          workHandler.SearchAndEnterActivity();
          if (requestInfo.info.Contains("INF"))
            responseInfo.Informacoes = workHandler.GetActivityGeneralInfo();
          if (requestInfo.info.Contains("COD"))
            responseInfo.Finalizacoes = workHandler.GetActivityClosings();
          if (requestInfo.info.Contains("MAT"))
            responseInfo.Materiais = workHandler.GetActivityMaterials();
          if (requestInfo.info.Contains("TOI"))
            responseInfo.Ocorrencias = workHandler.GetActivityOcorrencias();
          // DONE - convert from local file path to remote resource path
          if (requestInfo.info.Contains("JPG"))
            responseInfo.Capturas = workHandler.GetActivityUploads(true)
              .Select(p => BuildFileUrl(context.Request, p)).ToList();
          if (requestInfo.info.Contains("EVD"))
            responseInfo.Evidencias = workHandler.GetActivityUploads(false)
              .Select(p => BuildFileUrl(context.Request, p)).ToList();
          return Results.Json(responseInfo);
        }
      }
      catch (System.Exception erro)
      {
        return Results.Text(erro.Message, statusCode: 400);
      }
    });
    app.Run();
  }
}
