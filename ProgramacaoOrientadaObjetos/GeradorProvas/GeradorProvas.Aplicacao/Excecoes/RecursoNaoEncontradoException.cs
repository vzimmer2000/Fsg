namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Excecoes;

public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string mensagem)
        : base(mensagem)
    {
    }
}