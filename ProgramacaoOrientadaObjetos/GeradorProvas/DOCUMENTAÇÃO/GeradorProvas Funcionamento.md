# GeradorProvas Funcionamento

## 1. Objetivo e escopo

O GeradorProvas é uma API ASP.NET Core para cadastrar questões de múltipla escolha, consultá-las por identificador ou por disciplina/conteúdo e montar provas a partir de questões existentes. A aplicação valida os dados, escolhe aleatoriamente a quantidade solicitada de questões e permite consultar uma prova gerada.

O escopo implementado é deliberadamente simples: não há banco de dados, autenticação, usuários, edição ou exclusão de questões/provas. Os dados ficam em coleções na memória do processo.

## 2. Visão geral das camadas

```text
Cliente HTTP
    ↓
Apresentação (Controllers)
    ↓
Aplicação (Serviços, DTOs, interfaces e mapeador)
    ↓                         ↑
Domínio              Infraestrutura
                       (repositórios e sorteio)
```

Uma leitura mais precisa das dependências entre projetos é:

- **Domínio** não depende de nenhum dos outros projetos. Define as entidades e as regras de negócio centrais.
- **Aplicação** depende de **Domínio**. Os serviços coordenam os casos de uso usando interfaces de repositório e de embaralhamento.
- **Infraestrutura** depende de **Aplicação** e **Domínio**. Ela implementa as interfaces definidas pela Aplicação e fornece armazenamento em memória e sorteio.
- **Apresentação** referencia os outros projetos para configurar a aplicação, resolver serviços, receber e responder às requisições HTTP.

O fluxo de execução segue da Apresentação para a Aplicação; a Aplicação chama abstrações cujas implementações são fornecidas pela Infraestrutura. Essa separação permite que os casos de uso não precisem conhecer os detalhes concretos do armazenamento nem do algoritmo de embaralhamento.

## 3. Projetos da solução

| Projeto                        | Responsabilidade                                                                                        |
| ------------------------------ | ------------------------------------------------------------------------------------------------------- |
| `GeradorProvas.Apresentacao`   | Inicialização ASP.NET Core, injeção de dependência, rotas e tradução dos resultados/exceções para HTTP. |
| `GeradorProvas.Aplicacao`      | Casos de uso, contratos de dependência, DTOs e conversão de entidades para respostas.                   |
| `GeradorProvas.Dominio`        | Entidades e validações que protegem as regras essenciais do negócio.                                    |
| `GeradorProvas.Infraestrutura` | Implementações concretas de repositórios e embaralhamento.                                              |

Todos os projetos usam .NET 10, nullable reference types e implicit usings. A solução agrega os quatro projetos em `GeradorProvas.slnx`.

## 4. Domínio: entidades e regras

O Domínio representa os conceitos do negócio, sem depender de HTTP, ASP.NET Core ou de um banco de dados.

### 4.1 `Alternativa`

Representa uma opção de resposta de uma questão:

- `Texto`: texto da opção.
- `Correta`: indica se é a resposta certa.
- O construtor rejeita texto nulo, vazio ou composto apenas por espaços, lançando `RegraNegocioException`.
- O texto é armazenado com espaços externos removidos.

A classe não decide a quantidade de alternativas nem quantas são corretas; essa validação pertence à entidade `Questao`, que conhece o conjunto completo.

### 4.2 `Questao`

Representa uma questão cadastrada, identificada por `Id`, `Disciplina`, `Conteudo` e `Enunciado`, com uma coleção de `Alternativa`.

O construtor valida que:

1. O ID é maior que zero.
2. Disciplina, conteúdo e enunciado não são vazios.
3. A coleção de alternativas foi fornecida.
4. Existem de duas a cinco alternativas.
5. Nenhum item da coleção é nulo.
6. Exatamente uma alternativa está marcada como correta.

Disciplina, conteúdo e enunciado são armazenados sem espaços externos. As alternativas recebidas são copiadas para uma lista privada e expostas como `IReadOnlyList<Alternativa>`, impedindo que o consumidor altere diretamente a coleção por meio da propriedade.

