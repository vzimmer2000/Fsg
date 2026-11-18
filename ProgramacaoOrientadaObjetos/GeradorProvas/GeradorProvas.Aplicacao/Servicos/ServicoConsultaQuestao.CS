using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Excecoes;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;

public class ServicoConsultaQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoConsultaQuestao(IRepositorioQuestoes repositorio)
    {
        ArgumentNullException.ThrowIfNull(repositorio);

        _repositorio = repositorio;
    }

    public QuestaoDto ObterPorId(int id)
    {
        var questao = _repositorio.ObterPorId(id);

        if (questao is null)
        {
            throw new RecursoNaoEncontradoException(
                $"Questão com ID {id} não encontrada.");
        }

        return ParaDto(questao);
    }

    public IReadOnlyList<QuestaoDto> Listar(
        string disciplina,
        string? conteudo = null)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(disciplina));
        }

        var conteudoFiltro = string.IsNullOrWhiteSpace(conteudo)
            ? null
            : conteudo.Trim();

        var questoes = _repositorio.Listar(
            disciplina.Trim(),
            conteudoFiltro);

        return questoes
            .Select(questao => ParaDto(questao))
            .ToList()
            .AsReadOnly();
    }

    private static QuestaoDto ParaDto(Questao questao)
    {
        var alternativasDto = questao.Alternativas
            .Select((alternativa, indice) =>
                new AlternativaDto(
                    ((char)('A' + indice)).ToString(),
                    alternativa.Texto))
            .ToList()
            .AsReadOnly();

        var letraCorreta = questao.Alternativas
            .Select((alternativa, indice) => new
            {
                Letra = ((char)('A' + indice)).ToString(),
                Correta = alternativa.Correta
            })
            .Single(alternativa => alternativa.Correta)
            .Letra;

        return new QuestaoDto(
            questao.Id,
            questao.Disciplina,
            questao.Conteudo,
            questao.Enunciado,
            alternativasDto,
            letraCorreta);
    }
}