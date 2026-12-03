namespace MonitoringFieldTeam.Entities;

public sealed class Resumo : EntityBase
{
  public DateOnly Referencia { get; set; }
  public String Recurso { get; set; }
  public TimeOnly LoginCalendario { get; set; }
  public TimeOnly LogoutCalendario { get; set; }
  public TimeOnly LoginHorario { get; set; }
  public TimeOnly LogoutHorario { get; set; }
  public TimeOnly LoginConsiderado { get; set; }
  public TimeOnly LogoutConsiderado { get; set; }
  public TimeOnly ChecklistTempo { get; set; }
  public TimeOnly ChecklistConsiderado { get; set; }
  public TimeOnly SaidaCanteiro { get; set; }
  public TimeOnly AtrasoStartup { get; set; }
  public TimeOnly IntervaloTempo { get; set; }
  public TimeOnly IntervaloConsiderado { get; set; }
  public TimeOnly TempoIndisponivel { get; set; }
  public TimeOnly JornadaTempo { get; set; }
  public TimeOnly JornadaConsiderado { get; set; }
  public TimeOnly TempoDeslocando { get; set; }
  public TimeOnly TempoExecutando { get; set; }
  public TimeOnly TempoRejeitando { get; set; }
  public TimeOnly FinalDeslocando { get; set; }
  public TimeOnly EstimaDeslocando { get; set; }
  public TimeOnly EstimaExecutando { get; set; }
  public TimeOnly TempoOcupacao { get; set; }
  public TimeOnly TempoOciosidade { get; set; }
  public TimeOnly TempoProdutivo { get; set; }
  public TimeOnly RoteiroAlerta { get; set; }
  public TimeOnly RoteiroParado { get; set; }
  public TimeOnly RoteiroAndando { get; set; }
  public TimeOnly RoteiroDesligado { get; set; }
  // Produto da ocupacao pela jornada
  public Double ProporcaoOcupacao { get; set; }
  // Produto do executando pela ocupacao
  public Double ProporcaoProdutivo { get; set; }
  // Produto da produtivo pelas estimativas
  public Double ProporcaoEficiencia { get; set; }
  // ocupacao * produtivo * eficiencia
  public Double ProporcaoIndice { get; set; }
}
