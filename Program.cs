using System; // podstawy
using System.Drawing;// 2D
using System.Drawing.Drawing2D;// kolka 
using System.Drawing.Imaging; //pdf
using System.Drawing.Text; 
using System.IO; // open()
using System.Text; // Encoding.GetEncoding("ISO-8859-1").GetBytes(tekst)
using System.Windows.Forms;

namespace GeneratorCV
{
    //opcje koloru
    class KolorOpcja
    {
        public string Nazwa;
        public Color Kolor;
        public KolorOpcja(string Nazwa, int R, int G, int B)
        {
            this.Nazwa = Nazwa;
            Kolor = Color.FromArgb(R, G, B);
        }
        public override string ToString() { return Nazwa; }
    }

    //(Windows Forms)
    class OknoGlowne : Form
    {
        // 210x297 mm, 150 DPI 210/25,4*150 = 1240 297/25,4*150 1754 1cal= 25,4
        const int A4W = 1240;
        const int A4H = 1754;
        readonly KolorOpcja[] Kolory = new KolorOpcja[]
        {
            new KolorOpcja("Granatowy", 30, 58, 95),
            new KolorOpcja("Niebieski", 37, 99, 235),
            new KolorOpcja("Bordowy", 136, 19, 55),
            new KolorOpcja("Zielony", 22, 101, 52),
            new KolorOpcja("Fioletowy", 88, 28, 135),
            new KolorOpcja("Rozowy", 190, 24, 93),
            new KolorOpcja("Turkusowy", 15, 118, 110),
            new KolorOpcja("Szary", 55, 65, 81)
        };
        //WinForms
        TextBox TxtImie, TxtNazwisko, TxtStanowisko, TxtDataUr;
        TextBox TxtEmail, TxtTelefon, TxtMiasto;
        TextBox TxtOpis, TxtDoswiadczenie, TxtWyksztalcenie;
        TextBox TxtUmiejetnosci, TxtJezyki;
        ComboBox CmbSzablon, CmbWzor, CmbKolorGlowny, CmbKolorAkcent;
        PictureBox Podglad;
        public OknoGlowne()
        {
            Text = "Generator CV (C# / Windows Forms)";
            Size = new Size(1020, 825);
            StartPosition = FormStartPosition.CenterScreen; //srodek
            FormBorderStyle = FormBorderStyle.FixedSingle; // cienka ramka 
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9);

            ZbudujInterfejs();
            WstawPrzykladoweDane();
            OdswiezPodglad();
        }

        TextBox DodajPole(string Etykieta, int X, int Y, int W, int H, bool Wieloliniowe)
        {
            Label Lbl = new Label();
            Lbl.Text = Etykieta;
            Lbl.Location = new Point(X, Y);
            Lbl.Size = new Size(W, 18);
            Controls.Add(Lbl);

            TextBox Txt = new TextBox();
            Txt.Location = new Point(X, Y + 18);//nie nachodzi na siebie napisy 
            Txt.Size = new Size(W, H);
            if (Wieloliniowe)
            {
                Txt.Multiline = true;
                Txt.ScrollBars = ScrollBars.Vertical;
                Txt.AcceptsReturn = true;
            }
            //odswieza podglad CV
            Txt.TextChanged += delegate { OdswiezPodglad(); };
            Controls.Add(Txt);
            return Txt;
        }

        // Pomocnicza metoda do dodania listy rozwijanej (ComboBox)
        ComboBox DodajListe(string Etykieta, int X, int Y, int W, object[] Opcje, int Domyslny)
        {
            Label Lbl = new Label();
            Lbl.Text = Etykieta;
            Lbl.Location = new Point(X, Y);
            Lbl.Size = new Size(W, 18); //(ą,ę)
            Controls.Add(Lbl);

            ComboBox Cmb = new ComboBox();
            Cmb.Location = new Point(X, Y + 18);
            Cmb.Size = new Size(W, 24);
            Cmb.DropDownStyle = ComboBoxStyle.DropDownList;//blad -1 wysypal
            Cmb.Items.AddRange(Opcje);
            Cmb.SelectedIndex = Domyslny;
            Cmb.SelectedIndexChanged += delegate { OdswiezPodglad(); };
            Controls.Add(Cmb);
            return Cmb;
        }

