using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Dtos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Excecoes;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Servicos;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao.Controllers;

[ApiController]
[Route("questoes")]
public class QuestoesController : ControllerBase
{
    private readonly ServicoCadastroQuestao _servicoCadastro;
    private readonly ServicoConsultaQuestao _servicoConsulta;

    public QuestoesController(
        ServicoCadastroQuestao servicoCadastro,
        ServicoConsultaQuestao servicoConsulta)
    {
        _servicoCadastro = servicoCadastro;
        _servicoConsulta = servicoConsulta;
    }

    [HttpPost]
    public IActionResult Cadastrar([FromBody] CriarQuestaoDto dto)
    {
        try
        {
            var id = _servicoCadastro.Cadastrar(dto);

            return CreatedAtAction(
                nameof(Obter),
                new { id },
                new { id });
        }
        catch (ArgumentException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados inválidos para cadastrar a questão.",
                detail: excecao.Message);
        }
        catch (RegraNegocioException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados inválidos para cadastrar a questão.",
                detail: excecao.Message);
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<QuestaoDto> Obter([FromRoute] int id)
    {
        try
        {
            var questao = _servicoConsulta.ObterPorId(id);

            return Ok(questao);
        }
        catch (RecursoNaoEncontradoException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Questão não encontrada.",
                detail: excecao.Message);
        }
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<QuestaoDto>> Listar(
        [FromQuery] string disciplina,
        [FromQuery] string? conteudo = null)
    {
        try
        {
            var questoes = _servicoConsulta.Listar(disciplina, conteudo);

            return Ok(questoes);
        }
        catch (ArgumentException excecao)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Filtro de consulta inválido.",
                detail: excecao.Message);
        }
    }
}