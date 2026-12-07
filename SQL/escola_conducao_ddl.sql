-- Sistema de Gestão e Agendamento para Escolas de Condução
-- Grupo P1G6 - SQL Server
USE AgendamentoEC;

DROP TABLE IF EXISTS Auditoria;
DROP TABLE IF EXISTS Utilizador;
DROP TABLE IF EXISTS Aula_Realizada;
DROP TABLE IF EXISTS Agendamento_Inscricao;
DROP TABLE IF EXISTS Agendamento_Aula;
DROP TABLE IF EXISTS Disponibilidade_Instrutor;
DROP TABLE IF EXISTS Exame;
DROP TABLE IF EXISTS Pagamento;
DROP TABLE IF EXISTS Inscricao_Categoria;
DROP TABLE IF EXISTS Inscricao;
DROP TABLE IF EXISTS Bloco_Horario;
DROP TABLE IF EXISTS Veiculo;
DROP TABLE IF EXISTS Pacote_Categoria;
DROP TABLE IF EXISTS Pacote;
DROP TABLE IF EXISTS Instrutor;
DROP TABLE IF EXISTS Aluno;
DROP TABLE IF EXISTS Categoria_Carta;


-- max_alunos_pratica: quantos alunos cabem numa aula prática da categoria (B = 1, motas = 2)
CREATE TABLE Categoria_Carta (
    id_categoria        INT IDENTITY(1,1)  NOT NULL,
    sigla               VARCHAR(5)         NOT NULL,
    descricao           VARCHAR(100),
    max_alunos_pratica  TINYINT            NOT NULL DEFAULT 1,
    CONSTRAINT PK_Categoria_Carta PRIMARY KEY (id_categoria),
    CONSTRAINT UQ_Categoria_Carta_sigla UNIQUE (sigla),
    CONSTRAINT CK_Categoria_Carta_max_alunos CHECK (max_alunos_pratica >= 1)
);

CREATE TABLE Aluno (
    id_aluno         INT IDENTITY(1,1)  NOT NULL,
    nome             VARCHAR(100)       NOT NULL,
    nif              CHAR(9)            NOT NULL,
    email            VARCHAR(100)       NOT NULL,
    telefone         VARCHAR(20),
    data_nascimento  DATE               NOT NULL,
    CONSTRAINT PK_Aluno PRIMARY KEY (id_aluno),
    CONSTRAINT UQ_Aluno_nif UNIQUE (nif),
    CONSTRAINT UQ_Aluno_email UNIQUE (email),
    CONSTRAINT CK_Aluno_nif CHECK (nif NOT LIKE '%[^0-9]%')
);

-- contas da aplicação: o Cliente é sempre um aluno e o Funcionário nunca;
-- a palavra-passe não fica guardada, só o hash (PBKDF2) e o salt, os dois em Base64
CREATE TABLE Utilizador (
    id_utilizador    INT IDENTITY(1,1)  NOT NULL,
    nome_utilizador  VARCHAR(30)        NOT NULL,
    perfil           VARCHAR(12)        NOT NULL,
    id_aluno         INT,
    hash_password    VARCHAR(44)        NOT NULL,
    salt             VARCHAR(24)        NOT NULL,
    CONSTRAINT PK_Utilizador PRIMARY KEY (id_utilizador),
    CONSTRAINT FK_Utilizador_Aluno FOREIGN KEY (id_aluno) REFERENCES Aluno (id_aluno),
    CONSTRAINT UQ_Utilizador_nome UNIQUE (nome_utilizador),
    CONSTRAINT CK_Utilizador_aluno CHECK (
        (perfil = 'Cliente' AND id_aluno IS NOT NULL) OR
        (perfil = 'Funcionario' AND id_aluno IS NULL))
);

-- cada aluno tem no máximo uma conta
CREATE UNIQUE INDEX UX_Utilizador_aluno
    ON Utilizador (id_aluno)
    WHERE id_aluno IS NOT NULL;

CREATE TABLE Instrutor (
    id_instrutor            INT IDENTITY(1,1)  NOT NULL,
    nome                    VARCHAR(100)       NOT NULL,
    nif                     CHAR(9)            NOT NULL,
    email                   VARCHAR(100)       NOT NULL,
    num_carteira_prof       VARCHAR(20)        NOT NULL,
    data_validade_carteira  DATE               NOT NULL,
    CONSTRAINT PK_Instrutor PRIMARY KEY (id_instrutor),
    CONSTRAINT UQ_Instrutor_nif UNIQUE (nif),
    CONSTRAINT UQ_Instrutor_email UNIQUE (email),
    CONSTRAINT UQ_Instrutor_carteira UNIQUE (num_carteira_prof),
    CONSTRAINT CK_Instrutor_nif CHECK (nif NOT LIKE '%[^0-9]%')
);

