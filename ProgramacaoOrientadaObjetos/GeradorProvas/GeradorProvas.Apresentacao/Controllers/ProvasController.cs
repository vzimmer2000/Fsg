using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Excecoes;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao.Controllers;

[ApiController]
[Route("provas")]
public class ProvasController : ControllerBase
{
    private readonly ServicoGeradorProva _servicoGerador;
    private readonly ServicoConsultaProva _servicoConsulta;

    public ProvasController(
        ServicoGeradorProva servicoGerador,
        ServicoConsultaProva servicoConsulta)
    {
        _servicoGerador = servicoGerador;
        _servicoConsulta = servicoConsulta;
    }

    [HttpPost]
    public ActionResult<ProvaDto> Gerar(
        [FromBody] GerarProvaDto dto)
    {
        try
        {
            var prova = _servicoGerador.GerarProva(dto);

            return CreatedAtAction(
                nameof(Obter),
                new { id = prova.Id },
                prova);
        }
        catch (ArgumentException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados inválidos para gerar a prova.",
                detail: excecao.Message);
        }
        catch (RegraNegocioException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Não foi possível gerar a prova.",
                detail: excecao.Message);
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<ProvaDto> Obter([FromRoute] int id)
    {
        try
        {
            var prova = _servicoConsulta.ObterPorId(id);

            return Ok(prova);
        }
        catch (RecursoNaoEncontradoException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Prova não encontrada.",
                detail: excecao.Message);
        }
    }
}