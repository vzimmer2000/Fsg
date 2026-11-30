using System.Collections.Generic;

using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Repositorios;

public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = new();
    private int _ultimoId;

    public int ObterProximoId()
    {
        _ultimoId++;

        return _ultimoId;
    }

    public void Adicionar(Questao questao)
    {
        ArgumentNullException.ThrowIfNull(questao);

        foreach (var item in _questoes)
        {
            if (item.Id == questao.Id)
            {
                throw new InvalidOperationException(
                    $"Já existe uma questão com ID {questao.Id}.");
            }
        }

        _questoes.Add(questao);

        _ultimoId = Math.Max(_ultimoId, questao.Id);
    }

    public Questao? ObterPorId(int id)
    {
        foreach (var questao in _questoes)
        {
            if (questao.Id == id)
            {
                return questao;
            }
        }

        return null;
    }

    public IReadOnlyList<Questao> Listar(
        string disciplina,
        string? conteudo = null)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(disciplina));
        }

        var disciplinaFiltro = disciplina.Trim();

        var conteudoFiltro = string.IsNullOrWhiteSpace(conteudo)
            ? null
            : conteudo.Trim();

        var resultado = new List<Questao>();

        foreach (var questao in _questoes)
        {
            var disciplinaCorresponde = string.Equals(
                questao.Disciplina,
                disciplinaFiltro,
                StringComparison.OrdinalIgnoreCase);

            var conteudoCorresponde = conteudoFiltro is null ||
                string.Equals(
                    questao.Conteudo,
                    conteudoFiltro,
                    StringComparison.OrdinalIgnoreCase);

            if (disciplinaCorresponde && conteudoCorresponde)
            {
                resultado.Add(questao);
            }
        }

        resultado.Sort((primeira, segunda) => primeira.Id.CompareTo(segunda.Id));

        return resultado.AsReadOnly();
    }

    public IReadOnlyList<Questao> Filtrar(
        string disciplina,
        IReadOnlyList<string> conteudos)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(disciplina));
        }

        ArgumentNullException.ThrowIfNull(conteudos);

        if (conteudos.Count == 0)
        {
            throw new ArgumentException(
                "Informe pelo menos um conteúdo.",
                nameof(conteudos));
        }

        var conteudosFiltro = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var conteudo in conteudos)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
            {
                throw new ArgumentException(
                    "Os conteúdos não podem ser nulos ou vazios.",
                    nameof(conteudos));
            }

            conteudosFiltro.Add(conteudo.Trim());
        }

        var disciplinaFiltro = disciplina.Trim();

        var resultado = new List<Questao>();

        foreach (var questao in _questoes)
        {
            var disciplinaCorresponde = string.Equals(
                questao.Disciplina,
                disciplinaFiltro,
                StringComparison.OrdinalIgnoreCase);

            if (disciplinaCorresponde &&
                conteudosFiltro.Contains(questao.Conteudo))
            {
                resultado.Add(questao);
            }
        }

        resultado.Sort((primeira, segunda) => primeira.Id.CompareTo(segunda.Id));

        return resultado.AsReadOnly();
    }
}
