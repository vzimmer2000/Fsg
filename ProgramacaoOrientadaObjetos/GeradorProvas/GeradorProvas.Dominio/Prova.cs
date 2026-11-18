namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Prova
{
    private readonly List<Questao> _questoes;

    public int Id { get; }
    public string Nome { get; }
    public string Disciplina { get; }
    public IReadOnlyList<Questao> Questoes { get; }

    public Prova(
        int id,
        string nome,
        string disciplina,
        IEnumerable<Questao> questoes)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "O identificador deve ser maior que zero.",
                nameof(id));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException(
                "O nome da prova é obrigatório.",
                nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException(
                "A disciplina é obrigatória.",
                nameof(disciplina));
        }

        if (questoes is null)
        {
            throw new ArgumentException(
                "As questões são obrigatórias.",
                nameof(questoes));
        }

        var listaQuestoes = questoes.ToList();

        if (listaQuestoes.Count == 0)
        {
            throw new ArgumentException(
                "A prova deve conter pelo menos uma questão.",
                nameof(questoes));
        }

        if (listaQuestoes.Any(questao => questao is null))
        {
            throw new ArgumentException(
                "A prova não pode conter questões nulas.",
                nameof(questoes));
        }

        var quantidadeIdsDistintos = listaQuestoes
            .Select(questao => questao.Id)
            .Distinct()
            .Count();

        if (quantidadeIdsDistintos != listaQuestoes.Count)
        {
            throw new ArgumentException(
                "A prova não pode conter questões repetidas.",
                nameof(questoes));
        }

        Id = id;
        Nome = nome.Trim();
        Disciplina = disciplina.Trim();

        _questoes = listaQuestoes;
        Questoes = _questoes.AsReadOnly();
    }
}