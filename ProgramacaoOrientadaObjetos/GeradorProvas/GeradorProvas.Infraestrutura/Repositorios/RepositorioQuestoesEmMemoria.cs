

using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Repositorios;

public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = new();
    private readonly object _sincronizacao = new();
    private int _ultimoId;

    public int ObterProximoId()
    {
        lock (_sincronizacao)
        {
            _ultimoId++;

            return _ultimoId;
        }
    }

    public void Adicionar(Questao questao)
    {
        ArgumentNullException.ThrowIfNull(questao);

        lock (_sincronizacao)
        {
            if (_questoes.Any(item => item.Id == questao.Id))
            {
                throw new InvalidOperationException(
                    $"Já existe uma questão com ID {questao.Id}.");
            }

            _questoes.Add(questao);

            _ultimoId = Math.Max(_ultimoId, questao.Id);
        }
    }

    public Questao? ObterPorId(int id)
    {
        lock (_sincronizacao)
        {
            return _questoes.FirstOrDefault(questao => questao.Id == id);
        }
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

        lock (_sincronizacao)
        {
            return _questoes
                .Where(questao => string.Equals(
                    questao.Disciplina,
                    disciplinaFiltro,
                    StringComparison.OrdinalIgnoreCase))
                .Where(questao =>
                    conteudoFiltro is null ||
                    string.Equals(
                        questao.Conteudo,
                        conteudoFiltro,
                        StringComparison.OrdinalIgnoreCase))
                .OrderBy(questao => questao.Id)
                .ToList()
                .AsReadOnly();
        }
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

        if (conteudos.Any(conteudo =>
            string.IsNullOrWhiteSpace(conteudo)))
        {
            throw new ArgumentException(
                "Os conteúdos não podem ser nulos ou vazios.",
                nameof(conteudos));
        }

        var disciplinaFiltro = disciplina.Trim();

        var conteudosFiltro = conteudos
            .Select(conteudo => conteudo.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        lock (_sincronizacao)
        {
            return _questoes
                .Where(questao => string.Equals(
                    questao.Disciplina,
                    disciplinaFiltro,
                    StringComparison.OrdinalIgnoreCase))
                .Where(questao =>
                    conteudosFiltro.Contains(questao.Conteudo))
                .OrderBy(questao => questao.Id)
                .ToList()
                .AsReadOnly();
        }
    }
}
