using System.Net.Http.Json;
using System.Text.Json;
using CsvHelper;
using MonitoringFieldTeam.Models;
using Serilog;
using MonitoringFieldTeam.Helpers;
namespace MonitoringFieldTeam.Service;

public static class Delegator
{
  private static readonly int ESTIMATED_TIME_PER_ORDER = 30;
  private static readonly String[] EXCEPTION_CODES = Configuration.GetArray("EXCEPTIONS");

  private static List<Entities.Servico> GetOrdersFromFile(string filepath)
  {
      using var reader = new StreamReader(filepath);
      using var csv = new CsvReader(reader,
        System.Globalization.CultureInfo.InvariantCulture);
      var records = csv.GetRecords<dynamic>();
      return records
        .Select(r =>
        {
          var dict = (IDictionary<string, object>)r;
          return dict.ToDictionary(
              kv => kv.Key,
              kv => kv.Value?.ToString()
          );
        })
        .Where(r =>
          (r["Status da Atividade"] == "concluído") &&
          !string.IsNullOrWhiteSpace(r["Ordem de Serviço"]) &&
          long.TryParse(r["Ordem de Serviço"], out _) &&
          !EXCEPTION_CODES.Any(c => r["Códs. de Fechamento"]?.Contains(c) ?? false) &&
          !EXCEPTION_CODES.Any(c => r["Motivo de Rejeição"]?.Contains(c) ?? false)
        )
        .Select(r => new Entities.Servico
        {
          Recurso = r["Recurso"]!,
          Nota = long.Parse(r["Ordem de Serviço"]!),
          AtividadeId = long.Parse(r["ID da Atividade"]!),
          Finalizacao = string.Concat(r["Códs. de Fechamento"], r["Motivo de Rejeição"])
        })
        .ToList();
  }

  private static void AddOrdersFromFile()
  {
    using var database = new Database();
    Log.Information("Procurando arquivos de notas...");
    var files = System.IO.Directory.GetFiles(Configuration.GetString("DATAPATH"));
    if (files.Length == 0)
    {
      Log.Error("Não foram encontrados arquivos na pasta designada!");
      return;
    }
    foreach (var filepath in files)
    {
      if (System.IO.Path.GetExtension(filepath) != ".csv" ||
        !System.IO.Path.GetFileName(filepath).StartsWith("Atividades"))
          continue;
      Log.Information("Verificando o relatório {rel}...", filepath);

      var filename = System.IO.Path.GetFileName(filepath);
      var clearname = filename
          .Replace("Atividades-", "")
          .Replace(".csv", "")
          .Split('_', 2);
      var poolname = clearname.First();
      var referencia = DateOnly.ParseExact(clearname.Last(), "dd_MM_yy");

      if(database.HasRelatorio(referencia, poolname))
      {
        Log.Information("O relatório {rel} já foi importado!, Pulando...", filename);
        continue;
      }

      var orders = GetOrdersFromFile(filepath);
      if (orders.Count == 0)
      {
        Log.Error("Não foram encontradas notas para extração no arquivo {file}!", filepath);
        continue;
      }

      database.AddRelatorio(new Entities.Relatorio
      {
        Arquivo = filename,
        Piscina = poolname,
        Referencia = referencia,
        RecursosQnt = orders.DistinctBy(o => o.Recurso).Count(),
        ServicosQnt = orders.Count,
      });
      var relatorio_id = database.GetRelatorioId(referencia, poolname);
      orders.ForEach(o => o.RelatorioId = relatorio_id);
      database.AddServicos(orders);
    }
  }

  public static List<Entities.Servico> GetOrdersFromBase()
  {
    using var database = new Database();
    var orders = database.GetServicos()
      .Where(x => x.SituacaoId != 200).ToList();
    Log.Information("{qtd} ordens de serviço para extração.", orders.Count);
    return orders;
  }

  public static string[] GetOnlineWorkers()
  {
    Log.Information("Obtendo as lista de servidores...");
    var workers = Configuration.GetArray("WORKERS");
    // DONE - Check witch workers are on
    using var client = new HttpClient();
    client.Timeout = new TimeSpan(0, 0, 30);
    var online_workers = Array.Empty<string>();
    foreach (var worker in workers)
    {
      try
      {
        if (string.IsNullOrEmpty(worker)) continue;
        var request = new HttpRequestMessage();
        request.Method = HttpMethod.Get;
        request.RequestUri = new System.Uri(worker);
        var response = client.Send(request);
        response.EnsureSuccessStatusCode();
        online_workers = online_workers.Append(worker).ToArray();
      }
      catch (HttpRequestException)
      {
        Log.Error("O worker {worker} está offline!", worker);
      }
    }
    if (online_workers.Length == 0)
    {
      throw new InvalidOperationException(
        "Não foram encontrado workers online!");
    }
    Log.Information("{qtd} workers online!", online_workers.Length);
    return online_workers;
  }

