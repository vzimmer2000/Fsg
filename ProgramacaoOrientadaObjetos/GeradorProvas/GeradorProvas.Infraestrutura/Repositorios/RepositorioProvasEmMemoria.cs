using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Repositorios;

public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = new();

    private int _ultimoId;

    public int ObterProximoId()
    {
        _ultimoId++;
        return _ultimoId;
    }

    public void Adicionar(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        foreach (var item in _provas)
        {
            if (item.Id == prova.Id)
            {
                throw new InvalidOperationException(
                    $"Já existe uma prova com ID {prova.Id}.");
            }
        }

        _provas.Add(prova);

        _ultimoId = Math.Max(_ultimoId, prova.Id);
    }

    public Prova? ObterPorId(int id)
    {
        foreach (var prova in _provas)
        {
            if (prova.Id == id)
            {
                return prova;
            }
        }

        return null;
    }
}