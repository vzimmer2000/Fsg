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

// Gerador de números aleatórios.
builder.Services.AddSingleton<Random>(Random.Shared);

// Implementação do embaralhamento.
builder.Services.AddScoped<
    IEmbaralhador,
    EmbaralhadorAleatorio>();

// Serviços de aplicação.
builder.Services.AddScoped<ServicoCadastroQuestao>();
builder.Services.AddScoped<ServicoConsultaQuestao>();
builder.Services.AddScoped<ServicoGeradorProva>();
builder.Services.AddScoped<ServicoConsultaProva>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
