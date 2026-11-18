using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Mapeadores;

public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        var questoesDto = prova.Questoes
            .Select((questao, indiceQuestao) =>
            {
                var alternativasDto = questao.Alternativas
                    .Select((alternativa, indiceAlternativa) =>
                        new AlternativaDto(
                            ((char)('A' + indiceAlternativa)).ToString(),
                            alternativa.Texto))
                    .ToList()
                    .AsReadOnly();

                return new QuestaoProvaDto(
                    indiceQuestao + 1,
                    questao.Enunciado,
                    alternativasDto);
            })
            .ToList()
            .AsReadOnly();

        return new ProvaDto(
            prova.Id,
            prova.Nome,
            prova.Disciplina,
            questoesDto);
    }
}
