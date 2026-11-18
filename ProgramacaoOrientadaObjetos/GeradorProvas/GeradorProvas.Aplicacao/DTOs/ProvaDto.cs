namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;

public record ProvaDto(
    int Id,
    string Nome,
    string Disciplina,
    IReadOnlyList<QuestaoProvaDto> Questoes);