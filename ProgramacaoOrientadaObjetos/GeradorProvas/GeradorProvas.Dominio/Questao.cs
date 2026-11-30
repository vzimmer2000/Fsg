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
            throw new RegraNegocioException(
              "O identificador não pode ser menor ou igual a zero!"
            );
        }

        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new RegraNegocioException(
                "A disciplina é obrigatória."
                );

        }

        if (string.IsNullOrWhiteSpace(conteudo))
        {
            throw new RegraNegocioException(
                "O conteúdo é obrigatório."

            );

        }

        if (string.IsNullOrWhiteSpace(enunciado))
        {
            throw new RegraNegocioException(
                "O enunciado é obrigatório."
            );
        }

        if (alternativas is null)
        {
            throw new RegraNegocioException(
                "As alternativas são obrigatórias."
            );

        }

        var listaAlternativas = new List<Alternativa>();

        foreach (var alternativa in alternativas)
        {
            listaAlternativas.Add(alternativa);
        }

        if (listaAlternativas.Count < 2 || listaAlternativas.Count > 5)
        {
            throw new RegraNegocioException(
                "A questão deve ter de 2 a 5 alternativas."
            );
        }

        var quantidadeCorretas = 0;

        foreach (var alternativa in listaAlternativas)
        {
            if (alternativa is null)
            {
                throw new RegraNegocioException(
                    "A questão não pode conter alternativas nulas."
                );
            }

            if (alternativa.Correta)
            {
                quantidadeCorretas++;
            }
        }

        if (quantidadeCorretas != 1)
        {
            throw new RegraNegocioException(
                "A questão deve ter exatamente uma alternativa correta."
            );
        }

        Id = id;
        Disciplina = disciplina.Trim();
        Conteudo = conteudo.Trim();
        Enunciado = enunciado.Trim();

        _alternativas = listaAlternativas;
        Alternativas = _alternativas.AsReadOnly();
    }
}