Essa entidade é o principal ponto de proteção das regras de cadastro: qualquer caminho que tente construir uma questão inválida falha antes de obter uma entidade válida.

### 4.3 `Prova`

Representa uma prova com `Id`, `Nome`, `Disciplina` e uma coleção de questões.

O construtor valida ID positivo, nome e disciplina preenchidos, coleção fornecida, ausência de questões nulas e pelo menos uma questão. Nome e disciplina são armazenados com espaços externos removidos. A coleção de questões é copiada e exposta como somente leitura.

A entidade não verifica por conta própria se todas as questões pertencem à disciplina indicada na prova. No fluxo da API, essa correspondência é obtida pelo filtro do repositório antes da construção da prova.

### 4.4 `RegraNegocioException`

Exceção do Domínio para comunicar violações de regras das entidades. Ela distingue uma regra de negócio inválida de uma falha de transporte HTTP ou de um problema de argumento técnico. A Apresentação decide qual status HTTP usar quando captura essa exceção.

## 5. Aplicação: contratos, DTOs, mapeamento e serviços

### 5.1 Interfaces de integração

As interfaces ficam na Aplicação. Os serviços dependem delas, não das classes concretas da Infraestrutura.

#### `IRepositorioQuestoes`

- `ObterProximoId()`: solicita o próximo identificador de questão.
- `Adicionar(Questao questao)`: armazena uma questão.
- `ObterPorId(int id)`: retorna a questão ou `null` se não existir.
- `Listar(string disciplina, string? conteudo)`: consulta por disciplina e, opcionalmente, conteúdo.
- `Filtrar(string disciplina, IReadOnlyList<string> conteudos)`: retorna questões da disciplina associadas a qualquer um dos conteúdos indicados.

#### `IRepositorioProvas`

- `ObterProximoId()`: solicita o próximo identificador de prova.
- `Adicionar(Prova prova)`: armazena uma prova.
- `ObterPorId(int id)`: retorna a prova ou `null` se não existir.

#### `IEmbaralhador`

- `Embaralhar<T>(IEnumerable<T> itens)`: recebe uma sequência genérica e devolve uma sequência embaralhada somente para leitura.

Essa interface torna a estratégia de sorteio substituível, por exemplo, para testes determinísticos, sem fazer o serviço depender diretamente de `Random`.

### 5.2 DTOs

DTOs são os formatos usados para entrada e saída dos casos de uso/API. Eles não são as entidades de domínio: permitem que a forma de transporte seja diferente do modelo interno.

| DTO                   | Papel                                                                                                      |
| --------------------- | ---------------------------------------------------------------------------------------------------------- |
| `CriarAlternativaDto` | Entrada de uma alternativa no cadastro: `Texto` e `Correta`.                                               |
| `CriarQuestaoDto`     | Entrada do cadastro: `Disciplina`, `Conteudo`, `Enunciado` e lista de alternativas.                        |
| `GerarProvaDto`       | Entrada da geração: `Nome`, `Disciplina`, lista `Conteudos` e `NumeroQuestoes`.                            |
| `AlternativaDto`      | Resposta de uma alternativa: letra exibida e texto. Não contém a flag `Correta`.                           |
| `QuestaoDto`          | Resposta para consulta de questão: identidade, classificação, enunciado, alternativas e `LetraCorreta`.    |
| `QuestaoProvaDto`     | Item da prova: número sequencial, enunciado e alternativas. Não contém ID da questão nem resposta correta. |
| `ProvaDto`            | Resposta da prova: ID, nome, disciplina e lista de itens da prova.                                         |

Os DTOs são records posicionais. As listas recebidas no cadastro/geração são referências a coleções; a aplicação e o domínio fazem validações e, no domínio, cópias para as coleções das entidades.

### 5.3 `ServicoCadastroQuestao`

Implementa o caso de uso de cadastrar questão.

