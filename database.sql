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
    nota BIGINT NOT NULL,
    atividade BIGINT UNIQUE NOT NULL,
    situacao_id INTEGER NOT NULL,
    finalizacao VARCHAR(120) NOT NULL,
    criado_em TIMESTAMP NOT NULL,
    atualizado_em TIMESTAMP NOT NULL,
    observacao VARCHAR(500) DEFAULT NULL,
    FOREIGN KEY (relatorio_id) REFERENCES relatorios (identificador)
);

CREATE TABLE IF NOT EXISTS informacao_situacao (
  identificador INTEGER PRIMARY KEY,
  descricao VARCHAR(15) UNIQUE NOT NULL,
);

INSERT INTO informacao_situacao (identificador, descricao) VALUES
(1, 'cancelado'), (2, 'pendente'), (3, 'em rota'), (4, 'iniciado'),
(5, 'concluído'), (6, 'não concluído'), (7, 'suspenso');

-- General information about activities
CREATE TABLE IF NOT EXISTS informacoes (
    identificador SERIAL PRIMARY KEY,
    servico_id INTEGER NOT NULL,
    situacao_id INTEGER DEFAULT NULL,
    dano_tipo VARCHAR(30) DEFAULT NULL,
    vencimento TIMESTAMP DEFAULT NULL,
    descricao VARCHAR(50) DEFAULT NULL,
    observacao VARCHAR(500) DEFAULT NULL,
    FOREIGN KEY (situacao_id) REFERENCES informacao_situacao (identificador)
    FOREIGN KEY (servico_id) REFERENCES servicos (identificador)
);

-- Finalization / parts used in a service
CREATE TABLE IF NOT EXISTS finalizacoes (
    identificador SERIAL PRIMARY KEY,
    servico_id INTEGER NOT NULL,
    codigo VARCHAR(50) NOT NULL,
    quantidade INTEGER DEFAULT 1,
    FOREIGN KEY (servico_id) REFERENCES servicos (identificador)
);

CREATE TABLE IF NOT EXISTS material_tipos (
  identificador INTEGER PRIMARY KEY,
  descricao VARCHAR(30) UNIQUE NOT NULL
);

INSERT INTO material_tipos (identificador, descricao) VALUES
(1, 'Lacre'),
(2, 'Material'),
(3, 'Medidor'),
(4, 'Transformador Corrente'),
(5, 'Outro Material Serializado'),
(6, 'Medidor Passivo'),
(7, 'Medidor Tarifa Branca');

CREATE TABLE IF NOT EXISTS material_origens (
  identificador INTEGER PRIMARY KEY,
  descricao VARCHAR(10) UNIQUE NOT NULL
);

INSERT INTO material_origens (identificador, descricao) VALUES
(1, 'customer'), (2, 'install'), (3, 'deinstall');

-- Materials used / delivered
CREATE TABLE IF NOT EXISTS materiais (
    identificador SERIAL PRIMARY KEY,
    servico_id INTEGER NOT NULL,
    tipo_id INTEGER NOT NULL,
    lote INTEGER DEFAULT NULL,
    serie INTEGER DEFAULT NULL,
    descricao VARCHAR(50) DEFAULT NULL,
    quantidade INTEGER NOT NULL,
    origem_id INTEGER NOT NULL,
    FOREIGN KEY (tipo_id) REFERENCES material_tipos (identificador),
    FOREIGN KEY (origem_id) REFERENCES material_origens (identificador),
    FOREIGN KEY (servico_id) REFERENCES servicos (identificador)
);

-- Ocorrencia / inspection reports
CREATE TABLE IF NOT EXISTS ocorrencias (
  identificador SERIAL PRIMARY KEY,
  servico_id INTEGER NOT NULL,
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
  FOREIGN KEY (servico_id) REFERENCES servicos (identificador)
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
