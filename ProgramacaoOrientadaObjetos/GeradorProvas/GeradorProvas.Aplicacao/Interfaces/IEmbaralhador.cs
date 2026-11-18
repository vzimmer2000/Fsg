using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;

public interface IEmbaralhador
{
    IReadOnlyList<T> Embaralhar<T>(IEnumerable<T> itens);
}