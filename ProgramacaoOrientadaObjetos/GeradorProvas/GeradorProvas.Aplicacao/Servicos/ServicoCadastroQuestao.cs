using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;

public class ServicoCadastroQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoCadastroQuestao(IRepositorioQuestoes repositorio)
    {
        ArgumentNullException.ThrowIfNull(repositorio);

        _repositorio = repositorio;
    }

    public int Cadastrar(CriarQuestaoDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Alternativas is null)
        {
            throw new ArgumentException(
                "As alternativas são obrigatórias.",
                nameof(dto));
        }

        var alternativas = new List<Alternativa>();

        foreach (var alternativa in dto.Alternativas)
        {
            if (alternativa is null)
            {
                throw new ArgumentException(
                    "A lista não pode conter alternativas nulas.",
                    nameof(dto));
            }

            alternativas.Add(new Alternativa(
                alternativa.Texto,
                alternativa.Correta));
        }

        var id = _repositorio.ObterProximoId();

        var questao = new Questao(
            id,
            dto.Disciplina,
            dto.Conteudo,
            dto.Enunciado,
            alternativas);

        _repositorio.Adicionar(questao);

        return questao.Id;
    }
}