  public static void Run()
  {
    AddOrdersFromFile();
    // DONE - Get the list of orders
    var orders = GetOrdersFromBase();
    if (orders.Count == 0)
    {
      Log.Error("Não foram encontradas notas para extração na base de dados!");
      return;
    }
    // DONE - Get the list of workers
    var online_workers = GetOnlineWorkers();
    var estimate_time = TimeSpan.FromSeconds(orders.Count * ESTIMATED_TIME_PER_ORDER / online_workers.Length);
    Log.Information("Tempo estimado para processamento: {estimate_time}.", estimate_time);
    // DONE - Send orders to online workers
    var tasks = new List<Task>();
    var semaphore = new SemaphoreSlim(online_workers.Length);
    var extracao = Configuration.GetArray("EXTRACAO");
    using var database = new Database();
    using var client = new HttpClient();
    var failCount = 0;
    for (var i = 0; i < orders.Count; i++)
    {
      if (failCount > 3) throw new Exception("O servidor falhou repetidas vezes!");
      semaphore.Wait();
      var order = orders[i];
      int instanceNumber = i % online_workers.Length;
      var worker = online_workers[instanceNumber];
      tasks.Add(
        Task.Run(
          async () =>
          {
            var response = new HttpResponseMessage();
            try
            {
              Log.Information("Nota: {nota}, Worker: {worker}", order.OrderNumber, worker);
              var requestInfo = new RequestInfo(extracao, order.OrderNumber, order.ActivityId);
              var request = new HttpRequestMessage()
              {
                Method = HttpMethod.Get,
                RequestUri = new System.Uri(worker),
                Content = new StringContent(
                  JsonSerializer.Serialize(requestInfo))
              };
              response = await client.SendAsync(request);
              var responseText = await response.Content.ReadAsStringAsync();
              Log.Information("Nota {nota} respondida pelo worker {worker}", order.OrderNumber, worker);
              if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(responseText);
              var responseInfo = await response.Content.ReadFromJsonAsync<ResponseInfo>() ??
                throw new InvalidOperationException("Houve um erro no formato da resposta!");
              // DONE - Store successful response on DB
              if (responseInfo.GeneralInfo is not null)
                database.AddGeneralInfo(responseInfo.GeneralInfo);
              if (responseInfo.FinalizaInfo is not null)
                database.AddFinalizaInfo(responseInfo.FinalizaInfo);
              if (responseInfo.MaterialInfo is not null)
                database.AddMaterialInfo(responseInfo.MaterialInfo);
              if (responseInfo.OcorrenciaInfo is not null)
                database.AddOcorrenciaInfo(responseInfo.OcorrenciaInfo);
              order.Observation = $"Processada informações {string.Join(", ", extracao)} com sucesso!";
              failCount = 0; // reset fail count after a sucess!
            }
            catch (TaskCanceledException erro)
            {
              response.StatusCode = System.Net.HttpStatusCode.RequestTimeout;
              order.Observation = erro.Message;
              Log.Error("O worker {worker} ficou offline durante a requisição da nota {nota}!",
                worker, order.OrderNumber);
              failCount++; // increase fail count after a exception!
            }
            catch (Exception erro)
            {
              response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
              order.Observation = erro.Message;
              Log.Error("Aconteceu um erro na nota {nota} no worker {worker}!\nERRO: {erro}.",
                order.OrderNumber, worker, erro.Message);
              failCount++; // increase fail count after a exception!
            }
            finally
            {
              order.StatusCode = (int)response.StatusCode;
              order.UpdatedAt = DateTime.Now;
              database.PutOrderInfo(order);
              semaphore.Release();
            }
          }
        )
      );
    }
    Task.WhenAll(tasks).GetAwaiter().GetResult();
    // Try to get pendents orders, if not raise exception there is something wrong!
    try { orders = GetOrdersFromBase(); } catch { }
    if (orders.Any())
        throw new Exception(
            $"Ainda há {orders.Count} ordens de serviço pendentes!");
  }
}
