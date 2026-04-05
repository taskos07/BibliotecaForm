namespace Biblioteca;

partial class AutoreForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        txtCognome = new System.Windows.Forms.TextBox();
        txtNome = new System.Windows.Forms.TextBox();
        pnlGenere = new System.Windows.Forms.Panel();
        rbMaschio = new System.Windows.Forms.RadioButton();
        rbFemmina = new System.Windows.Forms.RadioButton();
        dtpNascita = new System.Windows.Forms.DateTimePicker();
        btnAnnulla = new System.Windows.Forms.Button();
        btnConferma = new System.Windows.Forms.Button();
        tableLayoutPanel1.SuspendLayout();
        pnlGenere.SuspendLayout();
        SuspendLayout();
        
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.RowCount = 5;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Cognome:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
        tableLayoutPanel1.Controls.Add(txtCognome, 1, 0);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Nome:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
        tableLayoutPanel1.Controls.Add(txtNome, 1, 1);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Genere:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 2);
        tableLayoutPanel1.Controls.Add(pnlGenere, 1, 2);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Nascita:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 3);
        tableLayoutPanel1.Controls.Add(dtpNascita, 1, 3);
        tableLayoutPanel1.Controls.Add(btnAnnulla, 0, 4);
        tableLayoutPanel1.Controls.Add(btnConferma, 1, 4);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.TabIndex = 0;
        
        txtCognome.Dock = System.Windows.Forms.DockStyle.Fill;
        txtCognome.Name = "txtCognome";
        txtCognome.TabIndex = 0;
        
        txtNome.Dock = System.Windows.Forms.DockStyle.Fill;
        txtNome.Name = "txtNome";
        txtNome.TabIndex = 1;
        
        pnlGenere.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGenere.Controls.Add(rbMaschio);
        pnlGenere.Controls.Add(rbFemmina);
        pnlGenere.Name = "pnlGenere";
        
        rbMaschio.Text = "M";
        rbMaschio.Checked = true;
        rbMaschio.AutoSize = true;
        rbMaschio.Left = 0;
        rbMaschio.Top = 8;
        rbMaschio.Name = "rbMaschio";
        
        rbFemmina.Text = "F";
        rbFemmina.AutoSize = true;
        rbFemmina.Left = 60;
        rbFemmina.Top = 8;
        rbFemmina.Name = "rbFemmina";
        
        dtpNascita.Dock = System.Windows.Forms.DockStyle.Fill;
        dtpNascita.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpNascita.MaxDate = DateTime.Now;
        dtpNascita.Name = "dtpNascita";
        dtpNascita.TabIndex = 2;
        
        btnAnnulla.Dock = System.Windows.Forms.DockStyle.Fill;
        btnAnnulla.Name = "btnAnnulla";
        btnAnnulla.Text = "Annulla";
        btnAnnulla.TabIndex = 3;
        btnAnnulla.UseVisualStyleBackColor = true;
        btnAnnulla.Click += btnAnnulla_Click;
        
        btnConferma.Dock = System.Windows.Forms.DockStyle.Fill;
        btnConferma.Name = "btnConferma";
        btnConferma.Text = "Conferma";
        btnConferma.TabIndex = 4;
        btnConferma.UseVisualStyleBackColor = true;
        btnConferma.Click += btnConferma_Click;
        
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(350, 220);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "AutoreForm";
        Text = "Nuovo Autore";
        Controls.Add(tableLayoutPanel1);
        tableLayoutPanel1.ResumeLayout(false);
        pnlGenere.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.TextBox txtCognome;
    private System.Windows.Forms.TextBox txtNome;
    private System.Windows.Forms.Panel pnlGenere;
    private System.Windows.Forms.RadioButton rbMaschio;
    private System.Windows.Forms.RadioButton rbFemmina;
    private System.Windows.Forms.DateTimePicker dtpNascita;
    private System.Windows.Forms.Button btnAnnulla;
    private System.Windows.Forms.Button btnConferma;
}