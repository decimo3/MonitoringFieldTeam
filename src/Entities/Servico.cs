namespace MonitoringFieldTeam.Entities;

public sealed class Servico : EntityBase
{
  public Int32 RelatorioId { get; set; }
  public String Recurso { get; set; }
  public Int64 Nota { get; set; }
  public Int64 AtividadeId { get; set; }
  public Int32 SituacaoId { get; set; }
  public String Finalizacao { get; set; }
  public DateTime CriadoEm { get; set; }
  public DateTime AtualizadoEm { get; set; }
  public String? Observacao { get; set; }
}
