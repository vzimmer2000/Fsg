namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;

public record GerarProvaDto(
    string Nome,
    string Disciplina,
    List<string> Conteudos,
    int NumeroQuestoes);