CREATE DATABASE monitoring2;

-- Reports information
CREATE TABLE IF NOT EXISTS relatorios (
    identificador SERIAL PRIMARY KEY,
    arquivo VARCHAR(50) UNIQUE NOT NULL,
    piscina VARCHAR(30) NOT NULL,
    referencia DATE NOT NULL,
    recursos_qnt INTEGER NOT NULL,
    servicos_qnt INTEGER NOT NULL
);

-- Queque information
CREATE TABLE IF NOT EXISTS servicos (
    identificador SERIAL PRIMARY KEY,
    relatorio_id INTEGER NOT NULL,
    recurso VARCHAR(30) NOT NULL,
    servico BIGINT NOT NULL,
    atividade BIGINT UNIQUE NOT NULL,
    situacao_id INTEGER NOT NULL,
    finalizacao VARCHAR(120) NOT NULL,
    criado_em TIMESTAMP NOT NULL,
    atualizado_em TIMESTAMP NOT NULL,
    observacao VARCHAR(500) DEFAULT NULL,
    FOREIGN KEY (situacao_id) REFERENCES situacoes (identificador)
    FOREIGN KEY (relatorio_id) REFERENCES relatorios (identificador)
);

-- General information about activities
CREATE TABLE IF NOT EXISTS informacoes (
    identificador SERIAL PRIMARY KEY,
    servicos_id INTEGER NOT NULL,
    referencia DATE NOT NULL,
    recurso VARCHAR(30) NOT NULL,
    servico BIGINT NOT NULL,
    atividade VARCHAR(30) DEFAULT NULL,
    situacao VARCHAR(30) DEFAULT NULL,
    dano_tipo VARCHAR(30) DEFAULT NULL,
    vencimento DATE DEFAULT NULL,
    descricao VARCHAR(50) DEFAULT NULL,
    observacao VARCHAR(500) DEFAULT NULL,
    FOREIGN KEY (servicos_id) REFERENCES servicos (identificador)
);

-- Finalization / parts used in a service
CREATE TABLE IF NOT EXISTS finalizacoes (
    identificador SERIAL PRIMARY KEY,
    servicos_id INTEGER NOT NULL,
    codigo VARCHAR(50) NOT NULL,
    quantidade INTEGER NOT NULL,
    FOREIGN KEY (servicos_id) REFERENCES servicos (identificador)
);

-- Materials used / delivered
CREATE TABLE IF NOT EXISTS materiais (
    identificador SERIAL PRIMARY KEY,
    servicos_id INTEGER NOT NULL,
    tipo VARCHAR(30) NOT NULL,
    lote INTEGER DEFAULT NULL,
    serie INTEGER DEFAULT NULL,
    descricao VARCHAR(50) DEFAULT NULL,
    quantidade INTEGER NOT NULL,
    origem VARCHAR(15) NOT NULL,
    FOREIGN KEY (servicos_id) REFERENCES servicos (identificador)
);

-- Ocorrencia / inspection reports
CREATE TABLE IF NOT EXISTS ocorrencias (
  identificador SERIAL PRIMARY KEY,
  servicos_id INTEGER NOT NULL,
  caixatipo TEXT,
  caixamodelo TEXT,
  numerotoi TEXT,
  nometitular TEXT,
  documentotipo TEXT,
  documentonum TEXT,
  residenciaclasse TEXT,

  motivoinspecao TEXT,
  instalacaosuspensa TEXT,
  instalacaonormalizada TEXT,
  consumidoracompanhou TEXT,
  clienteautorizoulevantamento TEXT,
  clientesolicitoupericia TEXT,
  clientequalassinou TEXT,
  clienterecusouassinar TEXT,
  clienterecusoureceber TEXT,
  fisicoentreguetoi TEXT,
  quantidadeevidencias TEXT,
  existenciaevidencias TEXT,
  descricaoirregularidade TEXT,

  grupotarifarico TEXT,
  ligacaotipo TEXT,
  quantidadeelementos TEXT,
  fornecimentotipo TEXT,
  tensaotipo TEXT,
  tensaonivel TEXT,
  ramaltipo TEXT,
  sistemaencapsulado TEXT,

  medidortipo TEXT,
  medidornumero TEXT,
  medidormarca TEXT,
  medidorano TEXT,
  medidorpatrimonio TEXT,
  medidortensao TEXT,
  medidoranominal TEXT,
  medidoramaximo TEXT,
  medidorconstante TEXT,
  medidorlocalizacao TEXT,
  medidorobservacao TEXT,

  declarantenomecompleto TEXT,
  declarantegrauafiinidade TEXT,
  declarantedocumento TEXT,
  declarantetempoocupacao TEXT,
  declarantetempounidade TEXT,
  declarantetipoocupacao TEXT,
  declaranteqntresidentes TEXT,
  declaranteemail TEXT,
  declarantecelular TEXT,

  selagemtampos TEXT,
  selagembornes TEXT,
  selagemparafuso TEXT,
  selagemtrava TEXT,
  selagemtampa TEXT,
  selagembase TEXT,
  selagemgeral TEXT,
  FOREIGN KEY (servicos_id) REFERENCES servicos (identificador)
);

CREATE TABLE IF NOT EXISTS resumos (
    identificador SERIAL PRIMARY KEY,
    relatorio_id INTEGER NOT NULL,
    referencia DATE NOT NULL,
    recurso VARCHAR(30) NOT NULL,
    login_calendario TIME NOT NULL,
    logout_calendario TIME NOT NULL,
    login_horario TIME NOT NULL,
    logout_horario TIME NOT NULL,
    login_considerado TIME NOT NULL,
    logout_considerado TIME NOT NULL,
    checklist_tempo INTERVAL NOT NULL,
    checklist_considerado INTERVAL NOT NULL,
    saida_canteiro TIME NOT NULL,
    atraso_startup INTERVAL NOT NULL,
    intervalo_tempo INTERVAL NOT NULL,
    intervalo_considerado INTERVAL NOT NULL,
    tempo_indisponivel INTERVAL NOT NULL,
    jornada_tempo INTERVAL NOT NULL,
    jornada_considerado INTERVAL NOT NULL,
    tempo_deslocando INTERVAL NOT NULL,
    tempo_executando INTERVAL NOT NULL,
    tempo_rejeitando INTERVAL NOT NULL,
    final_deslocando INTERVAL NOT NULL,
    estima_deslocando INTERVAL NOT NULL,
    estima_executando INTERVAL NOT NULL,
    tempo_ocupacao INTERVAL NOT NULL,
    tempo_ociosidade INTERVAL NOT NULL,
    tempo_produtivo INTERVAL NOT NULL,
    roteiro_alerta INTERVAL NOT NULL,
    roteiro_parado INTERVAL NOT NULL,
    roteiro_andando INTERVAL NOT NULL,
    roteiro_desligado INTERVAL NOT NULL,
    proporcao_ocupacao DOUBLE NOT NULL,
    proporcao_produtivo DOUBLE NOT NULL,
    proporcao_eficiencia DOUBLE NOT NULL,
    proporcao_indice DOUBLE NOT NULL,
    FOREIGN KEY (relatorio_id) REFERENCES relatorios (identificador)
);

CREATE UNIQUE INDEX IF NOT EXISTS idx_resumos ON resumos (relatorio_id, recurso);

-- End of schema