CREATE TABLE Pacote (
    id_pacote           INT IDENTITY(1,1)  NOT NULL,
    nome                VARCHAR(60)        NOT NULL,
    qtd_aulas_teoricas  INT                NOT NULL,
    qtd_aulas_praticas  INT                NOT NULL,
    preco_total         DECIMAL(8,2)       NOT NULL,
    CONSTRAINT PK_Pacote PRIMARY KEY (id_pacote),
    CONSTRAINT CK_Pacote_aulas CHECK (qtd_aulas_teoricas >= 0 AND qtd_aulas_praticas >= 0),
    CONSTRAINT CK_Pacote_preco CHECK (preco_total > 0)
);

CREATE TABLE Pacote_Categoria (
    id_pacote     INT  NOT NULL,
    id_categoria  INT  NOT NULL,
    CONSTRAINT PK_Pacote_Categoria PRIMARY KEY (id_pacote, id_categoria),
    CONSTRAINT FK_Pacote_Categoria_Pacote FOREIGN KEY (id_pacote) REFERENCES Pacote (id_pacote),
    CONSTRAINT FK_Pacote_Categoria_Categoria FOREIGN KEY (id_categoria) REFERENCES Categoria_Carta (id_categoria)
);

CREATE TABLE Veiculo (
    id_veiculo             INT IDENTITY(1,1)  NOT NULL,
    id_categoria           INT                NOT NULL,
    matricula              VARCHAR(10)        NOT NULL,
    marca                  VARCHAR(40)        NOT NULL,
    modelo                 VARCHAR(40),
    estado                 VARCHAR(12)        NOT NULL DEFAULT 'Ativo',
    data_proxima_inspecao  DATE,
    CONSTRAINT PK_Veiculo PRIMARY KEY (id_veiculo),
    CONSTRAINT FK_Veiculo_Categoria FOREIGN KEY (id_categoria) REFERENCES Categoria_Carta (id_categoria),
    CONSTRAINT UQ_Veiculo_matricula UNIQUE (matricula),
    CONSTRAINT UQ_Veiculo_categoria UNIQUE (id_veiculo, id_categoria),
    CONSTRAINT CK_Veiculo_estado CHECK (estado IN ('Ativo', 'Manutencao', 'Inativo'))
);

CREATE TABLE Bloco_Horario (
    id_bloco     INT IDENTITY(1,1)  NOT NULL,
    hora_inicio  TIME(0)            NOT NULL,
    hora_fim     TIME(0)            NOT NULL,
    CONSTRAINT PK_Bloco_Horario PRIMARY KEY (id_bloco),
    CONSTRAINT UQ_Bloco_Horario_inicio UNIQUE (hora_inicio),
    CONSTRAINT CK_Bloco_Horario_horas CHECK (hora_fim > hora_inicio)
);

CREATE TABLE Inscricao (
    id_inscricao              INT IDENTITY(1,1)  NOT NULL,
    id_aluno                  INT                NOT NULL,
    id_pacote                 INT                NOT NULL,
    num_licenca_aprendizagem  VARCHAR(20)        NOT NULL,
    data_licenca              DATE               NOT NULL,
    validade_licenca          AS DATEADD(year, 2, data_licenca) PERSISTED,
    estado_inscricao          VARCHAR(12)        NOT NULL DEFAULT 'Ativa',
    CONSTRAINT PK_Inscricao PRIMARY KEY (id_inscricao),
    CONSTRAINT FK_Inscricao_Aluno FOREIGN KEY (id_aluno) REFERENCES Aluno (id_aluno),
    CONSTRAINT FK_Inscricao_Pacote FOREIGN KEY (id_pacote) REFERENCES Pacote (id_pacote),
    CONSTRAINT UQ_Inscricao_licenca UNIQUE (num_licenca_aprendizagem),
    CONSTRAINT UQ_Inscricao_pacote UNIQUE (id_inscricao, id_pacote),
    CONSTRAINT CK_Inscricao_estado CHECK (estado_inscricao IN ('Ativa', 'Concluida', 'Cancelada'))
);

-- um aluno só tem uma inscrição ativa em cada pacote;
-- depois de concluída ou cancelada, pode voltar a inscrever-se
CREATE UNIQUE INDEX UX_Inscricao_ativa
    ON Inscricao (id_aluno, id_pacote)
    WHERE estado_inscricao = 'Ativa';

