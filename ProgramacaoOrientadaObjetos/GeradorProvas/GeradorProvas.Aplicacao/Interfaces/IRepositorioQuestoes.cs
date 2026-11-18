using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;

public interface IRepositorioQuestoes
{
    int ObterProximoId();

    void Adicionar(Questao questao);

    Questao? ObterPorId(int id);

    IReadOnlyList<Questao> Listar(
        string disciplina,
        string? conteudo = null);

    IReadOnlyList<Questao> Filtrar
    (
        string disciplina,
        IReadOnlyList<string> conteudos
    );

}