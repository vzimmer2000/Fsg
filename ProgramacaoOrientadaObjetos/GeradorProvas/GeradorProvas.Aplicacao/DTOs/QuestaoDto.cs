namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;

public record QuestaoDto(
    int Id,
    string Disciplina,
    string Conteudo,
    string Enunciado,
    IReadOnlyList<AlternativaDto> Alternativas,
    string LetraCorreta);