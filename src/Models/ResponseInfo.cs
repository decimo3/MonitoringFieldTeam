using MonitoringFieldTeam.Entities;
namespace MonitoringFieldTeam.Models;
/// <summary>
/// Class that hold all info get from server mode
/// </summary>
public class ResponseInfo
{
  public Informacao? Informacoes { get; set; }
  public List<Finalizacao>? Finalizacoes { get; set; }
  public List<Material>? Materiais { get; set; }
  public Ocorrencia? Ocorrencias { get; set; }
  public List<String>? Capturas { get; set; }
  public List<String>? Evidencias { get; set; }
}
