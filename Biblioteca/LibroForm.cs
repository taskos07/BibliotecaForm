namespace Biblioteca;

using models;

public partial class LibroForm : Form
{
    private Autore autore;

    public LibroForm(Autore autore)
    {
        this.autore = autore;
        InitializeComponent();
        lblAutoreVal.Text = autore.NomeCompleto;
        nudAnno.Value = DateTime.Now.Year;
    }

    private void btnConferma_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitolo.Text))
        {
            MessageBox.Show("Inserisci il titolo!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        new Libro(
            txtTitolo.Text.Trim(),
            autore,
            (int)nudAnno.Value,
            (int)nudPagine.Value,
            (float)nudPrezzo.Value
        );

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void btnAnnulla_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}