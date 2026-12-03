namespace MonitoringFieldTeam.Entities;

public sealed class Informacao : EntityBase
{
  public Int32 ServicoId { get; set; }
  public Int32 SituacaoId { get; set; }
  public String DanoTipo { get; set; }
  public DateTime Vencimento { get; set; }
  public String Descricao { get; set; }
  public String Observacao { get; set; }
}
