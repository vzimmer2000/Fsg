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

        var questoesDto = new List<QuestaoDto>();

        foreach (var questao in questoes)
        {
            questoesDto.Add(ParaDto(questao));
        }

        return questoesDto.AsReadOnly();
    }

    private static QuestaoDto ParaDto(Questao questao)
    {
        var alternativasDto = new List<AlternativaDto>();
        var letraCorreta = string.Empty;
        var indice = 0;

        foreach (var alternativa in questao.Alternativas)
        {
            var letra = ((char)('A' + indice)).ToString();

            alternativasDto.Add(new AlternativaDto(
                letra,
                alternativa.Texto));

            if (alternativa.Correta)
            {
                letraCorreta = letra;
            }

            indice++;
        }

        return new QuestaoDto(
            questao.Id,
            questao.Disciplina,
            questao.Conteudo,
            questao.Enunciado,
            alternativasDto.AsReadOnly(),
            letraCorreta);
    }
}