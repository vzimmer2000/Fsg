using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Mapeadores;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;

public class ServicoGeradorProva
{
    private readonly IRepositorioQuestoes _repositorioQuestoes;
    private readonly IRepositorioProvas _repositorioProvas;
    private readonly IEmbaralhador _embaralhador;

    public ServicoGeradorProva(
        IRepositorioQuestoes repositorioQuestoes,
        IRepositorioProvas repositorioProvas,
        IEmbaralhador embaralhador)
    {
        ArgumentNullException.ThrowIfNull(repositorioQuestoes);
        ArgumentNullException.ThrowIfNull(repositorioProvas);
        ArgumentNullException.ThrowIfNull(embaralhador);

        _repositorioQuestoes = repositorioQuestoes;
        _repositorioProvas = repositorioProvas;
        _embaralhador = embaralhador;
    }

    public ProvaDto GerarProva(GerarProvaDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            throw new ArgumentException(
                "O nome da prova é obrigatório.",
                nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.Disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(dto));
        }

        if (dto.Conteudos is null || dto.Conteudos.Count == 0)
        {
            throw new ArgumentException(
                "Informe pelo menos um conteúdo.",
                nameof(dto));
        }

        foreach (var conteudo in dto.Conteudos)
        {
            if (string.IsNullOrWhiteSpace(conteudo))
            {
                throw new ArgumentException(
                    "Os conteúdos não podem ser nulos ou vazios.",
                    nameof(dto));
            }
        }

        if (dto.NumeroQuestoes <= 0)
        {
            throw new ArgumentException(
                "O número de questões deve ser maior que zero.",
                nameof(dto));
        }

        var questoesDisponiveis = _repositorioQuestoes.Filtrar(
           dto.Disciplina,
           dto.Conteudos);

        if (questoesDisponiveis.Count < dto.NumeroQuestoes)
        {
            throw new RegraNegocioException(
                $"Questões insuficientes para gerar a prova. " +
                $"Solicitadas: {dto.NumeroQuestoes}. " +
                $"Disponíveis: {questoesDisponiveis.Count}.");
        }

        var questoesEmbaralhadas = _embaralhador
            .Embaralhar(questoesDisponiveis);

        var questoesSelecionadas = new List<Questao>(dto.NumeroQuestoes);

        for (var indice = 0; indice < dto.NumeroQuestoes; indice++)
        {
            questoesSelecionadas.Add(questoesEmbaralhadas[indice]);
        }

        var id = _repositorioProvas.ObterProximoId();

        var prova = new Prova(
            id,
            dto.Nome,
            dto.Disciplina,
            questoesSelecionadas);

        _repositorioProvas.Adicionar(prova);

        return MapeadorProva.ParaDto(prova);
    }
}