1. Verifica se o DTO recebido é nulo.
2. Exige que a lista de alternativas exista e não contenha elementos nulos.
3. Converte cada `CriarAlternativaDto` em uma entidade `Alternativa`.
4. Solicita um ID ao repositório.
5. Constrói a entidade `Questao`, que executa as validações de domínio.
6. Persiste a questão através de `IRepositorioQuestoes.Adicionar`.
7. Retorna o ID cadastrado.

O serviço coordena a conversão e a persistência; a validação de limites e da resposta correta fica na entidade do Domínio.

### 5.4 `ServicoConsultaQuestao`

Implementa os casos de uso de consulta de questões.

- **`ObterPorId(int id)`**: busca no repositório; se não encontrar, lança `RecursoNaoEncontradoException`. Se encontrar, converte para `QuestaoDto`.
- **`Listar(string disciplina, string? conteudo)`**: exige disciplina preenchida, remove espaços externos dos filtros, trata conteúdo vazio como filtro ausente, consulta o repositório e converte cada resultado para DTO. Devolve a lista como somente leitura.
- **`ParaDto(Questao questao)`**: método privado que percorre as alternativas na ordem armazenada, atribui letras começando em A e determina a letra cuja alternativa tem `Correta == true`. O DTO da consulta inclui essa letra correta.

O serviço não implementa a comparação textual do filtro; essa responsabilidade está no repositório.

### 5.5 `ServicoGeradorProva`

Implementa o caso de uso central de geração:

1. Verifica se o DTO é nulo.
2. Exige nome e disciplina preenchidos.
3. Exige pelo menos um conteúdo e rejeita conteúdos nulos/vazios.
4. Exige que `NumeroQuestoes` seja maior que zero.
5. Solicita ao repositório as questões da disciplina e dos conteúdos informados.
6. Se a quantidade disponível for menor que a solicitada, lança `RegraNegocioException` com a quantidade solicitada e disponível.
7. Embaralha as questões disponíveis através de `IEmbaralhador`.
8. Seleciona as primeiras `NumeroQuestoes` questões da sequência embaralhada.
9. Solicita um ID de prova, cria `Prova`, persiste-a e converte-a para `ProvaDto`.

O serviço mantém a regra de seleção aleatória fora da implementação de armazenamento. A disponibilidade é verificada antes de criar a prova, evitando uma prova parcial.

### 5.6 `ServicoConsultaProva`

Implementa a consulta de prova por ID:

- **`ObterPorId(int id)`**: busca no repositório; se não encontrar, lança `RecursoNaoEncontradoException`; se encontrar, usa `MapeadorProva.ParaDto` para criar a resposta.

### 5.7 `MapeadorProva`

É um mapeador estático, sem estado, que transforma `Prova` em `ProvaDto`.

- Rejeita uma prova nula.
- Percorre as questões na ordem armazenada na prova.
- Atribui números sequenciais às questões, começando em 1.
- Para cada questão, percorre as alternativas na ordem original e atribui letras começando em A.
- Copia os textos das alternativas para `AlternativaDto`.
- Devolve listas somente para leitura.

Esse mapeador não inclui a resposta correta nem o ID da questão no DTO da prova. Isso é diferente de `ServicoConsultaQuestao`, cujo `QuestaoDto` informa a letra correta.

### 5.8 `RecursoNaoEncontradoException`

Exceção da Aplicação usada quando uma consulta por ID não encontra o recurso. A camada HTTP a converte em 404. Ela é distinta de `RegraNegocioException`, que representa uma regra do domínio.

## 6. Infraestrutura

### 6.1 `RepositorioQuestoesEmMemoria`

Implementa `IRepositorioQuestoes` com uma lista privada de questões e um contador de IDs.