        void ZbudujInterfejs()
        {
            int X = 15, Y = 10;
            TxtImie = DodajPole("Imię:", X, Y, 190, 23, false);
            TxtNazwisko = DodajPole("Nazwisko:", X + 200, Y, 190, 23, false);
            Y += 48;
            TxtStanowisko = DodajPole("Stanowisko / Tytuł:", X, Y, 240, 23, false);
            TxtDataUr = DodajPole("Data urodzenia:", X + 250, Y, 140, 23, false);
            Y += 48;
            TxtEmail = DodajPole("Email:", X, Y, 190, 23, false);
            TxtTelefon = DodajPole("Telefon:", X + 200, Y, 190, 23, false);
            Y += 48;
            TxtMiasto = DodajPole("Miasto:", X, Y, 390, 23, false);
            Y += 48;
            TxtOpis = DodajPole("O mnie (krótki opis):", X, Y, 390, 62, true);
            Y += 88;
            TxtDoswiadczenie = DodajPole("Doświadczenie i osiągnięcia:", X, Y, 390, 100, true);
            Y += 126;
            TxtWyksztalcenie = DodajPole("Wykształcenie:", X, Y, 390, 56, true);
            Y += 82;
            TxtUmiejetnosci = DodajPole("Umiejętności:", X, Y, 190, 74, true);
            TxtJezyki = DodajPole("Języki:", X + 200, Y, 190, 74, true);
            Y += 102;
            CmbSzablon = DodajListe("Szablon:", X, Y, 190,
                new string[] { "Klasyczny", "Dwie kolumny", "Nowoczesny" }, 1);
            CmbWzor = DodajListe("Wzór tła:", X + 200, Y, 190,
                new string[] { "Gładki", "Kropki", "Paski", "Kratka" }, 1);
            Y += 48;
            CmbKolorGlowny = DodajListe("Kolor główny:", X, Y, 190, Kolory, 0);
            CmbKolorAkcent = DodajListe("Kolor akcentu:", X + 200, Y, 190, Kolory, 5);
            Y += 54;

            // Przyciski akcji
            Button BtnPng = new Button();
            BtnPng.Text = "Zapisz jako PNG";
            BtnPng.Location = new Point(X, Y);
            BtnPng.Size = new Size(190, 34);
            BtnPng.Click += delegate { ZapiszPlik(false); };
            Controls.Add(BtnPng);

            Button BtnPdf = new Button();
            BtnPdf.Text = "Zapisz jako PDF";
            BtnPdf.Location = new Point(X + 200, Y);
            BtnPdf.Size = new Size(190, 34);
            BtnPdf.Click += delegate { ZapiszPlik(true); };
            Controls.Add(BtnPdf);
            Y += 42;

            Button BtnPrzyklad = new Button();
            BtnPrzyklad.Text = "Wstaw przykładowe dane (Karolina)";
            BtnPrzyklad.Location = new Point(X, Y);
            BtnPrzyklad.Size = new Size(390, 30);
            BtnPrzyklad.Click += delegate { WstawPrzykladoweDane(); };
            Controls.Add(BtnPrzyklad);
            Podglad = new PictureBox();//pa,ietaj 
            Podglad.Location = new Point(425, 12);
            Podglad.Size = new Size(565, 760);
            Podglad.BackColor = Color.FromArgb(215, 220, 228);
            Podglad.BorderStyle = BorderStyle.FixedSingle;
            Podglad.SizeMode = PictureBoxSizeMode.Zoom;//!!!!!!!!!!
            Controls.Add(Podglad);
        }

        // o mnie
        void WstawPrzykladoweDane()
        {
            TxtImie.Text = "Karolina";
            TxtNazwisko.Text = "Liść";
            TxtStanowisko.Text = "Zoolog, opieka nad zwierzętami";
            TxtDataUr.Text = "12.05.2004";
            TxtEmail.Text = "karolinaliść@interia.wp.pl";
            TxtTelefon.Text = "853485218524";
            TxtMiasto.Text = "Kraków";
            TxtOpis.Text =
                "Studentka III semestru zoologii. Jestem doświadczona w zajmowaniu się zwierzętami i bardzo je kocham. " +
                "Lubię pracę w terenie oraz bezpośredni kontakt ze zwierzętami.";
            TxtDoswiadczenie.Text =
                "Schronisko dla zwierząt | Praktykantka\r\n" +
                "- Praktyki w schronisku, codzienna opieka i karmienie zwierząt\r\n\r\n" +
                "Gabinet weterynaryjny | Praktykantka (3 miesiące)\r\n" +
                "- Trzymiesięczne praktyki u weterynarza, pomoc przy opiece nad zwierzętami\r\n" +
                "- Zdobyłam bardzo dużo praktycznej wiedzy i doświadczenia\r\n\r\n" +
                "Studia | Zoologia\r\n" +
                "- III semestr studiów zoologicznych";
            TxtWyksztalcenie.Text =
                "Zoologia – III semestr";
            TxtUmiejetnosci.Text =
                "Opieka nad zwierzętami\r\nDoświadczenie w pracy ze zwierzętami\r\nPomoc w gabinecie weterynaryjnym\r\nOdpowiedzialność i empatia";
            TxtJezyki.Text =
                "Polski - ojczysty\r\nAngielski - C1\r\nHiszpański - podstawowy\r\nChiński - podstawowy";
        }

