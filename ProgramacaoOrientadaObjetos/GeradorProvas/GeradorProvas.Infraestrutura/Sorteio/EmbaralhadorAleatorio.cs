using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao.Interfaces;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura.Sorteio;

public class EmbaralhadorAleatorio : IEmbaralhador
{
    private readonly Random _random;

    public EmbaralhadorAleatorio(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        _random = random;
    }

    public IReadOnlyList<T> Embaralhar<T>(IEnumerable<T> itens)
    {
        ArgumentNullException.ThrowIfNull(itens);

        var lista = new List<T>();

        foreach (var item in itens)
        {
            lista.Add(item);
        }

        for (int i = lista.Count - 1; i > 0; i--)
        {
            int indiceSorteado = _random.Next(i + 1);

            T temporario = lista[i];
            lista[i] = lista[indiceSorteado];
            lista[indiceSorteado] = temporario;
        }

        return lista.AsReadOnly();
    }
}