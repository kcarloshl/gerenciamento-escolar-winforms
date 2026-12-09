namespace GerenciamentoEscolar.Models;

/// <summary>Item simples (Id + texto) usado em ComboBox e ListBox.</summary>
public class ItemLista
{
    public int Id { get; }

    public string Texto { get; }

    public ItemLista(int id, string texto)
    {
        Id = id;
        Texto = texto;
    }

    public override string ToString() => Texto;
}
