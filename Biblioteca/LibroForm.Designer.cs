namespace Biblioteca;

partial class LibroForm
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
        txtTitolo = new System.Windows.Forms.TextBox();
        lblAutoreVal = new System.Windows.Forms.Label();
        nudAnno = new System.Windows.Forms.NumericUpDown();
        nudPagine = new System.Windows.Forms.NumericUpDown();
        nudPrezzo = new System.Windows.Forms.NumericUpDown();
        btnAnnulla = new System.Windows.Forms.Button();
        btnConferma = new System.Windows.Forms.Button();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAnno).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPagine).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPrezzo).BeginInit();
        SuspendLayout();
        
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.RowCount = 6;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Titolo:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
        tableLayoutPanel1.Controls.Add(txtTitolo, 1, 0);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Autore:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
        tableLayoutPanel1.Controls.Add(lblAutoreVal, 1, 1);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Anno:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 2);
        tableLayoutPanel1.Controls.Add(nudAnno, 1, 2);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Pagine:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 3);
        tableLayoutPanel1.Controls.Add(nudPagine, 1, 3);
        tableLayoutPanel1.Controls.Add(new System.Windows.Forms.Label() { Text = "Prezzo:", Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 4);
        tableLayoutPanel1.Controls.Add(nudPrezzo, 1, 4);
        tableLayoutPanel1.Controls.Add(btnAnnulla, 0, 5);
        tableLayoutPanel1.Controls.Add(btnConferma, 1, 5);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.TabIndex = 0;

        txtTitolo.Dock = System.Windows.Forms.DockStyle.Fill;
        txtTitolo.Name = "txtTitolo";
        txtTitolo.TabIndex = 0;
        
        lblAutoreVal.Dock = System.Windows.Forms.DockStyle.Fill;
        lblAutoreVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblAutoreVal.Name = "lblAutoreVal";
        
        nudAnno.Dock = System.Windows.Forms.DockStyle.Fill;
        nudAnno.Minimum = 1000;
        nudAnno.Maximum = DateTime.Now.Year;
        nudAnno.Name = "nudAnno";
        nudAnno.TabIndex = 1;
        
        nudPagine.Dock = System.Windows.Forms.DockStyle.Fill;
        nudPagine.Minimum = 1;
        nudPagine.Maximum = 10000;
        nudPagine.Name = "nudPagine";
        nudPagine.TabIndex = 2;
        
        nudPrezzo.Dock = System.Windows.Forms.DockStyle.Fill;
        nudPrezzo.Minimum = 0;
        nudPrezzo.Maximum = 9999;
        nudPrezzo.DecimalPlaces = 2;
        nudPrezzo.Name = "nudPrezzo";
        nudPrezzo.TabIndex = 3;
        
        btnAnnulla.Dock = System.Windows.Forms.DockStyle.Fill;
        btnAnnulla.Name = "btnAnnulla";
        btnAnnulla.Text = "Annulla";
        btnAnnulla.TabIndex = 4;
        btnAnnulla.UseVisualStyleBackColor = true;
        btnAnnulla.Click += btnAnnulla_Click;
        
        btnConferma.Dock = System.Windows.Forms.DockStyle.Fill;
        btnConferma.Name = "btnConferma";
        btnConferma.Text = "Conferma";
        btnConferma.TabIndex = 5;
        btnConferma.UseVisualStyleBackColor = true;
        btnConferma.Click += btnConferma_Click;
        
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(350, 270);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Name = "LibroForm";
        Text = "Nuovo Libro";
        Controls.Add(tableLayoutPanel1);
        tableLayoutPanel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudAnno).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPagine).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPrezzo).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.TextBox txtTitolo;
    private System.Windows.Forms.Label lblAutoreVal;
    private System.Windows.Forms.NumericUpDown nudAnno;
    private System.Windows.Forms.NumericUpDown nudPagine;
    private System.Windows.Forms.NumericUpDown nudPrezzo;
    private System.Windows.Forms.Button btnAnnulla;
    private System.Windows.Forms.Button btnConferma;
}