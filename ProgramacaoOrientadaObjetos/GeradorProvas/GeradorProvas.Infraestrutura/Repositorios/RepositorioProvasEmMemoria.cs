using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Repositorios;

public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = new();
    private readonly object _sincronizacao = new();
    private int _ultimoId;

    public int ObterProximoId()
    {
        lock (_sincronizacao)
        {
            _ultimoId++;

            return _ultimoId;
        }
    }

    public void Adicionar(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        lock (_sincronizacao)
        {
            if (_provas.Any(item => item.Id == prova.Id))
            {
                throw new InvalidOperationException(
                    $"Já existe uma prova com ID {prova.Id}.");
            }

            _provas.Add(prova);

            _ultimoId = Math.Max(_ultimoId, prova.Id);
        }
    }

    public Prova? ObterPorId(int id)
    {
        lock (_sincronizacao)
        {
            return _provas.FirstOrDefault(prova => prova.Id == id);
        }
    }
}