        void OdswiezPodglad() //Zabezpieczenie (guard clause)
        {
            if (Podglad == null) return;
            Image Stary = Podglad.Image;
            Podglad.Image = WygenerujBitmap();
            if (Stary != null) Stary.Dispose();//wazne zwalniamy paiec 
        }

        Bitmap WygenerujBitmap()
        {
            Bitmap Bmp = new Bitmap(A4W, A4H);
            using (Graphics G = Graphics.FromImage(Bmp))
            {
                G.SmoothingMode = SmoothingMode.AntiAlias;//krawędzie kółka i linii
                G.TextRenderingHint = TextRenderingHint.AntiAlias;//ygładza krawędzie liter
                G.Clear(Color.White);

                Color Glowny = Kolory[CmbKolorGlowny.SelectedIndex].Kolor;
                Color Akcent = Kolory[CmbKolorAkcent.SelectedIndex].Kolor;
                int Wzor = CmbWzor.SelectedIndex;

                if (CmbSzablon.SelectedIndex == 0)
                    RysujKlasyczny(G, Glowny, Akcent, Wzor);
                else if (CmbSzablon.SelectedIndex == 1)
                    RysujDwieKolumny(G, Glowny, Akcent, Wzor);
                else
                    RysujNowoczesny(G, Glowny, Akcent, Wzor);
            }
            return Bmp;
        }

        //kolorowe tlo z wybranym wzorem(0=gladki, 1=kropki, 2=paski, 3=kratka)
        void RysujWzor(Graphics G, RectangleF Obszar, int Wzor, Color Kolor)
        {
            using (SolidBrush Tlo = new SolidBrush(Kolor))
                G.FillRectangle(Tlo, Obszar);

            if (Wzor == 0) return;

            G.SetClip(Obszar);
            Color BialyP = Color.FromArgb(45, 255, 255, 255);//18% widoczności przezroczystość (alpha)
            using (SolidBrush Pedzel = new SolidBrush(BialyP))//figury
            using (Pen Pioro = new Pen(BialyP, 3f))//linie
            {
                if (Wzor == 1) //Kropki
                {
                    for (float Y = Obszar.Y + 12; Y < Obszar.Bottom; Y += 28)//odgory do dolu 
                        for (float X = Obszar.X + 12; X < Obszar.Right; X += 28)//odlewj do prawej
                            G.FillEllipse(Pedzel, X, Y, 8, 8); //srednica 
                }
                else if (Wzor == 2) //paski skosne
                {
                    for (float X = Obszar.X - Obszar.Height; X < Obszar.Right + Obszar.Height; X += 30)//45 stopni
                        G.DrawLine(Pioro, X, Obszar.Y, X + Obszar.Height, Obszar.Bottom);
                }
                else if (Wzor == 3) //kratka
                {
                    Pioro.Width = 1.5f;
                    for (float X = Obszar.X; X < Obszar.Right; X += 32)
                        G.DrawLine(Pioro, X, Obszar.Y, X, Obszar.Bottom);
                    for (float Y = Obszar.Y; Y < Obszar.Bottom; Y += 32)
                        G.DrawLine(Pioro, Obszar.X, Y, Obszar.Right, Y);
                }
            }
            G.ResetClip();
        }

