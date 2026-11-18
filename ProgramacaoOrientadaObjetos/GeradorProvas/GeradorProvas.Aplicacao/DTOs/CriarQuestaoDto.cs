namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;

public record CriarQuestaoDto(

    string Disciplina,
    string Conteudo,
    string Enunciado,

    List<CriarAlternativaDto> Alternativas);