namespace MonitoringFieldTeam.Helpers;

public static class Converter
{
  private static TimeOnly Double2TimeOnly(Double tempo)
  {
    if(tempo < 0) return new TimeOnly();
    var tempo_em_minutos = tempo * 24 * 60;
    var dias_de_diferenca = (int)Math.Floor(tempo_em_minutos / 1440);
    if(dias_de_diferenca > 0) tempo_em_minutos = tempo_em_minutos - (dias_de_diferenca * 1440);
    return TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(tempo_em_minutos));
  }

  public static Entities.Resumo RelatorioToResumo(Models.Relatorio relatorio)
  {
    return new Entities.Resumo()
    {
      Referencia = relatorio.data_referencia,
      Recurso = relatorio.recurso,
      LoginCalendario = Double2TimeOnly(relatorio.login_calendario),
      LogoutCalendario = Double2TimeOnly(relatorio.logout_calendario),
      LoginHorario = Double2TimeOnly(relatorio.login_horario),
      LogoutHorario = Double2TimeOnly(relatorio.logout_horario),
      LoginConsiderado = Double2TimeOnly(relatorio.login_considerado),
      LogoutConsiderado = Double2TimeOnly(relatorio.logout_considerado),
      ChecklistTempo = Double2TimeOnly(relatorio.checklist_tempo),
      ChecklistConsiderado = Double2TimeOnly(relatorio.checklist_considerado),
      SaidaCanteiro = Double2TimeOnly(relatorio.saida_canteiro),
      AtrasoStartup = Double2TimeOnly(relatorio.atraso_startup),
      IntervaloTempo = Double2TimeOnly(relatorio.intervalo_tempo),
      IntervaloConsiderado = Double2TimeOnly(relatorio.intervalo_considerado),
      TempoIndisponivel = Double2TimeOnly(relatorio.tempo_indisponivel),
      JornadaTempo = Double2TimeOnly(relatorio.jornada_tempo),
      JornadaConsiderado = Double2TimeOnly(relatorio.jornada_considerado),
      TempoDeslocando = Double2TimeOnly(relatorio.tempo_deslocando),
      TempoExecutando = Double2TimeOnly(relatorio.tempo_executando),
      TempoRejeitando = Double2TimeOnly(relatorio.tempo_rejeitando),
      FinalDeslocando = Double2TimeOnly(relatorio.final_deslocando),
      EstimaDeslocando = Double2TimeOnly(relatorio.estima_deslocando),
      EstimaExecutando = Double2TimeOnly(relatorio.estima_executando),
      TempoOcupacao = Double2TimeOnly(relatorio.tempo_ocupacao),
      TempoOciosidade = Double2TimeOnly(relatorio.tempo_ociosidade),
      TempoProdutivo = Double2TimeOnly(relatorio.tempo_produtivo),
      RoteiroAlerta = Double2TimeOnly(relatorio.roteiro_alerta),
      RoteiroParado = Double2TimeOnly(relatorio.roteiro_parado),
      RoteiroAndando = Double2TimeOnly(relatorio.roteiro_andando),
      RoteiroDesligado = Double2TimeOnly(relatorio.roteiro_desligado),
      ProporcaoOcupacao = relatorio.proporcao_ocupacao,
      ProporcaoProdutivo = relatorio.proporcao_produtivo,
      ProporcaoEficiencia = relatorio.proporcao_eficiencia,
      ProporcaoIndice = relatorio.proporcao_indice
    };
  }

  public static List<Entities.Resumo> RelatoriosToResumos(List<Models.Relatorio> relatorios)
  {
    return new List<Entities.Resumo>(relatorios.Select((r) => RelatorioToResumo(r)));
  }
}