- `ObterProximoId()` incrementa o contador e devolve o novo valor.
- `Adicionar(Questao)` rejeita argumento nulo e IDs duplicados; adiciona a questão e ajusta o contador para que fique pelo menos no maior ID inserido.
- `ObterPorId(int)` percorre a lista e devolve a questão correspondente ou `null`.
- `Listar(disciplina, conteudo)` valida disciplina, remove espaços externos dos filtros e compara disciplina/conteúdo sem diferenciar maiúsculas de minúsculas. Conteúdo nulo/vazio significa “qualquer conteúdo”. Ordena os resultados por ID crescente.
- `Filtrar(disciplina, conteudos)` valida disciplina e conteúdos, normaliza conteúdos não vazios e os guarda em um `HashSet` que não diferencia maiúsculas de minúsculas. Retorna cada questão correspondente uma vez, ordenada por ID crescente.

Consequência do `HashSet`: conteúdos repetidos na solicitação não duplicam questões no resultado. A comparação é insensível a maiúsculas/minúsculas, mas não há normalização de acentos.

### 6.2 `RepositorioProvasEmMemoria`

Implementa `IRepositorioProvas` com uma lista privada de provas e seu próprio contador de IDs.

- `ObterProximoId()` incrementa e devolve o contador.
- `Adicionar(Prova)` rejeita argumento nulo e IDs duplicados; adiciona a prova e atualiza o contador pelo maior ID inserido.
- `ObterPorId(int)` percorre a lista e devolve a prova correspondente ou `null`.

Cada repositório mantém seu próprio contador: IDs de questões e IDs de provas pertencem a sequências distintas.

### 6.3 `EmbaralhadorAleatorio`

Implementa `IEmbaralhador` usando uma instância de `Random` recebida no construtor.

- Rejeita gerador aleatório ou sequência nulos.
- Copia os itens para uma lista nova, sem alterar a coleção do repositório.
- Aplica o algoritmo Fisher–Yates, escolhendo a cada passo um índice aleatório dentro da parte ainda não embaralhada.
- Retorna a lista como somente leitura.

No fluxo atual, essa implementação embaralha as **questões**. A ordem das alternativas de cada questão não é embaralhada: elas seguem a ordem cadastrada.

## 7. Apresentação: inicialização e endpoints

### 7.1 `Program.cs` e injeção de dependência

O processo de inicialização registra:

- `IRepositorioQuestoes` → `RepositorioQuestoesEmMemoria` como **Singleton**.
- `IRepositorioProvas` → `RepositorioProvasEmMemoria` como **Singleton**.
- `Random` → `Random.Shared` como **Singleton**.
- `IEmbaralhador` → `EmbaralhadorAleatorio` como **Scoped**.
- Cada serviço de aplicação como **Scoped**.

Os repositórios Singleton são compartilhados entre as requisições durante a vida do processo. O embaralhador e os serviços Scoped são criados por escopo de requisição, usando o `Random.Shared` compartilhado. O programa registra controllers, constrói a aplicação, mapeia as rotas dos controllers e inicia o servidor.

### 7.2 `QuestoesController`

Rota-base: `/questoes`. O atributo `[ApiController]` habilita convenções de binding/validação da API; os métodos também tratam erros da aplicação explicitamente.

| Método HTTP | Endpoint                                | Comportamento e resposta                                                                                                                      |
| ----------- | --------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| `POST`      | `/questoes`                             | Recebe `CriarQuestaoDto`, chama cadastro e devolve 201 Created, com `{ "id": ... }` e referência para a rota de consulta.                     |
| `GET`       | `/questoes/{id}`                        | Consulta questão por ID e devolve 200 com `QuestaoDto`; não encontrada: 404.                                                                  |
| `GET`       | `/questoes?disciplina=...&conteudo=...` | Lista por disciplina e, se presente, conteúdo. `conteudo` é opcional. Devolve 200, inclusive quando a lista está vazia; filtro inválido: 400. |

No cadastro, argumentos inválidos e violações das regras de `Questao` são convertidos em 400. A controller produz respostas de erro no formato `Problem` e inclui título e detalhe.

### 7.3 `ProvasController`

Rota-base: `/provas`.

