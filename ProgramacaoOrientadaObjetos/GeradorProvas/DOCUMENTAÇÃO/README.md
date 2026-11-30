# PROJETO FINAL P.O.O II - GERADOR DE PROVAS

## PRÉ REQUISITOS

- .NET 10.0.XXX
- extensão REST Client(vs code)

O Projeto foi desenvolvido na IDE VS CODE, usando o Template ASP .NET Web Api, após a criação dos folders adicionadas as referências. Para cada classe, interface e controller foi utilizado o comando .NET NEW file e escolhido o tipo ao criar.

### no projeto constam, as funcionalidades(em ordem):

Cadastrar uma questão, informando: CONTEUDO E DISCIPLINA, e então informar o ENUNCIADO E AS ALTERNATIVAS de 2 A 5.

Antes de Gerar a Prova, é possível listar as questões por disciplina e conteúdo.

Para gerar a prova é necessário informar a Disciplina, o contéudo e o número de questões. Caso haja um número válido de questões disponíveis na memória, a prova é gerada

### ESTRUTURA

## O PROJETO FOI DIVIDIDO EM CAMADAS:

APLICAÇÃO:

Nessa camada estão concentradas os dtos, que são utilizados para transportar

subpastas criadas para organização:

- DTOs
- Interfaces
- Mapeadores
- Servicos

APRESENTAÇÃO:

DOMINIO:
Classes: Alternativa.cs, Prova.cs, Questão.cs e RegraNegocio.Exception

INFRAESTRUTURA:

### CARACTERÍSTICAS
