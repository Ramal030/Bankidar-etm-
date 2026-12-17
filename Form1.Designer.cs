using System.Drawing;
using System.Windows.Forms;

namespace BankIdareetme
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblBasliq = new Label();
            this.lblAltBasliq = new Label();

            this.pnlStatMusteri = new Panel();
            this.lblStatMusteriTitle = new Label();
            this.lblMusteriSay = new Label();

            this.pnlStatAktiv = new Panel();
            this.lblStatAktivTitle = new Label();
            this.lblAktivHesabSay = new Label();

            this.pnlStatBalans = new Panel();
            this.lblStatBalansTitle = new Label();
            this.lblUmumiBalans = new Label();

            this.pnlStatEmeliyyat = new Panel();
            this.lblStatEmeliyyatTitle = new Label();
            this.lblEmeliyyatSay = new Label();

            this.gbYeniHesab = new GroupBox();
            this.lblAdSoyad = new Label();
            this.txtAdSoyad = new TextBox();
            this.lblTelefon = new Label();
            this.txtTelefon = new TextBox();
            this.lblFin = new Label();
            this.txtFin = new TextBox();
            this.lblHesabNovu = new Label();
            this.cmbHesabNovu = new ComboBox();
            this.lblIlkinBalans = new Label();
            this.txtIlkinBalans = new TextBox();
            this.btnHesabAc = new Button();
            this.btnTemizle = new Button();

            this.gbEmeliyyat = new GroupBox();
            this.lblEmeliyyatNovu = new Label();
            this.cmbEmeliyyat = new ComboBox();
            this.lblMebleg = new Label();
            this.txtMebleg = new TextBox();
            this.lblHedefHesab = new Label();
            this.txtHedefHesab = new TextBox();
            this.btnEmeliyyat = new Button();

            this.pnlSag = new Panel();
            this.txtAxtar = new TextBox();
            this.btnAxtar = new Button();
            this.btnHamisi = new Button();
            this.lblHesablarBasliq = new Label();
            this.dgvHesablar = new DataGridView();
            this.btnStatusDeyis = new Button();
            this.btnSil = new Button();
            this.lblTarixceBasliq = new Label();
            this.dgvTarixce = new DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlStatMusteri.SuspendLayout();
            this.pnlStatAktiv.SuspendLayout();
            this.pnlStatBalans.SuspendLayout();
            this.pnlStatEmeliyyat.SuspendLayout();
            this.gbYeniHesab.SuspendLayout();
            this.gbEmeliyyat.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesablar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarixce)).BeginInit();
            this.SuspendLayout();

            // Header
            this.pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(1060, 52);
            this.pnlHeader.Controls.Add(this.lblBasliq);
            this.pnlHeader.Controls.Add(this.lblAltBasliq);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Color.White;
            this.lblBasliq.Location = new Point(18, 12);
            this.lblBasliq.Text = "BANK İDARƏETMƏ SİSTEMİ";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = Color.LightSteelBlue;
            this.lblAltBasliq.Location = new Point(805, 17);
            this.lblAltBasliq.Text = "Müştəri və Hesab Əməliyyatları Paneli";

            // Statistika kartları
            StatKartAyarla(this.pnlStatMusteri, this.lblStatMusteriTitle, this.lblMusteriSay, 18, "Ümumi Hesablar", Color.FromArgb(37, 99, 235));
            StatKartAyarla(this.pnlStatAktiv, this.lblStatAktivTitle, this.lblAktivHesabSay, 278, "Aktiv Hesablar", Color.FromArgb(22, 163, 74));
            StatKartAyarla(this.pnlStatBalans, this.lblStatBalansTitle, this.lblUmumiBalans, 538, "Ümumi Balans", Color.FromArgb(217, 119, 6));
            StatKartAyarla(this.pnlStatEmeliyyat, this.lblStatEmeliyyatTitle, this.lblEmeliyyatSay, 798, "Əməliyyat Sayı", Color.FromArgb(124, 58, 237));

            // Sol üst: Yeni Hesab Açılışı
            this.gbYeniHesab.BackColor = Color.White;
            this.gbYeniHesab.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.gbYeniHesab.Location = new Point(18, 138);
            this.gbYeniHesab.Size = new Size(320, 235);
            this.gbYeniHesab.Text = "Yeni Müştəri və Hesab Açılışı";

            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblAdSoyad.Location = new Point(12, 22);
            this.lblAdSoyad.Text = "Müştərinin Adı və Soyadı *";

            this.txtAdSoyad.Font = new Font("Segoe UI", 9F);
            this.txtAdSoyad.Location = new Point(12, 40);
            this.txtAdSoyad.Size = new Size(294, 23);

            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblTelefon.Location = new Point(12, 70);
            this.lblTelefon.Text = "Telefon *";

            this.txtTelefon.Font = new Font("Segoe UI", 9F);
            this.txtTelefon.Location = new Point(12, 88);
            this.txtTelefon.Size = new Size(155, 23);

            this.lblFin.AutoSize = true;
            this.lblFin.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblFin.Location = new Point(178, 70);
            this.lblFin.Text = "Ş/V FİN *";

            this.txtFin.Font = new Font("Segoe UI", 9F);
            this.txtFin.Location = new Point(178, 88);
            this.txtFin.MaxLength = 7;
            this.txtFin.Size = new Size(128, 23);

            this.lblHesabNovu.AutoSize = true;
            this.lblHesabNovu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblHesabNovu.Location = new Point(12, 118);
            this.lblHesabNovu.Text = "Hesab Növü *";

            this.cmbHesabNovu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHesabNovu.Font = new Font("Segoe UI", 9F);
            this.cmbHesabNovu.Location = new Point(12, 136);
            this.cmbHesabNovu.Size = new Size(155, 23);

            this.lblIlkinBalans.AutoSize = true;
            this.lblIlkinBalans.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblIlkinBalans.Location = new Point(178, 118);
            this.lblIlkinBalans.Text = "İlkin Balans (₼) *";

            this.txtIlkinBalans.Font = new Font("Segoe UI", 9F);
            this.txtIlkinBalans.Location = new Point(178, 136);
            this.txtIlkinBalans.Size = new Size(128, 23);

            this.btnHesabAc.BackColor = Color.FromArgb(37, 99, 235);
            this.btnHesabAc.FlatStyle = FlatStyle.Flat;
            this.btnHesabAc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnHesabAc.ForeColor = Color.White;
            this.btnHesabAc.Location = new Point(12, 180);
            this.btnHesabAc.Size = new Size(194, 34);
            this.btnHesabAc.Text = "Hesab Aç";
            this.btnHesabAc.Click += new System.EventHandler(this.btnHesabAc_Click);

            this.btnTemizle.BackColor = Color.FromArgb(226, 232, 240);
            this.btnTemizle.FlatStyle = FlatStyle.Flat;
            this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTemizle.ForeColor = Color.FromArgb(51, 65, 85);
            this.btnTemizle.Location = new Point(214, 180);
            this.btnTemizle.Size = new Size(92, 34);
            this.btnTemizle.Text = "Təmizlə";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.gbYeniHesab.Controls.AddRange(new Control[] {
                this.lblAdSoyad, this.txtAdSoyad,
                this.lblTelefon, this.txtTelefon,
                this.lblFin, this.txtFin,
                this.lblHesabNovu, this.cmbHesabNovu,
                this.lblIlkinBalans, this.txtIlkinBalans,
                this.btnHesabAc, this.btnTemizle
            });

            // Sol alt: Pul Əməliyyatları
            this.gbEmeliyyat.BackColor = Color.White;
            this.gbEmeliyyat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.gbEmeliyyat.Location = new Point(18, 385);
            this.gbEmeliyyat.Size = new Size(320, 182);
            this.gbEmeliyyat.Text = "Pul Əməliyyatı (Seçilmiş Hesab)";

            this.lblEmeliyyatNovu.AutoSize = true;
            this.lblEmeliyyatNovu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblEmeliyyatNovu.Location = new Point(12, 22);
            this.lblEmeliyyatNovu.Text = "Əməliyyat Növü";

            this.cmbEmeliyyat.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmeliyyat.Font = new Font("Segoe UI", 9F);
            this.cmbEmeliyyat.Location = new Point(12, 40);
            this.cmbEmeliyyat.Size = new Size(162, 23);
            this.cmbEmeliyyat.SelectedIndexChanged += new System.EventHandler(this.cmbEmeliyyat_SelectedIndexChanged);

            this.lblMebleg.AutoSize = true;
            this.lblMebleg.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblMebleg.Location = new Point(184, 22);
            this.lblMebleg.Text = "Məbləğ (₼)";

            this.txtMebleg.Font = new Font("Segoe UI", 9F);
            this.txtMebleg.Location = new Point(184, 40);
            this.txtMebleg.Size = new Size(122, 23);

            this.lblHedefHesab.AutoSize = true;
            this.lblHedefHesab.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblHedefHesab.Location = new Point(12, 72);
            this.lblHedefHesab.Text = "Hədəf Hesab № (Yalnız köçürmə üçün)";

            this.txtHedefHesab.Enabled = false;
            this.txtHedefHesab.Font = new Font("Segoe UI", 9F);
            this.txtHedefHesab.Location = new Point(12, 90);
            this.txtHedefHesab.Size = new Size(294, 23);

            this.btnEmeliyyat.BackColor = Color.FromArgb(22, 163, 74);
            this.btnEmeliyyat.FlatStyle = FlatStyle.Flat;
            this.btnEmeliyyat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnEmeliyyat.ForeColor = Color.White;
            this.btnEmeliyyat.Location = new Point(12, 128);
            this.btnEmeliyyat.Size = new Size(294, 36);
            this.btnEmeliyyat.Text = "Əməliyyatı İcra Et";
            this.btnEmeliyyat.Click += new System.EventHandler(this.btnEmeliyyat_Click);

            this.gbEmeliyyat.Controls.AddRange(new Control[] {
                this.lblEmeliyyatNovu, this.cmbEmeliyyat,
                this.lblMebleg, this.txtMebleg,
                this.lblHedefHesab, this.txtHedefHesab,
                this.btnEmeliyyat
            });

            // Sağ panel: Hesablar Cədvəli və Əməliyyat Tarixçəsi
            this.pnlSag.BackColor = Color.White;
            this.pnlSag.Location = new Point(354, 138);
            this.pnlSag.Size = new Size(688, 429);

            this.txtAxtar.Font = new Font("Segoe UI", 9F);
            this.txtAxtar.Location = new Point(12, 12);
            this.txtAxtar.Size = new Size(260, 23);

            this.btnAxtar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnAxtar.FlatStyle = FlatStyle.Flat;
            this.btnAxtar.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnAxtar.ForeColor = Color.White;
            this.btnAxtar.Location = new Point(280, 10);
            this.btnAxtar.Size = new Size(80, 27);
            this.btnAxtar.Text = "Axtar";
            this.btnAxtar.Click += new System.EventHandler(this.btnAxtar_Click);

            this.btnHamisi.BackColor = Color.FromArgb(226, 232, 240);
            this.btnHamisi.FlatStyle = FlatStyle.Flat;
            this.btnHamisi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnHamisi.Location = new Point(368, 10);
            this.btnHamisi.Size = new Size(80, 27);
            this.btnHamisi.Text = "Hamısı";
            this.btnHamisi.Click += new System.EventHandler(this.btnHamisi_Click);

            this.lblHesablarBasliq.AutoSize = true;
            this.lblHesablarBasliq.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblHesablarBasliq.Location = new Point(12, 46);
            this.lblHesablarBasliq.Text = "Müştəri Hesabları";

            this.dgvHesablar.AllowUserToAddRows = false;
            this.dgvHesablar.AllowUserToDeleteRows = false;
            this.dgvHesablar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHesablar.BackgroundColor = Color.White;
            this.dgvHesablar.Location = new Point(12, 66);
            this.dgvHesablar.MultiSelect = false;
            this.dgvHesablar.ReadOnly = true;
            this.dgvHesablar.RowHeadersVisible = false;
            this.dgvHesablar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHesablar.Size = new Size(664, 162);

            this.btnStatusDeyis.BackColor = Color.FromArgb(245, 158, 11);
            this.btnStatusDeyis.FlatStyle = FlatStyle.Flat;
            this.btnStatusDeyis.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnStatusDeyis.ForeColor = Color.White;
            this.btnStatusDeyis.Location = new Point(12, 234);
            this.btnStatusDeyis.Size = new Size(175, 30);
            this.btnStatusDeyis.Text = "Blokla / Aktiv Et";
            this.btnStatusDeyis.Click += new System.EventHandler(this.btnStatusDeyis_Click);

            this.btnSil.BackColor = Color.FromArgb(239, 68, 68);
            this.btnSil.FlatStyle = FlatStyle.Flat;
            this.btnSil.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnSil.ForeColor = Color.White;
            this.btnSil.Location = new Point(196, 234);
            this.btnSil.Size = new Size(130, 30);
            this.btnSil.Text = "Hesabı Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.lblTarixceBasliq.AutoSize = true;
            this.lblTarixceBasliq.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTarixceBasliq.Location = new Point(12, 272);
            this.lblTarixceBasliq.Text = "Son Əməliyyatlar Tarixçəsi";

            this.dgvTarixce.AllowUserToAddRows = false;
            this.dgvTarixce.AllowUserToDeleteRows = false;
            this.dgvTarixce.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTarixce.BackgroundColor = Color.White;
            this.dgvTarixce.Location = new Point(12, 292);
            this.dgvTarixce.MultiSelect = false;
            this.dgvTarixce.ReadOnly = true;
            this.dgvTarixce.RowHeadersVisible = false;
            this.dgvTarixce.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTarixce.Size = new Size(664, 124);

            this.pnlSag.Controls.AddRange(new Control[] {
                this.txtAxtar, this.btnAxtar, this.btnHamisi,
                this.lblHesablarBasliq, this.dgvHesablar,
                this.btnStatusDeyis, this.btnSil,
                this.lblTarixceBasliq, this.dgvTarixce
            });

            // Form1
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(1060, 585);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Bank İdarəetmə Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.Controls.AddRange(new Control[] {
                this.pnlHeader,
                this.pnlStatMusteri, this.pnlStatAktiv, this.pnlStatBalans, this.pnlStatEmeliyyat,
                this.gbYeniHesab, this.gbEmeliyyat, this.pnlSag
            });

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatMusteri.ResumeLayout(false);
            this.pnlStatAktiv.ResumeLayout(false);
            this.pnlStatBalans.ResumeLayout(false);
            this.pnlStatEmeliyyat.ResumeLayout(false);
            this.gbYeniHesab.ResumeLayout(false);
            this.gbYeniHesab.PerformLayout();
            this.gbEmeliyyat.ResumeLayout(false);
            this.gbEmeliyyat.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesablar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarixce)).EndInit();
            this.ResumeLayout(false);
        }

        private void StatKartAyarla(Panel pnl, Label lblBasliq, Label lblDeyer, int x, string basliq, Color reng)
        {
            pnl.BackColor = Color.White;
            pnl.Location = new Point(x, 62);
            pnl.Size = new Size(242, 64);

            Panel xett = new Panel();
            xett.BackColor = reng;
            xett.Dock = DockStyle.Left;
            xett.Width = 5;

            lblBasliq.AutoSize = true;
            lblBasliq.Font = new Font("Segoe UI", 9F);
            lblBasliq.ForeColor = Color.FromArgb(100, 116, 139);
            lblBasliq.Location = new Point(14, 9);
            lblBasliq.Text = basliq;

            lblDeyer.AutoSize = true;
            lblDeyer.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblDeyer.ForeColor = Color.FromArgb(15, 23, 42);
            lblDeyer.Location = new Point(14, 28);
            lblDeyer.Text = "0";

            pnl.Controls.Add(lblBasliq);
            pnl.Controls.Add(lblDeyer);
            pnl.Controls.Add(xett);
        }

        private Panel pnlHeader, pnlStatMusteri, pnlStatAktiv, pnlStatBalans, pnlStatEmeliyyat, pnlSag;
        private Label lblBasliq, lblAltBasliq;
        private Label lblStatMusteriTitle, lblMusteriSay, lblStatAktivTitle, lblAktivHesabSay;
        private Label lblStatBalansTitle, lblUmumiBalans, lblStatEmeliyyatTitle, lblEmeliyyatSay;
        private GroupBox gbYeniHesab, gbEmeliyyat;
        private Label lblAdSoyad, lblTelefon, lblFin, lblHesabNovu, lblIlkinBalans;
        private Label lblEmeliyyatNovu, lblMebleg, lblHedefHesab, lblHesablarBasliq, lblTarixceBasliq;
        private TextBox txtAdSoyad, txtTelefon, txtFin, txtIlkinBalans, txtMebleg, txtHedefHesab, txtAxtar;
        private ComboBox cmbHesabNovu, cmbEmeliyyat;
        private Button btnHesabAc, btnTemizle, btnEmeliyyat, btnAxtar, btnHamisi, btnStatusDeyis, btnSil;
        private DataGridView dgvHesablar, dgvTarixce;
    }
}