| Método HTTP | Endpoint       | Comportamento e resposta                                                                                             |
| ----------- | -------------- | -------------------------------------------------------------------------------------------------------------------- |
| `POST`      | `/provas`      | Recebe `GerarProvaDto`, gera e persiste uma prova, devolvendo 201 Created com `ProvaDto` e referência para consulta. |
| `GET`       | `/provas/{id}` | Consulta por ID e devolve 200 com `ProvaDto`; não encontrada: 404.                                                   |

No POST, argumentos inválidos (incluindo os filtros e a quantidade) resultam em 400. A insuficiência de questões é uma `RegraNegocioException` e resulta em 422 Unprocessable Entity.

### 7.4 Tratamento de erros observado

- `ArgumentException` (incluindo `ArgumentNullException`, sua subclasse) é tratado pelas controllers como erro de entrada 400 nos endpoints correspondentes.
- `RegraNegocioException` recebe tratamento específico: 400 no cadastro de questão e 422 na geração de prova.
- `RecursoNaoEncontradoException` resulta em 404.
- Não há tratamento global de exceções configurado em `Program.cs`. Exceções não capturadas pelas controllers, como erros internos inesperados, seguem o tratamento padrão do ASP.NET Core.

## 8. Fluxos completos

### 8.1 Cadastro de questão

1. O cliente envia JSON para `POST /questoes`.
2. ASP.NET Core faz o binding para `CriarQuestaoDto`.
3. `QuestoesController.Cadastrar` chama `ServicoCadastroQuestao.Cadastrar`.
4. O serviço converte os DTOs de alternativas para entidades `Alternativa`.
5. O serviço solicita um ID ao repositório de questões.
6. `Questao` valida a questão e copia as alternativas.
7. O repositório em memória guarda a entidade.
8. A controller responde 201 com o ID.

Uma questão inválida não é adicionada ao repositório. Como o ID é obtido antes de construir a entidade, uma falha nas validações de domínio pode consumir um número da sequência, gerando lacunas nos IDs seguintes.

### 8.2 Consulta e listagem de questões

Para consulta individual, a controller chama `ServicoConsultaQuestao.ObterPorId`; o repositório devolve a entidade ou `null`; o serviço converte para `QuestaoDto` ou lança a exceção de recurso não encontrado. Na conversão, as alternativas recebem letras conforme sua ordem e a resposta correta é indicada em `LetraCorreta`.

Na listagem, disciplina é obrigatória. Conteúdo é opcional. A infraestrutura filtra e ordena os resultados; o serviço converte cada entidade para DTO. Uma busca sem resultados é uma consulta válida e retorna 200 com uma lista vazia.

### 8.3 Geração e consulta de prova

1. O cliente envia nome, disciplina, conteúdos e quantidade para `POST /provas`.
2. `ProvasController.Gerar` chama `ServicoGeradorProva.GerarProva`.
3. O serviço valida o pedido e solicita ao repositório as questões correspondentes.
4. Se faltarem questões, o fluxo termina com erro de regra de negócio (422), sem criar prova.
5. O embaralhador permuta as questões; o serviço seleciona a quantidade solicitada.
6. O serviço obtém ID, cria e persiste `Prova`.
7. `MapeadorProva` forma o `ProvaDto` e a controller responde 201.
8. Uma chamada posterior a `GET /provas/{id}` recupera a prova persistida e retorna o mesmo formato geral por 200.

As mesmas questões podem participar de provas diferentes. Não há reserva, remoção ou marcação de questão como já utilizada.

## 9. Decisões técnicas e consequências

### Separação por responsabilidade

Controllers cuidam do protocolo HTTP; serviços coordenam casos de uso; entidades garantem regras centrais; interfaces isolam os serviços dos detalhes concretos; infraestrutura fornece implementações. A divisão reduz o acoplamento entre regras de negócio e tecnologia de armazenamento ou transporte.

### Inversão de dependência nos pontos variáveis

Os serviços conhecem `IRepositorioQuestoes`, `IRepositorioProvas` e `IEmbaralhador`, enquanto as implementações concretas ficam na Infraestrutura e são ligadas no ponto de composição (`Program.cs`). Isso permite trocar armazenamento e estratégia de sorteio sem reescrever a lógica principal dos serviços.

