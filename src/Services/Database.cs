using Npgsql;
using MonitoringFieldTeam.Entities;
using MonitoringFieldTeam.Helpers;

namespace MonitoringFieldTeam.Service;

public sealed class Database : IDisposable
{
  private static readonly string DNS = Configuration.GetString("DATABASE");
  private readonly System.Data.IDbConnection _conn;

  public Database()
  {
    _conn = new NpgsqlConnection(DNS);
    _conn.Open();
  }

  public void Dispose()
  {
    _conn?.Dispose();
  }

  public void AddRelatorio(Relatorio relatorio)
  {
    using var cursor = _conn.CreateCommand();
    cursor.Parameters.Clear();
    cursor.CommandText = @"INSERT INTO relatorios (arquivo, piscina, referencia, recursos_qnt, servicos_qnt)
        VALUES (@arquivo, @piscina, @referencia, @recursos_qnt, @servicos_qnt)";
    cursor.Parameters.Add(new NpgsqlParameter("@arquivo", relatorio.Arquivo));
    cursor.Parameters.Add(new NpgsqlParameter("@piscina", relatorio.Piscina));
    cursor.Parameters.Add(new NpgsqlParameter("@referencia", relatorio.Referencia));
    cursor.Parameters.Add(new NpgsqlParameter("@recursos_qnt", relatorio.RecursosQnt));
    cursor.Parameters.Add(new NpgsqlParameter("@servicos_qnt", relatorio.ServicosQnt));
    cursor.ExecuteNonQuery();
  }

  public Boolean HasRelatorio(DateOnly referencia, String piscina) => GetRelatorioId(referencia, piscina) > 0;

  public Int32 GetRelatorioId(DateOnly referencia, String piscina)
  {
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"SELECT identificador FROM relatorios WHERE referencia = @referencia AND piscina = @piscina";
    cursor.Parameters.Add(new NpgsqlParameter("@referencia", referencia));
    cursor.Parameters.Add(new NpgsqlParameter("@piscina", piscina));
    var id = cursor.ExecuteScalar();
    return id is null ? 0 : Convert.ToInt32(id);
  }

  public void AddServico(Servico servico)
  {
    using var cursor = _conn.CreateCommand();
    cursor.Parameters.Clear();
    cursor.CommandText = @"INSERT INTO servicos (relatorio_id, recurso, nota, atividade, situacao_id, finalizacao, criado_em, atualizado_em, observacao)
        VALUES (@relatorio_id, @recurso, @nota, @atividade, @situacao_id, @finalizacao, @criado_em, @atualizado_em, @observacao)";
    cursor.Parameters.Add(new NpgsqlParameter("@relatorio_id", servico.RelatorioId));
    cursor.Parameters.Add(new NpgsqlParameter("@recurso", servico.Recurso));
    cursor.Parameters.Add(new NpgsqlParameter("@nota", servico.Nota));
    cursor.Parameters.Add(new NpgsqlParameter("@atividade", servico.AtividadeId));
    cursor.Parameters.Add(new NpgsqlParameter("@situacao_id", servico.SituacaoId));
    cursor.Parameters.Add(new NpgsqlParameter("@finalizacao", servico.Finalizacao));
    cursor.Parameters.Add(new NpgsqlParameter("@criado_em", servico.CriadoEm));
    cursor.Parameters.Add(new NpgsqlParameter("@atualizado_em", servico.AtualizadoEm));
    cursor.Parameters.Add(new NpgsqlParameter("@observacao", servico.Observacao ?? (object)DBNull.Value));
    cursor.ExecuteNonQuery();
  }


  public void AddServicos(List<Servico> servicos)
  {
    using var cursor = _conn.CreateCommand();
    using var transaction = _conn.BeginTransaction();
    cursor.Transaction = transaction;
    cursor.CommandText = @"INSERT INTO servicos (relatorio_id, recurso, nota, atividade, situacao_id, finalizacao, criado_em, atualizado_em, observacao)
        VALUES (@relatorio_id, @recurso, @nota, @atividade, @situacao_id, @finalizacao, @criado_em, @atualizado_em, @observacao)";
    foreach (var servico in servicos)
    {
      cursor.Parameters.Clear();
      cursor.Parameters.Add(new NpgsqlParameter("@relatorio_id", servico.RelatorioId));
      cursor.Parameters.Add(new NpgsqlParameter("@recurso", servico.Recurso));
      cursor.Parameters.Add(new NpgsqlParameter("@nota", servico.Nota));
      cursor.Parameters.Add(new NpgsqlParameter("@atividade", servico.AtividadeId));
      cursor.Parameters.Add(new NpgsqlParameter("@situacao_id", servico.SituacaoId));
      cursor.Parameters.Add(new NpgsqlParameter("@created_at", servico.CriadoEm));
      cursor.Parameters.Add(new NpgsqlParameter("@updated_at", servico.AtualizadoEm));
      cursor.Parameters.Add(new NpgsqlParameter("@observation", servico.Observacao ?? (object)DBNull.Value));
      cursor.ExecuteNonQuery();
    }
    transaction.Commit();
  }

