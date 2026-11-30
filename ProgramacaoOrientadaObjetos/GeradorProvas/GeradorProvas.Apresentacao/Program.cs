using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Repositorios;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Sorteio;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<
    IRepositorioQuestoes,
    RepositorioQuestoesEmMemoria>();

builder.Services.AddSingleton<
    IRepositorioProvas,
    RepositorioProvasEmMemoria>();

builder.Services.AddSingleton<Random>(Random.Shared);

builder.Services.AddScoped<
    IEmbaralhador,
    EmbaralhadorAleatorio>();

builder.Services.AddScoped<ServicoCadastroQuestao>();
builder.Services.AddScoped<ServicoConsultaQuestao>();
builder.Services.AddScoped<ServicoGeradorProva>();
builder.Services.AddScoped<ServicoConsultaProva>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();