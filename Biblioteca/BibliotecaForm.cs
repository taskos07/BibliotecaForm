namespace Biblioteca;

using models;

public partial class BibliotecaForm : Form
{
    private Biblioteca biblioteca;
    private string percorso = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

    public BibliotecaForm()
    {
        InitializeComponent();

        biblioteca = new Biblioteca("Biblioteca di Taskos");
        if (!biblioteca.CaricaCSV(percorso))
        {
            Autore tolkien = new Autore("Tolkien", "J.R.R.", true, new DateOnly(1892, 1, 3));
            Autore rowling = new Autore("Rowling", "J.K.", false, new DateOnly(1965, 7, 31));
            biblioteca.AggiungiAutore(tolkien);
            biblioteca.AggiungiAutore(rowling);
            new Libro("Il Signore degli Anelli", tolkien, 1954, 1178, 25.50f);
            new Libro("Il ritorno del re", tolkien, 1955, 1300, 17.10f);
            new Libro("Harry Potter e la pietra filosofale", rowling, 1997, 320, 12.90f);
        }

        this.Text = biblioteca.Nome;
        CaricaAutori();
    }

    private void CaricaAutori()
    {
        listViewAutori.Items.Clear();
        foreach (Autore a in biblioteca.ElencoAutori)
        {
            ListViewItem item = new ListViewItem(a.DatiCSV[0]);
            item.SubItems.Add(a.DatiCSV[1]);
            item.SubItems.Add(a.DataDiNascita.ToString("dd/MM/yyyy"));
            item.Tag = a;
            listViewAutori.Items.Add(item);
        }
    }

    private void OnSelectAutore(object sender, EventArgs e)
    {
        listViewLibri.Items.Clear();
        if (listViewAutori.SelectedItems.Count == 0)
        {
            btnNuovoLibro.Enabled = false;
            return;
        }

        Autore autore = (Autore)listViewAutori.SelectedItems[0].Tag;
        btnNuovoLibro.Enabled = true;

        foreach (Libro l in autore.LibriPubblicati)
        {
            ListViewItem item = new ListViewItem(l.Titolo);
            item.SubItems.Add(l.Anno.ToString());
            item.SubItems.Add(l.GetPagine().ToString());
            item.Tag = l;
            listViewLibri.Items.Add(item);
        }
    }

    private void btnNuovoAutore_Click(object sender, EventArgs e)
    {
        AutoreForm form = new AutoreForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            biblioteca.AggiungiAutore(form.NuovoAutore);
            CaricaAutori();
        }
    }

    private void btnNuovoLibro_Click(object sender, EventArgs e)
    {
        if (listViewAutori.SelectedItems.Count == 0) return;
        Autore autore = (Autore)listViewAutori.SelectedItems[0].Tag;

        LibroForm form = new LibroForm(autore);
        if (form.ShowDialog() == DialogResult.OK)
            OnSelectAutore(sender, e);
    }

    private void btnCaricaCSV_Click(object sender, EventArgs e)
    {
        biblioteca = new Biblioteca(biblioteca.Nome);
        if (biblioteca.CaricaCSV(percorso))
        {
            CaricaAutori();
            MessageBox.Show("CSV caricati!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("CSV non trovati!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnSalvaCSV_Click(object sender, EventArgs e)
    {
        if (biblioteca.SalvaCSV(percorso))
            MessageBox.Show("CSV salvati!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show("Errore nel salvataggio!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void BibliotecaForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        biblioteca.SalvaCSV(percorso);
    }
}