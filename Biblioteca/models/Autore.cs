using System.Linq;

public class Autore
{
    private string cognome;
    private string nome;
    private bool maschio;
    private DateOnly dataNascita;
    private List<Libro> libri;

    public Autore(string cognome, string nome, bool maschio, DateOnly dataNascita)
    {
        this.cognome = cognome;
        this.nome = nome;
        this.maschio = maschio;
        this.dataNascita = dataNascita;
        this.libri = new List<Libro>();
    }

    public override string ToString() => $"{this.cognome} {this.nome}";

    public string NomeCompleto => $"{this.cognome} {this.nome}";

    public DateOnly DataDiNascita
    {
        get => this.dataNascita;
        set => this.dataNascita = (value > DateOnly.FromDateTime(DateTime.Now))
            ? DateOnly.FromDateTime(DateTime.Now)
            : value;
    }

    public int Aggiungi(Libro libro)
    {
        if (libro != null)
            this.libri.Add(libro);
        return this.libri.Count;
    }

    public List<Libro> LibriPubblicati => this.libri;

    public string[] DatiCSV
    {
        get => new string[]
        {
            this.cognome,
            this.nome,
            this.maschio ? "M" : "F",
            this.dataNascita.ToString("yyyyMMdd")
        };
    }
}