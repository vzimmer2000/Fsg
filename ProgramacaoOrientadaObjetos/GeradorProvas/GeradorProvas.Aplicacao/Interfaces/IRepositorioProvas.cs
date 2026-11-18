using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;

public interface IRepositorioProvas
{
    int ObterProximoId();

    void Adicionar(Prova prova);

    Prova? ObterPorId(int id);
}