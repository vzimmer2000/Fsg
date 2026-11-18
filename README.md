# Gerador de Provas

## API criada para a conclusão da disciplina de Programação Orientada A Objetos 2, com as funcionalidades:

- Cadastrar questões de múltipla escolha;

- consultar questões;

- gerar provas por disciplina e conteúdos

- consultar provas já geradas.

## Tecnologias

- C# e .NET 10
- ASP.NET Core com controllers
- Armazenamento em memória

## Organização

| Projeto                      | Responsabilidade                            |
| ---------------------------- | ------------------------------------------- |
| GeradorProvas.Dominio        | Entidades e suas regras de validade         |
| GeradorProvas.Aplicacao      | Casos de uso, interfaces, DTOs e mapeamento |
| GeradorProvas.Infraestrutura | Repositórios em memória e embaralhamento    |
| GeradorProvas.Apresentacao   | Controllers e configuração da aplicação     |

# CRIAÇÃO DA ESTRUTURA

### Foram utilizados comandos no powershell no terminal do VS Code

```powershell

mkdir GeradorProvas
cd GeradorProvas

dotnet new sln -n GeradorProvas

dotnet new classlib -n GeradorProvas.Dominio -f net10.0
dotnet new classlib -n GeradorProvas.Aplicacao -f net10.0
dotnet new classlib -n GeradorProvas.Infraestrutura -f net10.0
dotnet new webapi -n GeradorProvas.Apresentacao -f net10.0 --use-controllers

dotnet sln add GeradorProvas.Dominio
dotnet sln add GeradorProvas.Aplicacao
dotnet sln add GeradorProvas.Infraestrutura
dotnet sln add GeradorProvas.Apresentacao
```

### PARA ADICIONAR AS REFERÊNCIAS:

```powershell
dotnet add GeradorProvas.Aplicacao reference GeradorProvas.Dominio

dotnet add GeradorProvas.Infraestrutura reference GeradorProvas.Dominio
dotnet add GeradorProvas.Infraestrutura reference GeradorProvas.Aplicacao

dotnet add GeradorProvas.Apresentacao reference GeradorProvas.Aplicacao
dotnet add GeradorProvas.Apresentacao reference GeradorProvas.Infraestrutura

dotnet build
```

## Como executar

### É necessário ter o SDK do .NET 10 instalado.

Na pasta da solução:

```powershell
dotnet build
dotnet run --project GeradorProvas.Apresentacao
```

Confira no terminal o endereço informado em `Now listening on`.

No ambiente utilizado durante o desenvolvimento:

```text
http://localhost:5161
```

## Endpoints

| Método | Rota                                  | Finalidade                 |
| ------ | ------------------------------------- | -------------------------- |
| POST   | /questoes                             | Cadastrar uma questão      |
| GET    | /questoes/{id}                        | Consultar uma questão      |
| GET    | /questoes?disciplina=...&conteudo=... | Listar questões            |
| POST   | /provas                               | Gerar uma prova            |
| GET    | /provas/{id}                          | Consultar uma prova gerada |

Na listagem de questões, disciplina é obrigatória e conteúdo é opcional.

## Regras principais

- Questões possuem de duas a cinco alternativas.
- Exatamente uma alternativa deve ser correta.
- Disciplina, conteúdo, enunciado e textos das alternativas são obrigatórios.
- A geração exige nome, disciplina, ao menos um conteúdo e quantidade positiva.
- Questões insuficientes para o filtro resultam em HTTP 422.
- As questões selecionadas não se repetem dentro da mesma prova.
- As alternativas mantêm a ordem do cadastro.
- A consulta da prova preserva as questões e a ordem da geração.
- A resposta da prova não inclui a indicação da alternativa correta.

## Como testar

Abra o arquivo:

`GeradorProvas.Apresentacao/GeradorProvas.Apresentacao.http`

No VS Code, utilize a extensão REST Client para enviar as requisições.

1. Inicie a API.
2. Confira a variável `@baseUrl`.
3. Execute os três cadastros iniciais uma vez cada.
4. Ajuste `@questaoId` conforme um ID retornado.
5. Execute as consultas e os filtros.
6. Gere uma prova.
7. Ajuste `@provaId` conforme o ID retornado.
8. Consulte a prova e compare sua ordem com a geração.
9. Execute os cenários inválidos e confira os status esperados.

Os comentários do arquivo indicam resultados esperados.
As verificações são manuais, não testes automatizados.

O cenário de questões insuficientes pressupõe apenas duas questões
de SOLID na disciplina POO II. Repetir os cadastros altera essa condição.

## Respostas HTTP

| Status | Significado                               |
| ------ | ----------------------------------------- |
| 200    | Consulta realizada com sucesso            |
| 201    | Questão cadastrada ou prova gerada        |
| 400    | Dados de entrada inválidos                |
| 404    | Questão ou prova não encontrada           |
| 422    | Questões insuficientes para gerar a prova |

## Armazenamento

Os repositórios são compartilhados entre as requisições por meio
do registro Singleton.

Os dados são perdidos ao encerrar ou reiniciar a aplicação.
Não há banco de dados.

IDs podem apresentar lacunas e não representam a quantidade de registros.
