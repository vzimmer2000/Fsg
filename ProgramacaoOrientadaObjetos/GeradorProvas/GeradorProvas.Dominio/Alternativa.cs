namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Alternativa
{
    public string Texto { get; }
    public bool Correta { get; }

    public Alternativa(string texto, bool correta)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException(
                "O texto da alternativa não pode estar em branco",
                nameof(texto));
        }

        Texto = texto.Trim();
        Correta = correta;
    }
}