        //naglowekz linia oraz tresc pod nim zwracajac nowa pozycje Y
        float RysujSekcje(Graphics G, string Tytul, string Tresc, Font FNagl, Font FTekst,
                          Color KolNagl, Color KolTekst, float X, float Y, float Szer)
        {
            if (string.IsNullOrWhiteSpace(Tresc)) return Y;

            using (SolidBrush BNagl = new SolidBrush(KolNagl))
            using (SolidBrush BTekst = new SolidBrush(KolTekst))
            using (Pen Linia = new Pen(KolNagl, 3f))
            {
                G.DrawString(Tytul, FNagl, BNagl, X, Y);
                Y += 38;
                G.DrawLine(Linia, X, Y, X + Szer, Y);
                Y += 14;
                RectangleF Prostokat = new RectangleF(X, Y, Szer, 900);
                SizeF Rozmiar = G.MeasureString(Tresc, FTekst, (int)Szer);
                G.DrawString(Tresc, FTekst, BTekst, Prostokat);
                return Y + Rozmiar.Height + 28;
            }
        }
        //musze rozdielic tekst na szablonie zapmnialam  o tytm 
        string PelneImie() { return TxtImie.Text + " " + TxtNazwisko.Text; }

        string TekstKontaktu(string Sep)
        {
            string Wynik = TxtEmail.Text + Sep + TxtTelefon.Text + Sep + TxtMiasto.Text;
            if (!string.IsNullOrWhiteSpace(TxtDataUr.Text))
                Wynik += Sep + "ur. " + TxtDataUr.Text;
            return Wynik;
        }

