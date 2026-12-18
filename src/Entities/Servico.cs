namespace MonitoringFieldTeam.Entities;

public sealed class Servico : EntityBase
{
  public Int32 RelatorioId { get; set; }
  public String Recurso { get; set; }
  public Int64 Nota { get; set; }
  public Int64 AtividadeId { get; set; }
  public Int32 SituacaoId { get; set; } = 0;
  public String Finalizacao { get; set; }
  public DateTime CriadoEm { get; set; } = DateTime.Now;
  public DateTime AtualizadoEm { get; set; } = DateTime.Now;
  public String? Observacao { get; set; }
}
