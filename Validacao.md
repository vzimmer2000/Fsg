# CHECKLIST DO DOCMENTO EM PDF

## 2-REQUISITOS FUNCIONAIS

- RF01 - OK
  - Cadastrar questão
  - POST /questoes
  - 201 Created com o id

- RF02 - OK
  - Consultar questão
  - GET /questoes/{id}
  - 200 OK

- RF03 - OK
  - Listar Questões
  - GET /questoes?disciplina=POO II&conteudo=SOLID
  - 200 OK

- RF04 - OK
  - Gerar prova
    -POST/provas
  - 201 Created com o id

- RF05 - OK
  - Consultar questão
  - GET /provas/{id}
  - 200 OK

## 3-REGRAS DE NEGÓCIO

- OK RN01. Uma questão só é criada se todos os campos forem válidos (RF01). Caso contrário, a API
  responde 400
- OK RN02. Se o filtro encontrar menos questões do que numeroQuestoes , a prova não é gerada e a API
  responde 422 informando quantas questões existem.
- OK RN03. As questões da prova são sorteadas entre as do filtro e não se repetem.
- OK RN04. As alternativas mantêm a ordem do cadastro e recebem as letras A, B, C...
- OK RN05. Os id s de questões e provas são inteiros s Sequenciais gerados pelos repositórios.
- OK RN06. Consulta de questão ou prova inexistente responde 404 .

## 4-ESTRUTURA

### GeradorProvas.Dominio

#### OK

- Alternativa
- Questao
- Prova
- RegraNegocioException

### GeradorProvas.Aplicacao

#### OK

- Interfaces
  - IRepositorioQuestoes
  - IRepositorioProvas
  - IEmbaralhador
- Serviços
  - ServicoCadastroQuestao
  - ServicoConsultaQuestao
  - ServicoGeradorProva
  - ServicoConsultaProva
- Mapeadores
  - MapeadorProva
- DTOs
  - AlternativaDto
  - CriarAlternativaDto
  - CriarQuestaoDto
  - GerarProvaDto
  - ProvaDto
  - QuestaoDto
  - QuestaoProvaDto
- Excecoes
  - RecursoNaoEncontradoException

### GeradorProvas.Infraestrutura

#### OK

- Repositorios
  - RepositorioQuestoesEmMemoria
  - RepositorioProvasEmMemoria
- Sorteador
  - EmbaralhadorAleatorio

### GeradorProvas.Apresentacao

### OK

- Controllers
  - ProvasControler
  - QuestoesController
- Program.cs

## Requisitos técnicos - TODOS FORAM ATENDIDOS

- .NET 10 ( net10.0 ), C# 14, ASP.NET Core com controllers.
- Questões e provas guardadas em memória (listas dentro dos repositórios). Não é preciso banco de
  dados.
- O Domínio não referencia nenhum outro projeto.
- Controllers sem regra de negócio: recebem o DTO e chamam o serviço.
- Um serviço por responsabilidade: cadastrar questão, consultar questões, gerar prova e consultar
  prova.
- Serviços e repositórios registrados no container de injeção de dependência no Program.cs .
- Padrão de código da disciplina: namespace file-scoped Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.<Camada> , uma classe por arquivo, sem
  campos públicos, campos privados em \_camelCase
