namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;

public record QuestaoProvaDto(
    int Numero,
    string Enunciado,
    IReadOnlyList<AlternativaDto> Alternativas);