namespace Biblioteca;

partial class BibliotecaForm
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
        btnNuovoAutore = new System.Windows.Forms.Button();
        btnNuovoLibro = new System.Windows.Forms.Button();
        btnCaricaCSV = new System.Windows.Forms.Button();
        btnSalvaCSV = new System.Windows.Forms.Button();
        listViewAutori = new System.Windows.Forms.ListView();
        listViewLibri = new System.Windows.Forms.ListView();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.RowCount = 3;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tableLayoutPanel1.Controls.Add(btnNuovoAutore, 0, 0);
        tableLayoutPanel1.Controls.Add(btnNuovoLibro, 1, 0);
        tableLayoutPanel1.Controls.Add(btnCaricaCSV, 0, 1);
        tableLayoutPanel1.Controls.Add(btnSalvaCSV, 1, 1);
        tableLayoutPanel1.Controls.Add(listViewAutori, 0, 2);
        tableLayoutPanel1.Controls.Add(listViewLibri, 1, 2);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
        tableLayoutPanel1.TabIndex = 0;
        
        btnNuovoAutore.Dock = System.Windows.Forms.DockStyle.Fill;
        btnNuovoAutore.Name = "btnNuovoAutore";
        btnNuovoAutore.Text = "Nuovo Autore";
        btnNuovoAutore.TabIndex = 0;
        btnNuovoAutore.UseVisualStyleBackColor = true;
        btnNuovoAutore.Click += btnNuovoAutore_Click;
        
        btnNuovoLibro.Dock = System.Windows.Forms.DockStyle.Fill;
        btnNuovoLibro.Enabled = false;
        btnNuovoLibro.Name = "btnNuovoLibro";
        btnNuovoLibro.Text = "Nuovo Libro";
        btnNuovoLibro.TabIndex = 1;
        btnNuovoLibro.UseVisualStyleBackColor = true;
        btnNuovoLibro.Click += btnNuovoLibro_Click;
        
        btnCaricaCSV.Dock = System.Windows.Forms.DockStyle.Fill;
        btnCaricaCSV.Name = "btnCaricaCSV";
        btnCaricaCSV.Text = "Carica CSV";
        btnCaricaCSV.TabIndex = 2;
        btnCaricaCSV.UseVisualStyleBackColor = true;
        btnCaricaCSV.Click += btnCaricaCSV_Click;
        
        btnSalvaCSV.Dock = System.Windows.Forms.DockStyle.Fill;
        btnSalvaCSV.Name = "btnSalvaCSV";
        btnSalvaCSV.Text = "Salva CSV";
        btnSalvaCSV.TabIndex = 3;
        btnSalvaCSV.UseVisualStyleBackColor = true;
        btnSalvaCSV.Click += btnSalvaCSV_Click;
        
        listViewAutori.Dock = System.Windows.Forms.DockStyle.Fill;
        listViewAutori.FullRowSelect = true;
        listViewAutori.MultiSelect = false;
        listViewAutori.Name = "listViewAutori";
        listViewAutori.TabIndex = 4;
        listViewAutori.UseCompatibleStateImageBehavior = false;
        listViewAutori.View = System.Windows.Forms.View.Details;
        listViewAutori.Columns.Add("Cognome", 120);
        listViewAutori.Columns.Add("Nome", 100);
        listViewAutori.Columns.Add("Nascita", 100);
        listViewAutori.SelectedIndexChanged += OnSelectAutore;
        
        listViewLibri.Dock = System.Windows.Forms.DockStyle.Fill;
        listViewLibri.FullRowSelect = true;
        listViewLibri.MultiSelect = false;
        listViewLibri.Name = "listViewLibri";
        listViewLibri.TabIndex = 5;
        listViewLibri.UseCompatibleStateImageBehavior = false;
        listViewLibri.View = System.Windows.Forms.View.Details;
        listViewLibri.Columns.Add("Titolo", 220);
        listViewLibri.Columns.Add("Anno", 60);
        listViewLibri.Columns.Add("Pagine", 70);
        
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(tableLayoutPanel1);
        Name = "BibliotecaForm";
        Text = "BibliotecaForm";
        FormClosing += BibliotecaForm_FormClosing;
        tableLayoutPanel1.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Button btnNuovoAutore;
    private System.Windows.Forms.Button btnNuovoLibro;
    private System.Windows.Forms.Button btnCaricaCSV;
    private System.Windows.Forms.Button btnSalvaCSV;
    private System.Windows.Forms.ListView listViewAutori;
    private System.Windows.Forms.ListView listViewLibri;
}