using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Mapeadores;

public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        var questoesDto = new List<QuestaoProvaDto>();
        var indiceQuestao = 0;

        foreach (var questao in prova.Questoes)
        {
            var alternativasDto = new List<AlternativaDto>();
            var indiceAlternativa = 0;

            foreach (var alternativa in questao.Alternativas)
            {
                alternativasDto.Add(new AlternativaDto(
                    ((char)('A' + indiceAlternativa)).ToString(),
                    alternativa.Texto));
                indiceAlternativa++;
            }

            questoesDto.Add(new QuestaoProvaDto(
                indiceQuestao + 1,
                questao.Enunciado,
                alternativasDto.AsReadOnly()));
            indiceQuestao++;
        }

        return new ProvaDto(
            prova.Id,
            prova.Nome,
            prova.Disciplina,
            questoesDto.AsReadOnly());
    }
}
