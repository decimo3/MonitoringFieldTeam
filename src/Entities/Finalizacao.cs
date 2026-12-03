namespace MonitoringFieldTeam.Entities;

public sealed class Finalizacao : EntityBase
{
  public Int32 ServicoId { get; set; }
  public String Codigo { get; set; }
  public Int32 Quantidade { get; set; } = 1;
}
