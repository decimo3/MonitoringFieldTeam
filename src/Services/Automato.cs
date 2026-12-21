using Serilog;
using MonitoringFieldTeam.WebScraper;
using MonitoringFieldTeam.Helpers;
namespace MonitoringFieldTeam.Service;

public static class Automato
{
  public const int MAX_SERVER_CONNECT_RETRY = 3;
  public static void Run(WebHandler.WebHandler handler)
  {
    try
    {
      Log.Information("Realizando o download dos relatórios retroativos...");
      Retroativo.Run(handler);

      Log.Information("Iniciando o servidor de coleta de informações...");
      var task = Task.Run(() => WebServer.Run(handler));
      var fails = 0;
      Log.Information("Verificando se os servidores estão online...");
      while (fails <= MAX_SERVER_CONNECT_RETRY)
      {
        try { Delegator.GetOnlineWorkers(); break; }
        catch (Exception ex)
        {
          fails++;
          Log.Error("ERROR {count}: {error}. ", fails, ex.Message);
        }
      }
      Delegator.Run();
    }
    catch (Exception ex)
    {
      Log.Error("Ocorreu um erro durante a coleta: {errorMessage}", ex.Message);
      throw;
    }
  }
}