  public List<Servico> GetServicos()
  {
    var servicos = new List<Servico>();
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"SELECT identificador, nota, atividade, situacao_id, finalizacao, criado_em, atualizado_em, observacao
        FROM servicos WHERE situacao_id <> 201";
    using var reader = cursor.ExecuteReader();
    while (reader.Read())
    {
      servicos.Add(new Servico
      {
        Identificador = reader.GetInt32(0),
        RelatorioId = reader.GetInt32(1),
        Nota = reader.GetInt64(2),
        AtividadeId = reader.GetInt64(3),
        SituacaoId = reader.GetInt32(4),
        Finalizacao = reader.GetString(5),
        CriadoEm = reader.GetDateTime(6),
        AtualizadoEm = reader.GetDateTime(7),
        Observacao = reader.IsDBNull(8) ? null : reader.GetString(8)
      });
    }
    return servicos;
  }

  public void PutServico(Servico servico)
  {
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"UPDATE servicos SET situacao_id = @situacao_id, atualizado_em = @atualizado_em, observacao = @observacao
        WHERE identificador = @identificador";
    cursor.Parameters.Clear();
    cursor.Parameters.Add(new NpgsqlParameter("@identificador", servico.Identificador));
    cursor.Parameters.Add(new NpgsqlParameter("@situacao_id", servico.SituacaoId));
    cursor.Parameters.Add(new NpgsqlParameter("@atualizado_em", servico.AtualizadoEm));
    cursor.Parameters.Add(new NpgsqlParameter("@observacao", servico.Observacao ?? (object)DBNull.Value));
    cursor.ExecuteNonQuery();
  }

