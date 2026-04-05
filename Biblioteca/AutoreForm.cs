namespace Biblioteca;

using models;

public partial class AutoreForm : Form
{
    public Autore NuovoAutore { get; private set; }

    public AutoreForm()
    {
        InitializeComponent();
    }

    private void btnConferma_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCognome.Text) || string.IsNullOrWhiteSpace(txtNome.Text))
        {
            MessageBox.Show("Inserisci cognome e nome!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NuovoAutore = new Autore(
            txtCognome.Text.Trim(),
            txtNome.Text.Trim(),
            rbMaschio.Checked,
            DateOnly.FromDateTime(dtpNascita.Value)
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