namespace models
{
    public class Biblioteca
    {
        private string nome;
        private List<Autore> autori;

        public Biblioteca()
        {
            this.nome = "Biblioteca senza nome";
            this.autori = new List<Autore>();
        }

        public Biblioteca(string nome)
        {
            this.nome = nome;
            this.autori = new List<Autore>();
        }

        public override string ToString()
        {
            return $"Biblioteca '{this.nome}' - [Autori: {this.autori.Count} - Libri: {this.ElencoLibri.Length}]";
        }

        public int AggiungiAutore(Autore autore)
        {
            this.autori.Add(autore);
            return this.autori.Count;
        }

        public Autore[] ElencoAutori => this.autori.ToArray();

        public Libro[] ElencoLibri
        {
            get
            {
                List<Libro> tutti = new List<Libro>();
                foreach (Autore a in this.autori)
                    tutti.AddRange(a.LibriPubblicati);
                return tutti.ToArray();
            }
        }

        public int TotalePagine
        {
            get
            {
                int totale = 0;
                foreach (Libro l in this.ElencoLibri)
                    totale += l.GetPagine();
                return totale;
            }
        }

        public Autore[] AutoriInAnno(int anno)
        {
            return this.autori.FindAll(a => a.DataDiNascita.Year == anno).ToArray();
        }

        public Libro[] LibriInAnno(int anno)
        {
            List<Libro> risultato = new List<Libro>();
            foreach (Libro l in this.ElencoLibri)
                if (l.GetAnno() == anno)
                    risultato.Add(l);
            return risultato.ToArray();
        }

        public string Nome => this.nome;

        public List<Autore> RicercaAutore(string nomeCercato)
        {
            return this.autori.FindAll(a => a.NomeCompleto.Contains(nomeCercato, StringComparison.OrdinalIgnoreCase));
        }

        public bool CercaDecennio(List<Libro> l, int annoCercato, out string decennio)
        {
            int inizioDecennio = (annoCercato / 10) * 10;
            decennio = $"{inizioDecennio}-{inizioDecennio + 9}";
            foreach (Libro libro in l)
                if (libro.Anno >= inizioDecennio && libro.Anno <= inizioDecennio + 9)
                    return true;
            return false;
        }

        public bool SalvaCSV(string percorso)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(Path.Combine(percorso, "autori.csv")))
                {
                    sw.WriteLine("cognome;nome;genere;nascita");
                    foreach (Autore a in this.autori)
                        sw.WriteLine(string.Join(";", a.DatiCSV));
                }

                // --- libri.csv ---
                using (StreamWriter sw = new StreamWriter(Path.Combine(percorso, "libri.csv")))
                {
                    sw.WriteLine("titolo;autore;anno;pagine");
                    foreach (Libro l in this.ElencoLibri)
                        sw.WriteLine(string.Join(";", l.DatiCSV));
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CaricaCSV(string percorso)
        {
            string pathAutori = Path.Combine(percorso, "autori.csv");
            string pathLibri = Path.Combine(percorso, "libri.csv");

            if (!File.Exists(pathAutori) || !File.Exists(pathLibri))
                return false;

            try
            {
                using (StreamReader sr = new StreamReader(pathAutori))
                {
                    sr.ReadLine();
                    string riga;
                    while ((riga = sr.ReadLine()) != null)
                    {
                        string[] campi = riga.Split(';');
                        if (campi.Length < 4) continue;

                        string cognome = campi[0];
                        string nome = campi[1];
                        bool maschio = campi[2] == "M";
                        DateOnly nascita = DateOnly.ParseExact(campi[3], "yyyyMMdd");

                        this.autori.Add(new Autore(cognome, nome, maschio, nascita));
                    }
                }

                using (StreamReader sr = new StreamReader(pathLibri))
                {
                    sr.ReadLine();
                    string riga;
                    while ((riga = sr.ReadLine()) != null)
                    {
                        string[] campi = riga.Split(';');
                        if (campi.Length < 4) continue;

                        string titolo = campi[0];
                        string nomeAutore = campi[1];
                        int anno = int.Parse(campi[2]);
                        int pagine = int.Parse(campi[3]);

                        Autore autore = this.autori.Find(a =>
                            a.NomeCompleto.Equals(nomeAutore, StringComparison.OrdinalIgnoreCase));

                        new Libro(titolo, autore, anno, pagine, 0f);
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool OttieniInfoAutore(string nomeCercato, out int nLibri, out string ultimoLibro)
        {
            var risultati = RicercaAutore(nomeCercato);
            if (risultati == null || risultati.Count == 0)
            {
                nLibri = 0;
                ultimoLibro = null;
                return false;
            }

            Autore autore = risultati[0];
            if (autore.LibriPubblicati != null && autore.LibriPubblicati.Count > 0)
            {
                nLibri = autore.LibriPubblicati.Count;
                ultimoLibro = autore.LibriPubblicati.OrderBy(l => l.Anno).Last().Titolo;
            }
            else
            {
                nLibri = 0;
                ultimoLibro = "Nessun libro pubblicato";
            }

            return true;
        }

        public bool VerificaDisponibilita(List<Libro> listaLibri, string titoloCercato, out int posizione,
            out int nCopie)
        {
            posizione = -1;
            nCopie = 0;

            if (listaLibri == null || listaLibri.Count == 0)
                return false;

            int sinistra = 0, destra = listaLibri.Count - 1, indiceTrovato = -1;
            while (sinistra <= destra)
            {
                int centro = (sinistra + destra) / 2;
                int confronto = string.Compare(listaLibri[centro].Titolo, titoloCercato,
                    StringComparison.OrdinalIgnoreCase);

                if (confronto == 0)
                {
                    indiceTrovato = centro;
                    break;
                }

                if (confronto < 0) sinistra = centro + 1;
                else destra = centro - 1;
            }

            if (indiceTrovato == -1) return false;

            posizione = indiceTrovato;
            nCopie = listaLibri.Count(l => l.Titolo.Equals(titoloCercato, StringComparison.OrdinalIgnoreCase));
            return true;
        }

        public bool CercaRangeDecennio(List<Libro> listaLibri, int inizioDecennio, out Libro primo, out Libro ultimo)
        {
            primo = null;
            ultimo = null;

            if (listaLibri == null || listaLibri.Count == 0)
                return false;

            int fineDecennio = inizioDecennio + 9;

            int sinistra = 0, destra = listaLibri.Count - 1, indicePrimo = -1;
            while (sinistra <= destra)
            {
                int centro = (sinistra + destra) / 2;
                if (listaLibri[centro].Anno < inizioDecennio) sinistra = centro + 1;
                else if (listaLibri[centro].Anno > fineDecennio) destra = centro - 1;
                else
                {
                    indicePrimo = centro;
                    destra = centro - 1;
                }
            }

            if (indicePrimo == -1) return false;

            sinistra = indicePrimo;
            destra = listaLibri.Count - 1;
            int indiceUltimo = indicePrimo;
            while (sinistra <= destra)
            {
                int centro = (sinistra + destra) / 2;
                if (listaLibri[centro].Anno > fineDecennio) destra = centro - 1;
                else
                {
                    indiceUltimo = centro;
                    sinistra = centro + 1;
                }
            }

            primo = listaLibri[indicePrimo];
            ultimo = listaLibri[indiceUltimo];
            return true;
        }
    }
}