  public void AddInformacao(Informacao informacao)
  {
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"INSERT INTO general (servico_id, situacao_id, dano_tipo, vencimento, descricao, observacao)
        VALUES (@servico_id, @situacao_id, @dano_tipo, @vencimento, @descricao, @observacao)";
    cursor.Parameters.Clear();
    cursor.Parameters.Add(new NpgsqlParameter("@servico_id", informacao.ServicoId));
    cursor.Parameters.Add(new NpgsqlParameter("@situacao_id", informacao.SituacaoId));
    cursor.Parameters.Add(new NpgsqlParameter("@dano_tipo", informacao.DanoTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@vencimento", informacao.Vencimento));
    cursor.Parameters.Add(new NpgsqlParameter("@descricao", informacao.Descricao));
    cursor.Parameters.Add(new NpgsqlParameter("@observacao", informacao.Observacao));
    cursor.ExecuteNonQuery();
  }

  public void AddFinalizacoes(List<Finalizacao> finalizacoes)
  {
    using var cursor = _conn.CreateCommand();
    using var transaction = _conn.BeginTransaction();
    cursor.Transaction = transaction;
    cursor.CommandText = @"INSERT INTO finaliza (servico_id, codigo, quantidade)
        VALUES (@servico_id, @codigo, @quantidade)";
    foreach (var finalizacao in finalizacoes)
    {
      cursor.Parameters.Clear();
      cursor.Parameters.Add(new NpgsqlParameter("@servico_id", finalizacao.ServicoId));
      cursor.Parameters.Add(new NpgsqlParameter("@codigo", finalizacao.Codigo));
      cursor.Parameters.Add(new NpgsqlParameter("@quantidade", finalizacao.Quantidade));
      cursor.ExecuteNonQuery();
    }
    transaction.Commit();
  }

  public void AddMateriais(List<Material> materiais)
  {
    using var cursor = _conn.CreateCommand();
    using var transaction = _conn.BeginTransaction();
    cursor.Transaction = transaction;
    cursor.CommandText = @"INSERT INTO material (servico_id, tipo_id, lote, serie, descricao, quantidade, origem_id)
      VALUES (@servico_id, @tipo_id, @lote, @serie, @descricao, @quantidade, @origem_id)";
    foreach (var material in materiais)
    {
      cursor.Parameters.Clear();
      cursor.Parameters.Add(new NpgsqlParameter("@servico_id", material.ServicoId));
      cursor.Parameters.Add(new NpgsqlParameter("@tipo_id", material.TipoId));
      cursor.Parameters.Add(new NpgsqlParameter("@lote", material.Lote));
      cursor.Parameters.Add(new NpgsqlParameter("@serie", material.Serie));
      cursor.Parameters.Add(new NpgsqlParameter("@descricao", material.Descricao));
      cursor.Parameters.Add(new NpgsqlParameter("@quantidade", material.Quantidade));
      cursor.Parameters.Add(new NpgsqlParameter("@origem_id", material.OrigemId));
      cursor.ExecuteNonQuery();
    }
    transaction.Commit();
  }

  public void Addocorrencia(Ocorrencia ocorrencia)
  {
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"INSERT INTO ocorrencias (
      servico_id, caixatipo, caixamodelo, numerotoi, nometitular, documentotipo, documentonum, residenciaclasse,
      motivoinspecao, instalacaosuspensa, instalacaonormalizada, consumidoracompanhou, clienteautorizoulevantamento,
      clientesolicitoupericia, clientequalassinou, clienterecusouassinar, clienterecusoureceber, fisicoentreguetoi,
      quantidadeevidencias, existenciaevidencias, descricaoirregularidade,
      grupotarifarico, ligacaotipo, quantidadeelementos, fornecimentotipo, tensaotipo, tensaonivel, ramaltipo, sistemaencapsulado,
      medidortipo, medidornumero, medidormarca, medidorano, medidorpatrimonio, medidortensao, medidoranominal, medidoramaximo,
      medidorconstante, medidorlocalizacao, medidorobservacao,
      declarantenomecompleto, declarantegrauafiinidade, declarantedocumento, declarantetempoocupacao, declarantetempounidade,
      declarantetipoocupacao, declaranteqntresidentes, declaranteemail, declarantecelular,
      selagemtampos, selagembornes, selagemparafuso, selagemtrava, selagemtampa, selagembase, selagemgeral
    ) VALUES (
      @servico_id, @caixatipo, @caixamodelo, @numerotoi, @nometitular, @documentotipo, @documentonum, @residenciaclasse,
      @motivoinspecao, @instalacaosuspensa, @instalacaonormalizada, @consumidoracompanhou, @clienteautorizoulevantamento,
      @clientesolicitoupericia, @clientequalassinou, @clienterecusouassinar, @clienterecusoureceber, @fisicoentreguetoi,
      @quantidadeevidencias, @existenciaevidencias, @descricaoirregularidade,
      @grupotarifarico, @ligacaotipo, @quantidadeelementos, @fornecimentotipo, @tensaotipo, @tensaonivel, @ramaltipo, @sistemaencapsulado,
      @medidortipo, @medidornumero, @medidormarca, @medidorano, @medidorpatrimonio, @medidortensao, @medidoranominal, @medidoramaximo,
      @medidorconstante, @medidorlocalizacao, @medidorobservacao,
      @declarantenomecompleto, @declarantegrauafiinidade, @declarantedocumento, @declarantetempoocupacao, @declarantetempounidade,
      @declarantetipoocupacao, @declaranteqntresidentes, @declaranteemail, @declarantecelular,
      @selagemtampos, @selagembornes, @selagemparafuso, @selagemtrava, @selagemtampa, @selagembase, @selagemgeral
    )";
    cursor.Parameters.Clear();
    cursor.Parameters.Add(new NpgsqlParameter("@servico_id", ocorrencia.ServicoId));
    cursor.Parameters.Add(new NpgsqlParameter("@caixatipo", ocorrencia.CaixaTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@caixamodelo", ocorrencia.CaixaModelo));
    cursor.Parameters.Add(new NpgsqlParameter("@numerotoi", ocorrencia.NumeroToi));
    cursor.Parameters.Add(new NpgsqlParameter("@nometitular", ocorrencia.NomeTitular));
    cursor.Parameters.Add(new NpgsqlParameter("@documentotipo", ocorrencia.DocumentoTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@documentonum", ocorrencia.DocumentoNum));
    cursor.Parameters.Add(new NpgsqlParameter("@residenciaclasse", ocorrencia.ResidenciaClasse));

    cursor.Parameters.Add(new NpgsqlParameter("@motivoinspecao", ocorrencia.MotivoInspecao));
    cursor.Parameters.Add(new NpgsqlParameter("@instalacaosuspensa", ocorrencia.InstalacaoSuspensa));
    cursor.Parameters.Add(new NpgsqlParameter("@instalacaonormalizada", ocorrencia.InstalacaoNormalizada));
    cursor.Parameters.Add(new NpgsqlParameter("@consumidoracompanhou", ocorrencia.ConsumidorAcompanhou));
    cursor.Parameters.Add(new NpgsqlParameter("@clienteautorizoulevantamento", ocorrencia.ClienteAutorizouLevantamento));
    cursor.Parameters.Add(new NpgsqlParameter("@clientesolicitoupericia", ocorrencia.ClienteSolicitouPericia));
    cursor.Parameters.Add(new NpgsqlParameter("@clientequalassinou", ocorrencia.ClienteQualAssinou));
    cursor.Parameters.Add(new NpgsqlParameter("@clienterecusouassinar", ocorrencia.ClienteRecusouAssinar));
    cursor.Parameters.Add(new NpgsqlParameter("@clienterecusoureceber", ocorrencia.ClienteRecusouReceber));
    cursor.Parameters.Add(new NpgsqlParameter("@fisicoentreguetoi", ocorrencia.FisicoEntregueTOI));
    cursor.Parameters.Add(new NpgsqlParameter("@quantidadeevidencias", ocorrencia.QuantidadeEvidencias));
    cursor.Parameters.Add(new NpgsqlParameter("@existenciaevidencias", ocorrencia.ExistenciaEvidencias));
    cursor.Parameters.Add(new NpgsqlParameter("@descricaoirregularidade", ocorrencia.DescricaoIrregularidade));

    cursor.Parameters.Add(new NpgsqlParameter("@grupotarifarico", ocorrencia.GrupoTarifarico));
    cursor.Parameters.Add(new NpgsqlParameter("@ligacaotipo", ocorrencia.LigacaoTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@quantidadeelementos", ocorrencia.QuantidadeElementos));
    cursor.Parameters.Add(new NpgsqlParameter("@fornecimentotipo", ocorrencia.FornecimentoTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@tensaotipo", ocorrencia.TensaoTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@tensaonivel", ocorrencia.TensaoNivel));
    cursor.Parameters.Add(new NpgsqlParameter("@ramaltipo", ocorrencia.RamalTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@sistemaencapsulado", ocorrencia.SistemaEncapsulado));

    cursor.Parameters.Add(new NpgsqlParameter("@medidortipo", ocorrencia.MedidorTipo));
    cursor.Parameters.Add(new NpgsqlParameter("@medidornumero", ocorrencia.MedidorNumero));
    cursor.Parameters.Add(new NpgsqlParameter("@medidormarca", ocorrencia.MedidorMarca));
    cursor.Parameters.Add(new NpgsqlParameter("@medidorano", ocorrencia.MedidorAno));
    cursor.Parameters.Add(new NpgsqlParameter("@medidorpatrimonio", ocorrencia.MedidorPatrimonio));
    cursor.Parameters.Add(new NpgsqlParameter("@medidortensao", ocorrencia.MedidorTensao));
    cursor.Parameters.Add(new NpgsqlParameter("@medidoranominal", ocorrencia.MedidorANominal));
    cursor.Parameters.Add(new NpgsqlParameter("@medidoramaximo", ocorrencia.MedidorAMaximo));
    cursor.Parameters.Add(new NpgsqlParameter("@medidorconstante", ocorrencia.MedidorConstante));
    cursor.Parameters.Add(new NpgsqlParameter("@medidorlocalizacao", ocorrencia.MedidorLocalizacao));
    cursor.Parameters.Add(new NpgsqlParameter("@medidorobservacao", ocorrencia.MedidorObservacao));

    cursor.Parameters.Add(new NpgsqlParameter("@declarantenomecompleto", ocorrencia.DeclaranteNomeCompleto));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantegrauafiinidade", ocorrencia.DeclaranteGrauAfiinidade));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantedocumento", ocorrencia.DeclaranteDocumento));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantetempoocupacao", ocorrencia.DeclaranteTempoOcupacao));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantetempounidade", ocorrencia.DeclaranteTempoUnidade));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantetipoocupacao", ocorrencia.DeclaranteTipoOcupacao));
    cursor.Parameters.Add(new NpgsqlParameter("@declaranteqntresidentes", ocorrencia.DeclaranteQntResidentes));
    cursor.Parameters.Add(new NpgsqlParameter("@declaranteemail", ocorrencia.DeclaranteEmail));
    cursor.Parameters.Add(new NpgsqlParameter("@declarantecelular", ocorrencia.DeclaranteCelular));

    cursor.Parameters.Add(new NpgsqlParameter("@selagemtampos", ocorrencia.SelagemTampos));
    cursor.Parameters.Add(new NpgsqlParameter("@selagembornes", ocorrencia.SelagemBornes));
    cursor.Parameters.Add(new NpgsqlParameter("@selagemparafuso", ocorrencia.SelagemParafuso));
    cursor.Parameters.Add(new NpgsqlParameter("@selagemtrava", ocorrencia.SelagemTrava));
    cursor.Parameters.Add(new NpgsqlParameter("@selagemtampa", ocorrencia.SelagemTampa));
    cursor.Parameters.Add(new NpgsqlParameter("@selagembase", ocorrencia.SelagemBase));
    cursor.Parameters.Add(new NpgsqlParameter("@selagemgeral", ocorrencia.SelagemGeral));

    cursor.ExecuteNonQuery();
  }

  public void AddResumo(Resumo resumo)
  {
    using var cursor = _conn.CreateCommand();
    cursor.Parameters.Clear();
    cursor.CommandText = @"INSERT INTO resumos (relatorio_id, recurso, login_calendario, logout_calendario, login_horario, logout_horario,
        login_considerado, logout_considerado, checklist_tempo, checklist_considerado, saida_canteiro, atraso_startup, intervalo_tempo,
        intervalo_considerado, tempo_indisponivel, jornada_tempo, jornada_considerado, tempo_deslocando, tempo_executando, tempo_rejeitando,
        final_deslocando, estima_deslocando, estima_executando, tempo_ocupacao, tempo_ociosidade, tempo_produtivo, roteiro_alerta, roteiro_parado,
        roteiro_andando, roteiro_desligado, proporcao_ocupacao, proporcao_produtivo, proporcao_eficiencia, proporcao_indice) VALUES (@relatorio_id,
        @recurso, @login_calendario, @logout_calendario, @login_horario, @logout_horario, @login_considerado, @logout_considerado, @checklist_tempo,
        @checklist_considerado, @saida_canteiro, @atraso_startup, @intervalo_tempo, @intervalo_considerado, @tempo_indisponivel, @jornada_tempo,
        @jornada_considerado, @tempo_deslocando, @tempo_executando, @tempo_rejeitando, @final_deslocando, @estima_deslocando, @estima_executando,
        @tempo_ocupacao, @tempo_ociosidade, @tempo_produtivo, @roteiro_alerta, @roteiro_parado, @roteiro_andando, @roteiro_desligado,
        @proporcao_ocupacao, @proporcao_produtivo, @proporcao_eficiencia, @proporcao_indice)";

    cursor.Parameters.Add(new NpgsqlParameter("@relatorio_id", resumo.RelatorioId));
    cursor.Parameters.Add(new NpgsqlParameter("@recurso", resumo.Recurso));
    cursor.Parameters.Add(new NpgsqlParameter("@login_calendario", resumo.LoginCalendario));
    cursor.Parameters.Add(new NpgsqlParameter("@logout_calendario", resumo.LogoutCalendario));
    cursor.Parameters.Add(new NpgsqlParameter("@login_horario", resumo.LoginHorario));
    cursor.Parameters.Add(new NpgsqlParameter("@logout_horario", resumo.LogoutHorario));
    cursor.Parameters.Add(new NpgsqlParameter("@login_considerado", resumo.LoginConsiderado));
    cursor.Parameters.Add(new NpgsqlParameter("@logout_considerado", resumo.LogoutConsiderado));
    cursor.Parameters.Add(new NpgsqlParameter("@checklist_tempo", resumo.ChecklistTempo));
    cursor.Parameters.Add(new NpgsqlParameter("@checklist_considerado", resumo.ChecklistConsiderado));
    cursor.Parameters.Add(new NpgsqlParameter("@saida_canteiro", resumo.SaidaCanteiro));
    cursor.Parameters.Add(new NpgsqlParameter("@atraso_startup", resumo.AtrasoStartup));
    cursor.Parameters.Add(new NpgsqlParameter("@intervalo_tempo", resumo.IntervaloTempo));
    cursor.Parameters.Add(new NpgsqlParameter("@intervalo_considerado", resumo.IntervaloConsiderado));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_indisponivel", resumo.TempoIndisponivel));
    cursor.Parameters.Add(new NpgsqlParameter("@jornada_tempo", resumo.JornadaTempo));
    cursor.Parameters.Add(new NpgsqlParameter("@jornada_considerado", resumo.JornadaConsiderado));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_deslocando", resumo.TempoDeslocando));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_executando", resumo.TempoExecutando));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_rejeitando", resumo.TempoRejeitando));
    cursor.Parameters.Add(new NpgsqlParameter("@final_deslocando", resumo.FinalDeslocando));
    cursor.Parameters.Add(new NpgsqlParameter("@estima_deslocando", resumo.EstimaDeslocando));
    cursor.Parameters.Add(new NpgsqlParameter("@estima_executando", resumo.EstimaExecutando));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_ocupacao", resumo.TempoOcupacao));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_ociosidade", resumo.TempoOciosidade));
    cursor.Parameters.Add(new NpgsqlParameter("@tempo_produtivo", resumo.TempoProdutivo));
    cursor.Parameters.Add(new NpgsqlParameter("@roteiro_alerta", resumo.RoteiroAlerta));
    cursor.Parameters.Add(new NpgsqlParameter("@roteiro_parado", resumo.RoteiroParado));
    cursor.Parameters.Add(new NpgsqlParameter("@roteiro_andando", resumo.RoteiroAndando));
    cursor.Parameters.Add(new NpgsqlParameter("@roteiro_desligado", resumo.RoteiroDesligado));
    cursor.Parameters.Add(new NpgsqlParameter("@proporcao_ocupacao", resumo.ProporcaoOcupacao));
    cursor.Parameters.Add(new NpgsqlParameter("@proporcao_produtivo", resumo.ProporcaoProdutivo));
    cursor.Parameters.Add(new NpgsqlParameter("@proporcao_eficiencia", resumo.ProporcaoEficiencia));
    cursor.Parameters.Add(new NpgsqlParameter("@proporcao_indice", resumo.ProporcaoIndice));
  }

