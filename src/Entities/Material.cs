namespace MonitoringFieldTeam.Entities;

public sealed class Material : EntityBase
{
  public Int32 ServicoId { get; set; }
  public Int32 TipoId { get; set; }
  public Int32 Lote { get; set; }
  public Int32 Serie { get; set; }
  public String Descricao { get; set; }
  public Int32 Quantidade { get; set; }
  public Int32 OrigemId { get; set; }
}