CREATE TABLE Inscricao_Categoria (
    id_inscricao  INT  NOT NULL,
    id_categoria  INT  NOT NULL,
    id_pacote     INT  NOT NULL,
    CONSTRAINT PK_Inscricao_Categoria PRIMARY KEY (id_inscricao, id_categoria),
    CONSTRAINT FK_Inscricao_Categoria_Inscricao FOREIGN KEY (id_inscricao, id_pacote) REFERENCES Inscricao (id_inscricao, id_pacote),
    CONSTRAINT FK_Inscricao_Categoria_Pacote FOREIGN KEY (id_pacote, id_categoria) REFERENCES Pacote_Categoria (id_pacote, id_categoria)
);

CREATE TABLE Pagamento (
    id_pagamento      INT IDENTITY(1,1)  NOT NULL,
    id_inscricao      INT                NOT NULL,
    valor             DECIMAL(8,2)       NOT NULL,
    data_pagamento    DATE               NOT NULL DEFAULT GETDATE(),
    metodo_pagamento  VARCHAR(15)        NOT NULL,
    estado_pagamento  VARCHAR(10)        NOT NULL DEFAULT 'Pendente',
    CONSTRAINT PK_Pagamento PRIMARY KEY (id_pagamento),
    CONSTRAINT FK_Pagamento_Inscricao FOREIGN KEY (id_inscricao) REFERENCES Inscricao (id_inscricao),
    CONSTRAINT CK_Pagamento_valor CHECK (valor > 0),
    CONSTRAINT CK_Pagamento_metodo CHECK (metodo_pagamento IN ('Dinheiro', 'Multibanco', 'MBWay', 'Transferencia')),
    CONSTRAINT CK_Pagamento_estado CHECK (estado_pagamento IN ('Pago', 'Pendente', 'Anulado'))
);

CREATE TABLE Exame (
    id_exame        INT IDENTITY(1,1)  NOT NULL,
    id_inscricao    INT                NOT NULL,
    id_categoria    INT                NOT NULL,
    tipo_exame      VARCHAR(8)         NOT NULL,
    data_hora       DATETIME           NOT NULL,
    centro_exame    VARCHAR(60)        NOT NULL,
    taxa_imt_paga   BIT                NOT NULL DEFAULT 0,
    resultado       VARCHAR(10)        NOT NULL DEFAULT 'Pendente',
    CONSTRAINT PK_Exame PRIMARY KEY (id_exame),
    CONSTRAINT FK_Exame_Inscricao_Categoria FOREIGN KEY (id_inscricao, id_categoria) REFERENCES Inscricao_Categoria (id_inscricao, id_categoria),
    CONSTRAINT CK_Exame_tipo CHECK (tipo_exame IN ('Teorico', 'Pratico')),
    CONSTRAINT CK_Exame_resultado CHECK (resultado IN ('Pendente', 'Aprovado', 'Reprovado', 'Faltou'))
);

-- só há um exame à espera de resultado por inscrição, categoria e tipo
CREATE UNIQUE INDEX UX_Exame_pendente
    ON Exame (id_inscricao, id_categoria, tipo_exame)
    WHERE resultado = 'Pendente';

-- dia_semana: 1 = segunda-feira ... 7 = domingo
CREATE TABLE Disponibilidade_Instrutor (
    id_instrutor  INT      NOT NULL,
    dia_semana    TINYINT  NOT NULL,
    id_bloco      INT      NOT NULL,
    CONSTRAINT PK_Disponibilidade_Instrutor PRIMARY KEY (id_instrutor, dia_semana, id_bloco),
    CONSTRAINT FK_Disponibilidade_Instrutor FOREIGN KEY (id_instrutor) REFERENCES Instrutor (id_instrutor),
    CONSTRAINT FK_Disponibilidade_Bloco FOREIGN KEY (id_bloco) REFERENCES Bloco_Horario (id_bloco),
    CONSTRAINT CK_Disponibilidade_dia CHECK (dia_semana BETWEEN 1 AND 7)
);

