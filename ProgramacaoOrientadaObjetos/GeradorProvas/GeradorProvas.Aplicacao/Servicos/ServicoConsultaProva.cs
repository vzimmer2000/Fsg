using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Excecoes;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Mapeadores;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;

public class ServicoConsultaProva
{
    private readonly IRepositorioProvas _repositorio;

    public ServicoConsultaProva(IRepositorioProvas repositorio)
    {
        ArgumentNullException.ThrowIfNull(repositorio);

        _repositorio = repositorio;
    }

    public ProvaDto ObterPorId(int id)
    {
        var prova = _repositorio.ObterPorId(id);

        if (prova is null)
        {
            throw new RecursoNaoEncontradoException(
                $"Prova com ID {id} não encontrada.");
        }

        return MapeadorProva.ParaDto(prova);
    }
}