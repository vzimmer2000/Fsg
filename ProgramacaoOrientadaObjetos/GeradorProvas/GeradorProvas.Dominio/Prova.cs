namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

public class Prova
{
    private readonly List<Questao> _questoes;
    public IReadOnlyList<Questao> Questoes { get; }
    public int Id { get; }
    public string Nome { get; }
    public string Disciplina { get; }

    public Prova(int id, string nome, string disciplina, IEnumerable<Questao> questoes)
    {

        if (id <= 0)
        {
            throw new RegraNegocioException(
                          "O identificador deve ser maior que zero."
                          );
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new RegraNegocioException(
                "Nome da prova não pode estar em branco"
                );
        }


        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new RegraNegocioException(
                "A Disciplina deve ser especificada"
                );
        }

        if (questoes == null)
        {
            throw new RegraNegocioException(
                "Questoes são Obrgatórias"
                );
        }

        var listaQuestoes = new List<Questao>();

        foreach (var questao in questoes)
        {
            if (questao is null)
            {
                throw new RegraNegocioException(
                    "A prova não pode conter questões nulas."
                );
            }

            listaQuestoes.Add(questao);
        }

        if (listaQuestoes.Count == 0)
        {
            throw new RegraNegocioException(
                "Nao foram encontradas nenhuma questao"
                );
        }

        Id = id;
        Nome = nome.Trim();
        Disciplina = disciplina.Trim();
        _questoes = listaQuestoes;
        Questoes = _questoes.AsReadOnly();
    }
}