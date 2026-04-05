public class Libro
{
    private string titolo;
    private Autore autore;
    private int anno;
    private int pagine;
    private float prezzo;

    public Libro() : this("Senza titolo", null, 0, 0, 0f) { }

    public Libro(string titolo, Autore autore, int anno, int pagine, float prezzo)
    {
        this.titolo = titolo;
        this.autore = autore;
        this.anno = anno;
        this.pagine = pagine;
        this.prezzo = prezzo;

        if (autore != null)
            autore.Aggiungi(this);
    }

    public override string ToString()
    {
        return $"'{this.titolo}' del {this.anno} di {this.autore}";
    }

    public string Titolo
    {
        get => this.titolo;
        set => this.titolo = (!string.IsNullOrEmpty(value)) ? value : "Senza titolo";
    }

    public int Anno
    {
        get => this.anno;
        set => this.anno = value;
    }

    public int GetPagine() => this.pagine;
    public int GetAnno() => this.anno;
    
    public string[] DatiCSV
    {
        get => new string[]
        {
            this.titolo,
            this.autore?.NomeCompleto ?? "",
            this.anno.ToString(),
            this.pagine.ToString()
        };
    }
}