        //(gorny baner + jedna kolumna) 0
        void RysujKlasyczny(Graphics G, Color Glowny, Color Akcent, int Wzor)
        {
            using (Font FImie = new Font("Segoe UI", 54, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FStan = new Font("Segoe UI", 26, GraphicsUnit.Pixel))
            using (Font FNagl = new Font("Segoe UI", 24, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FTekst = new Font("Segoe UI", 21, GraphicsUnit.Pixel))
            using (SolidBrush BAkcent = new SolidBrush(Akcent))//cienki pionowy pasek maluje kółko pod inicjałamistanowisko w kolorze akcentu
            {
                RysujWzor(G, new RectangleF(0, 0, A4W, 290), Wzor, Glowny); //górny baner i cienki kolorowy pasek
                G.FillRectangle(BAkcent, 0, 290, A4W, 12);

                G.DrawString(PelneImie(), FImie, Brushes.White, 70, 65);//imie i nazwisko
                G.DrawString(TxtStanowisko.Text, FStan, Brushes.White, 72, 145);//Stanowisko / Tytuł
                G.DrawString(TekstKontaktu("   |   "), FTekst, Brushes.White, 72, 210);//

                float X = 70, W = A4W - 140, Y = 345;//lewy margines (70 px) szerokość kolumny zostawia miejsce pod paskiem kończącym się na 302 px 
                Color Ciemny = Color.FromArgb(30, 30, 35);//tekst ktory wpisujemy

                Y = RysujSekcje(G, "O MNIE", TxtOpis.Text, FNagl, FTekst, Glowny, Ciemny, X, Y, W);
                Y = RysujSekcje(G, "DOŚWIADCZENIE I OSIĄGNIĘCIA", TxtDoswiadczenie.Text, FNagl, FTekst, Glowny, Ciemny, X, Y, W);
                Y = RysujSekcje(G, "WYKSZTAŁCENIE", TxtWyksztalcenie.Text, FNagl, FTekst, Glowny, Ciemny, X, Y, W);

                float PolW = (W - 60) / 2;
                RysujSekcje(G, "UMIEJĘTNOŚCI", TxtUmiejetnosci.Text, FNagl, FTekst, Akcent, Ciemny, X, Y, PolW);
                RysujSekcje(G, "JĘZYKI", TxtJezyki.Text, FNagl, FTekst, Akcent, Ciemny, X + PolW + 60, Y, PolW);
            }
        }

        // Dwie kolumny
        void RysujDwieKolumny(Graphics G, Color Glowny, Color Akcent, int Wzor)
        {
            using (Font FImie = new Font("Segoe UI", 46, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FStan = new Font("Segoe UI", 24, GraphicsUnit.Pixel))
            using (Font FNagl = new Font("Segoe UI", 22, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FTekst = new Font("Segoe UI", 20, GraphicsUnit.Pixel))
            using (Font FInic = new Font("Segoe UI", 58, FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush BGlowny = new SolidBrush(Glowny))
            using (SolidBrush BAkcent = new SolidBrush(Akcent))
            {
                float SzerL = 410;//szeroki
                RysujWzor(G, new RectangleF(0, 0, SzerL, A4H), Wzor, Glowny);
                G.FillRectangle(BAkcent, SzerL, 0, 10, A4H);//Cienki pionowy pasek między kolumnami

                //Kolko z inicjalami
                RectangleF Kolo = new RectangleF(125, 65, 160, 160);
                G.FillEllipse(BAkcent, Kolo);
                string Inic = "";
                if (TxtImie.Text.Length > 0) Inic += char.ToUpper(TxtImie.Text[0]);
                if (TxtNazwisko.Text.Length > 0) Inic += char.ToUpper(TxtNazwisko.Text[0]);
                StringFormat Srodek = new StringFormat();
                Srodek.Alignment = StringAlignment.Center;
                Srodek.LineAlignment = StringAlignment.Center;
                G.DrawString(Inic, FInic, Brushes.White, Kolo, Srodek);

                float LX = 40, LW = SzerL - 80, LY = 290;//eby z prawej też zostało 40 px marginesu odejmujemy 40 + 40 = 80 290 nodstep pod kulkiem
                LY = RysujSekcje(G, "KONTAKT", TekstKontaktu("\n"), FNagl, FTekst, Color.White, Color.White, LX, LY, LW);//pierwszy kolor nagłówek i kreska pod nim treść pod kreską
                LY = RysujSekcje(G, "UMIEJĘTNOŚCI", TxtUmiejetnosci.Text, FNagl, FTekst, Color.White, Color.White, LX, LY, LW);
                RysujSekcje(G, "JĘZYKI", TxtJezyki.Text, FNagl, FTekst, Color.White, Color.White, LX, LY, LW);

                float PX = SzerL + 60, PW = A4W - PX - 60, PY = 80;
                Color Ciemny = Color.FromArgb(30, 30, 35);
                G.DrawString(PelneImie(), FImie, BGlowny, PX, PY);
                G.DrawString(TxtStanowisko.Text, FStan, BAkcent, PX, PY + 65);
                PY += 140;

                PY = RysujSekcje(G, "O MNIE", TxtOpis.Text, FNagl, FTekst, Glowny, Ciemny, PX, PY, PW);
                PY = RysujSekcje(G, "DOŚWIADCZENIE I OSIĄGNIĘCIA", TxtDoswiadczenie.Text, FNagl, FTekst, Glowny, Ciemny, PX, PY, PW);
                RysujSekcje(G, "WYKSZTAŁCENIE", TxtWyksztalcenie.Text, FNagl, FTekst, Glowny, Ciemny, PX, PY, PW);
            }
        }

        //Nowoczesny
        void RysujNowoczesny(Graphics G, Color Glowny, Color Akcent, int Wzor)
        {
            using (Font FImie = new Font("Segoe UI", 52, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FStan = new Font("Segoe UI", 25, GraphicsUnit.Pixel))
            using (Font FNagl = new Font("Segoe UI", 23, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font FTekst = new Font("Segoe UI", 20, GraphicsUnit.Pixel))
            using (SolidBrush BTlo = new SolidBrush(Color.FromArgb(245, 247, 250))) //pedzel tlo
            using (Pen Ramka = new Pen(Akcent, 4f))
            {
                RysujWzor(G, new RectangleF(0, 0, A4W, 250), Wzor, Glowny);
                G.FillRectangle(BTlo, 0, 250, A4W, A4H - 250);

                RectangleF Karta = new RectangleF(55, 190, A4W - 110, A4H - 245);
                G.FillRectangle(Brushes.White, Karta);
                G.DrawRectangle(Ramka, Karta.X, Karta.Y, Karta.Width, Karta.Height);

                G.DrawString(PelneImie(), FImie, Brushes.White, 80, 48);
                G.DrawString(TxtStanowisko.Text, FStan, Brushes.White, 82, 122);

                float X = 95, W = A4W - 190, Y = 225;
                Color Ciemny = Color.FromArgb(35, 35, 40);
                using (SolidBrush BAkcent = new SolidBrush(Akcent))
                    G.DrawString(TekstKontaktu("   •   "), FTekst, BAkcent, new RectangleF(X, Y, W, 50));
                Y += 55;

                Y = RysujSekcje(G, "O MNIE", TxtOpis.Text, FNagl, FTekst, Akcent, Ciemny, X, Y, W);

                float SzerL = W * 0.60f, SzerP = W * 0.35f, XP = X + SzerL + W * 0.05f;
                float YL = RysujSekcje(G, "DOŚWIADCZENIE I OSIĄGNIĘCIA", TxtDoswiadczenie.Text, FNagl, FTekst, Glowny, Ciemny, X, Y, SzerL);
                RysujSekcje(G, "WYKSZTAŁCENIE", TxtWyksztalcenie.Text, FNagl, FTekst, Glowny, Ciemny, X, YL, SzerL);

                float YP = RysujSekcje(G, "UMIEJĘTNOŚCI", TxtUmiejetnosci.Text, FNagl, FTekst, Glowny, Ciemny, XP, Y, SzerP);
                RysujSekcje(G, "JĘZYKI", TxtJezyki.Text, FNagl, FTekst, Glowny, Ciemny, XP, YP, SzerP);
            }
        }

        void ZapiszPlik(bool JakoPdf)
        {
            using (SaveFileDialog Dlg = new SaveFileDialog())
            {
                Dlg.Filter = JakoPdf ? "Dokument PDF (*.pdf)|*.pdf" : "Obraz PNG (*.png)|*.png";
                Dlg.FileName = JakoPdf ? "Karolina_Lisc_CV.pdf" : "Karolina_Lisc_CV.png";

                if (Dlg.ShowDialog() != DialogResult.OK) return;//anauluj

                using (Bitmap Bmp = WygenerujBitmap())
                {
                    if (JakoPdf)
                        ZapiszPdf(Dlg.FileName, Bmp);
                    else
                        Bmp.Save(Dlg.FileName, ImageFormat.Png);
                }
                MessageBox.Show("Zapisano plik:\n" + Dlg.FileName, "Sukces",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Tworzy prosty plik PDF 1.4 w formacie A4 (595 x 842 pkt) z osadzonym obrazem JPEG
        void ZapiszPdf(string Sciezka, Bitmap Bmp)
        {
            byte[] Jpg;
            using (MemoryStream Ms = new MemoryStream())
            {
                Bmp.Save(Ms, ImageFormat.Jpeg);
                Jpg = Ms.ToArray();
            }

            using (FileStream Fs = new FileStream(Sciezka, FileMode.Create))//tworzy nowy plik PDF
            {
                //https://stackoverflow.com/questions/76705717/how-to-insert-an-image-into-pdf-source-code
                long[] Offsety = new long[6];
                PiszTekst(Fs, "%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");

                Offsety[1] = Fs.Position;//glowne
                PiszTekst(Fs, "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                Offsety[2] = Fs.Position;//strony
                PiszTekst(Fs, "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

                Offsety[3] = Fs.Position;//opis jednej strony
                PiszTekst(Fs, "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " + //amerykański Letter [0 0 612 792]  A4 [0 0 595 842]
                              "/Resources << /XObject << /Im0 4 0 R >> >> /Contents 5 0 R >>\nendobj\n");

                Offsety[4] = Fs.Position;//obrazem cv
                PiszTekst(Fs, string.Format(
                    "4 0 obj\n<< /Type /XObject /Subtype /Image /Width {0} /Height {1} " +
                    "/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {2} >>\nstream\n",
                    A4W, A4H, Jpg.Length));
                Fs.Write(Jpg, 0, Jpg.Length);
                PiszTekst(Fs, "\nendstream\nendobj\n");

                string Tresc = "q\n595 0 0 842 0 0 cm\n/Im0 Do\nQ\n"; //1 0 0 1 0 0 cm, a u nas jest 595 0 0 842 0 0 cm a4
                Offsety[5] = Fs.Position;//instrukcja 
                PiszTekst(Fs, string.Format("5 0 obj\n<< /Length {0} >>\nstream\n{1}endstream\nendobj\n",
                    Tresc.Length, Tresc));

                long StartXref = Fs.Position;
                PiszTekst(Fs, "xref\n0 6\n0000000000 65535 f \n");
                for (int I = 1; I <= 5; I++)
                    PiszTekst(Fs, Offsety[I].ToString("0000000000") + " 00000 n \n");

                PiszTekst(Fs, string.Format("trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n{0}\n%%EOF\n", StartXref));//oficjalny znacznik końca pliku PDF
            }
        }

        void PiszTekst(Stream S, string Tekst)
        {
            byte[] Bajty = Encoding.GetEncoding("ISO-8859-1").GetBytes(Tekst);//ISO-8859-1, bo każdy znak zajmuje w nim dokładnie 1 bajt
            S.Write(Bajty, 0, Bajty.Length);
        }

        [STAThread]//wymagane w Windows Forms
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new OknoGlowne());
        }
    }
}