### Entidades imutáveis para o consumidor

As propriedades de dados das entidades são somente leitura e as coleções são copiadas e expostas via `IReadOnlyList`. Isso ajuda a manter invariantes depois que uma entidade válida foi construída. A imutabilidade é superficial: os itens das listas são referências a objetos, embora `Questao` e `Alternativa` também exponham apenas propriedades somente leitura.

### DTOs separados das entidades

Entradas e saídas HTTP não expõem diretamente as entidades. Além de manter o formato da API independente do modelo de domínio, isso permite ocultar a flag de resposta correta no fluxo de prova enquanto ela aparece na consulta de questão.

### Repositórios em memória

Singletons mantêm os dados disponíveis entre requisições durante uma execução do servidor, mas não os gravam em disco ou banco de dados. Reiniciar o processo perde as questões e provas e reinicia as sequências de IDs. As listas e contadores também não implementam sincronização explícita para acesso concorrente.

### Escopos e aleatoriedade

Serviços e embaralhador são Scoped; armazenamento e `Random.Shared` são Singleton. O embaralhador cria uma cópia antes de permutar, evitando reordenar a lista interna do repositório. A aleatoriedade não altera a ordem das alternativas.

### Exceções traduzidas junto aos endpoints

As controllers convertem exceções conhecidas em respostas HTTP específicas, mantendo detalhes de transporte fora do domínio. Como não existe middleware global próprio, essa tradução está repetida por endpoint/controller e erros não previstos não são normalizados por uma política central da aplicação.

## 10. Configuração e execução local

- A API usa `appsettings.json` e `appsettings.Development.json` para níveis de log e hosts permitidos.
- `launchSettings.json` define perfil HTTP em `http://localhost:5161` e perfil HTTPS em `https://localhost:7043`, também disponibilizando HTTP em `http://localhost:5161`.
- O arquivo `GeradorProvas.Apresentacao.http` contém exemplos manuais para cadastrar, consultar, filtrar e gerar provas, além de entradas inválidas para observar respostas de erro.
- O projeto de Apresentação referencia `Microsoft.AspNetCore.OpenApi`, mas a inicialização observada não registra serviços nem endpoints de OpenAPI/Swagger. Portanto, a mera referência ao pacote não significa que uma interface Swagger esteja sendo exposta.
- A solução apresentada contém os quatro projetos de produção e não contém um projeto automatizado de testes. Os exemplos `.http` são requisições manuais, não testes automatizados.

## 11. Limites e pontos importantes para compreensão

1. **Persistência volátil:** repositórios guardam dados somente em memória.
2. **Seleção aleatória de questões:** o sorteio escolhe quais questões entram na prova; as alternativas preservam sua ordem original.
3. **Resposta correta:** disponível na consulta de questão (`QuestaoDto`), omitida no DTO de prova (`ProvaDto` e `QuestaoProvaDto`).
4. **IDs:** as sequências de questão e prova são separadas; cadastro de questão que falha após reservar ID pode deixar lacuna.
5. **Filtros:** disciplina e conteúdo são comparados sem diferenciar maiúsculas/minúsculas, depois de remover espaços externos; não há normalização de acentos.
6. **Conteúdos repetidos:** não fazem a mesma questão aparecer mais de uma vez no conjunto disponível para geração.
7. **Reutilização:** uma questão não é consumida ao entrar em uma prova e pode ser sorteada novamente em outra.
8. **Concorrência:** os repositórios Singleton usam listas e contadores sem controle explícito de concorrência.
9. **Tratamento de falhas:** apenas exceções conhecidas pelos blocos `catch` são transformadas nas respostas HTTP descritas; não há middleware de erro global específico.
10. **Teste e documentação da API:** os exemplos `.http` ajudam na exploração manual, mas não substituem testes automatizados; o pacote OpenAPI não está conectado a endpoints no código de inicialização.
