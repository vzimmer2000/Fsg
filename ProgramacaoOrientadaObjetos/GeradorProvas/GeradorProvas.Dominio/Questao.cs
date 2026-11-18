namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Questao
{
    private readonly List<Alternativa> _alternativas;

    public int Id { get; }
    public string Disciplina { get; }
    public string Conteudo { get; }
    public string Enunciado { get; }
    public IReadOnlyList<Alternativa> Alternativas { get; }

    public Questao(
        int id,
        string disciplina,
        string conteudo,
        string enunciado,
        IEnumerable<Alternativa> alternativas)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "O identificador não pode ser menor ou igual a zero!",
                nameof(id));
        }

        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(disciplina));
        }

        if (string.IsNullOrWhiteSpace(conteudo))
        {
            throw new ArgumentException(
                "O conteúdo é obrigatório.",
                nameof(conteudo));
        }

        if (string.IsNullOrWhiteSpace(enunciado))
        {
            throw new ArgumentException(
                "O enunciado é obrigatório.",
                nameof(enunciado));
        }

        if (alternativas is null)
        {
            throw new ArgumentException(
                "As alternativas são obrigatórias.",
                nameof(alternativas));
        }

        var listaAlternativas = alternativas.ToList();

        if (listaAlternativas.Count < 2 || listaAlternativas.Count > 5)
        {
            throw new ArgumentException(
                "A questão deve ter de 2 a 5 alternativas.",
                nameof(alternativas));
        }

        if (listaAlternativas.Any(alternativa => alternativa is null))
        {
            throw new ArgumentException(
                "A questão não pode conter alternativas nulas.",
                nameof(alternativas));
        }

        if (listaAlternativas.Count(alternativa => alternativa.Correta) != 1)
        {
            throw new ArgumentException(
                "A questão deve ter exatamente uma alternativa correta.",
                nameof(alternativas));
        }

        Id = id;
        Disciplina = disciplina.Trim();
        Conteudo = conteudo.Trim();
        Enunciado = enunciado.Trim();

        _alternativas = listaAlternativas;
        Alternativas = _alternativas.AsReadOnly();
    }
}