  public void AddResumos(List<Resumo> resumos)
  {
    using var cursor = _conn.CreateCommand();
    using var transaction = _conn.BeginTransaction();
    cursor.Transaction = transaction;
    cursor.CommandText = @"INSERT INTO resumos (relatorio_id, recurso, login_calendario, logout_calendario, login_horario, logout_horario,
        login_considerado, logout_considerado, checklist_tempo, checklist_considerado, saida_canteiro, atraso_startup, intervalo_tempo,
        intervalo_considerado, tempo_indisponivel, jornada_tempo, jornada_considerado, tempo_deslocando, tempo_executando, tempo_rejeitando,
        final_deslocando, estima_deslocando, estima_executando, tempo_ocupacao, tempo_ociosidade, tempo_produtivo, roteiro_alerta, roteiro_parado,
        roteiro_andando, roteiro_desligado, proporcao_ocupacao, proporcao_produtivo, proporcao_eficiencia, proporcao_indice) VALUES (@relatorio_id,
        @recurso, @login_calendario, @logout_calendario, @login_horario, @logout_horario, @login_considerado, @logout_considerado, @checklist_tempo,
        @checklist_considerado, @saida_canteiro, @atraso_startup, @intervalo_tempo, @intervalo_considerado, @tempo_indisponivel, @jornada_tempo,
        @jornada_considerado, @tempo_deslocando, @tempo_executando, @tempo_rejeitando, @final_deslocando, @estima_deslocando, @estima_executando,
        @tempo_ocupacao, @tempo_ociosidade, @tempo_produtivo, @roteiro_alerta, @roteiro_parado, @roteiro_andando, @roteiro_desligado,
        @proporcao_ocupacao, @proporcao_produtivo, @proporcao_eficiencia, @proporcao_indice)";
    foreach (var resumo in resumos)
    {
      cursor.Parameters.Clear();
      cursor.Parameters.Add(new NpgsqlParameter("@relatorio_id", resumo.RelatorioId));
      cursor.Parameters.Add(new NpgsqlParameter("@recurso", resumo.Recurso));
      cursor.Parameters.Add(new NpgsqlParameter("@login_calendario", resumo.LoginCalendario));
      cursor.Parameters.Add(new NpgsqlParameter("@logout_calendario", resumo.LogoutCalendario));
      cursor.Parameters.Add(new NpgsqlParameter("@login_horario", resumo.LoginHorario));
      cursor.Parameters.Add(new NpgsqlParameter("@logout_horario", resumo.LogoutHorario));
      cursor.Parameters.Add(new NpgsqlParameter("@login_considerado", resumo.LoginConsiderado));
      cursor.Parameters.Add(new NpgsqlParameter("@logout_considerado", resumo.LogoutConsiderado));
      cursor.Parameters.Add(new NpgsqlParameter("@checklist_tempo", resumo.ChecklistTempo));
      cursor.Parameters.Add(new NpgsqlParameter("@checklist_considerado", resumo.ChecklistConsiderado));
      cursor.Parameters.Add(new NpgsqlParameter("@saida_canteiro", resumo.SaidaCanteiro));
      cursor.Parameters.Add(new NpgsqlParameter("@atraso_startup", resumo.AtrasoStartup));
      cursor.Parameters.Add(new NpgsqlParameter("@intervalo_tempo", resumo.IntervaloTempo));
      cursor.Parameters.Add(new NpgsqlParameter("@intervalo_considerado", resumo.IntervaloConsiderado));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_indisponivel", resumo.TempoIndisponivel));
      cursor.Parameters.Add(new NpgsqlParameter("@jornada_tempo", resumo.JornadaTempo));
      cursor.Parameters.Add(new NpgsqlParameter("@jornada_considerado", resumo.JornadaConsiderado));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_deslocando", resumo.TempoDeslocando));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_executando", resumo.TempoExecutando));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_rejeitando", resumo.TempoRejeitando));
      cursor.Parameters.Add(new NpgsqlParameter("@final_deslocando", resumo.FinalDeslocando));
      cursor.Parameters.Add(new NpgsqlParameter("@estima_deslocando", resumo.EstimaDeslocando));
      cursor.Parameters.Add(new NpgsqlParameter("@estima_executando", resumo.EstimaExecutando));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_ocupacao", resumo.TempoOcupacao));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_ociosidade", resumo.TempoOciosidade));
      cursor.Parameters.Add(new NpgsqlParameter("@tempo_produtivo", resumo.TempoProdutivo));
      cursor.Parameters.Add(new NpgsqlParameter("@roteiro_alerta", resumo.RoteiroAlerta));
      cursor.Parameters.Add(new NpgsqlParameter("@roteiro_parado", resumo.RoteiroParado));
      cursor.Parameters.Add(new NpgsqlParameter("@roteiro_andando", resumo.RoteiroAndando));
      cursor.Parameters.Add(new NpgsqlParameter("@roteiro_desligado", resumo.RoteiroDesligado));
      cursor.Parameters.Add(new NpgsqlParameter("@proporcao_ocupacao", resumo.ProporcaoOcupacao));
      cursor.Parameters.Add(new NpgsqlParameter("@proporcao_produtivo", resumo.ProporcaoProdutivo));
      cursor.Parameters.Add(new NpgsqlParameter("@proporcao_eficiencia", resumo.ProporcaoEficiencia));
      cursor.Parameters.Add(new NpgsqlParameter("@proporcao_indice", resumo.ProporcaoIndice));
      cursor.ExecuteNonQuery();
    }
    transaction.Commit();
  }

  public Boolean HasResumos(DateOnly referencia, String piscina)
  {
    using var cursor = _conn.CreateCommand();
    cursor.CommandText = @"SELECT EXISTS (
        SELECT 1
        FROM resumos AS r
        INNER JOIN relatorios AS l
        ON l.identificador = r.relatorio_id
        WHERE l.referencia = @referencia
          AND l.piscina = @piscina
        )";
    cursor.Parameters.Add(new NpgsqlParameter("@referencia", referencia));
    cursor.Parameters.Add(new NpgsqlParameter("@piscina", piscina));
    var total = cursor.ExecuteScalar();
    return total != null && Convert.ToInt64(total) > 0;
  }
}