CREATE TABLE Agendamento_Aula (
    id_agendamento  INT IDENTITY(1,1)  NOT NULL,
    id_categoria    INT                NOT NULL,
    id_instrutor    INT                NOT NULL,
    id_veiculo      INT,
    id_bloco        INT                NOT NULL,
    data            DATE               NOT NULL,
    tipo_aula       VARCHAR(8)         NOT NULL,
    estado          VARCHAR(10)        NOT NULL DEFAULT 'Marcado',
    CONSTRAINT PK_Agendamento_Aula PRIMARY KEY (id_agendamento),
    CONSTRAINT FK_Agendamento_Categoria FOREIGN KEY (id_categoria) REFERENCES Categoria_Carta (id_categoria),
    CONSTRAINT FK_Agendamento_Instrutor FOREIGN KEY (id_instrutor) REFERENCES Instrutor (id_instrutor),
    CONSTRAINT FK_Agendamento_Veiculo FOREIGN KEY (id_veiculo, id_categoria) REFERENCES Veiculo (id_veiculo, id_categoria),
    CONSTRAINT FK_Agendamento_Bloco FOREIGN KEY (id_bloco) REFERENCES Bloco_Horario (id_bloco),
    CONSTRAINT UQ_Agendamento_categoria UNIQUE (id_agendamento, id_categoria),
    CONSTRAINT CK_Agendamento_tipo CHECK (tipo_aula IN ('Teorica', 'Pratica')),
    CONSTRAINT CK_Agendamento_estado CHECK (estado IN ('Marcado', 'Cancelado')),
    CONSTRAINT CK_Agendamento_veiculo CHECK (
        (tipo_aula = 'Teorica' AND id_veiculo IS NULL) OR
        (tipo_aula = 'Pratica' AND id_veiculo IS NOT NULL))
);

-- um instrutor e um veículo só têm uma aula marcada por dia e bloco;
-- as aulas canceladas ficam fora do índice, por isso libertam o bloco
CREATE UNIQUE INDEX UX_Agendamento_instrutor
    ON Agendamento_Aula (id_instrutor, data, id_bloco)
    WHERE estado = 'Marcado';

CREATE UNIQUE INDEX UX_Agendamento_veiculo
    ON Agendamento_Aula (id_veiculo, data, id_bloco)
    WHERE estado = 'Marcado' AND id_veiculo IS NOT NULL;

-- relação n para m (2 alunos de categoria A# podem ter uma aula ao mesmo tempo);
-- id_categoria repete a categoria da aula para as duas chaves estrangeiras garantirem
-- que o aluno está inscrito nessa categoria
CREATE TABLE Agendamento_Inscricao (
    id_agendamento  INT  NOT NULL,
    id_inscricao    INT  NOT NULL,
    id_categoria    INT  NOT NULL,
    CONSTRAINT PK_Agendamento_Inscricao PRIMARY KEY (id_agendamento, id_inscricao),
    CONSTRAINT FK_Agend_Insc_Agendamento FOREIGN KEY (id_agendamento, id_categoria) REFERENCES Agendamento_Aula (id_agendamento, id_categoria),
    CONSTRAINT FK_Agend_Insc_Inscricao FOREIGN KEY (id_inscricao, id_categoria) REFERENCES Inscricao_Categoria (id_inscricao, id_categoria)
);

-- uma linha por aluno e por aula, criada só quando a aula acontece
CREATE TABLE Aula_Realizada (
    id_agendamento  INT           NOT NULL,
    id_inscricao    INT           NOT NULL,
    presenca        VARCHAR(8)    NOT NULL,
    nota_instrutor  TINYINT,
    observacoes     VARCHAR(300),
    data_registo    DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_Aula_Realizada PRIMARY KEY (id_agendamento, id_inscricao),
    CONSTRAINT FK_Aula_Realizada_Agend_Insc FOREIGN KEY (id_agendamento, id_inscricao) REFERENCES Agendamento_Inscricao (id_agendamento, id_inscricao),
    CONSTRAINT CK_Aula_Realizada_presenca CHECK (presenca IN ('Presente', 'Faltou')),
    CONSTRAINT CK_Aula_Realizada_nota CHECK (nota_instrutor BETWEEN 1 AND 5)
);

-- quem fez o quê e quando: é a aplicação que escreve aqui, na mesma transação da operação;
-- não tem chave estrangeira para Utilizador porque também guarda as entradas recusadas
CREATE TABLE Auditoria (
    id_auditoria  INT IDENTITY(1,1)  NOT NULL,
    data_hora     DATETIME           NOT NULL DEFAULT GETDATE(),
    utilizador    VARCHAR(30)        NOT NULL,
    perfil        VARCHAR(12),
    operacao      VARCHAR(40)        NOT NULL,
    entidade      VARCHAR(30)        NOT NULL,
    id_registo    INT,
    detalhe       VARCHAR(200),
    CONSTRAINT PK_Auditoria PRIMARY KEY (id_auditoria)
);
