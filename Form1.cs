using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BankIdareetme
{
    public partial class Form1 : Form
    {
        // Bank hesabı məlumatlarını saxlamaq üçün sinif (model)
        public class Hesab
        {
            public string HesabNomresi { get; set; } = string.Empty; // Unikal hesab nömrəsi (məs: AZ1001)
            public string AdSoyad { get; set; } = string.Empty;      // Müştərinin adı və soyadı
            public string Telefon { get; set; } = string.Empty;      // Əlaqə nömrəsi
            public string Fin { get; set; } = string.Empty;          // Şəxsiyyət vəsiqəsinin FİN kodu
            public string Nov { get; set; } = string.Empty;          // Cari, Əmanət və ya Biznes hesabı
            public decimal Balans { get; set; }                      // Hesabdakı cari məbləğ (₼)
            public string Status { get; set; } = "Aktiv";            // "Aktiv" və ya "Bloklanıb"
        }

        // Edilən pul əməliyyatlarının tarixçəsini saxlamaq üçün sinif
        public class Emeliyyat
        {
            public int Id { get; set; }                              // Əməliyyat nömrəsi
            public string Tarix { get; set; } = string.Empty;        // İcra olunma vaxtı
            public string HesabNomresi { get; set; } = string.Empty; // Hansı hesabda edilib
            public string Nov { get; set; } = string.Empty;          // Mədaxil, Məxaric, Köçürmə və s.
            public decimal Mebleg { get; set; }                      // Məbləğ (₼)
            public string Qeyd { get; set; } = string.Empty;         // Qısa izah
        }

        // Hesabların və əməliyyat tarixçəsinin saxlandığı siyahılar (yaddaşda)
        private List<Hesab> hesablar = new List<Hesab>();
        private List<Emeliyyat> tarixce = new List<Emeliyyat>();
        private int novbetiHesabNo = 1001; // Avtomatik artan hesab nömrəsi sayğacı
        private int novbetiEmeliyyatId = 1; // Avtomatik artan əməliyyat ID-si

        public Form1()
        {
            InitializeComponent();
        }

        // Proqram ilk açıldıqda işə düşən metod
        private void Form1_Load(object sender, EventArgs e)
        {
            // Açılan siyahılara hesab və əməliyyat növlərini yükləyir
            cmbHesabNovu.Items.AddRange(new object[] { "Cari Hesab", "Əmanət Hesabı", "Biznes Hesabı" });
            cmbHesabNovu.SelectedIndex = 0;

            cmbEmeliyyat.Items.AddRange(new object[] { "Mədaxil (Pul yatır)", "Məxaric (Pul çıxar)", "Köçürmə" });
            cmbEmeliyyat.SelectedIndex = 0;

            // İlk açılışda boş görünməsin deyə nümunə hesablar əlavə edir
            NumuneMelumatlariYukle();

            // Statistikanı və cədvəlləri yeniləyir
            MelumatlariYenile();
        }

        // Başlanğıc üçün 3 nümunə müştəri hesabı və əməliyyat əlavə edir
        private void NumuneMelumatlariYukle()
        {
            Hesab h1 = new Hesab
            {
                HesabNomresi = "AZ" + novbetiHesabNo++,
                AdSoyad = "Rəşad Əliyev",
                Telefon = "050 412 88 90",
                Fin = "6KL91MN",
                Nov = "Cari Hesab",
                Balans = 1450,
                Status = "Aktiv"
            };
            Hesab h2 = new Hesab
            {
                HesabNomresi = "AZ" + novbetiHesabNo++,
                AdSoyad = "Nigar Həsənova",
                Telefon = "055 789 10 20",
                Fin = "4RT55PQ",
                Nov = "Əmanət Hesabı",
                Balans = 3200,
                Status = "Aktiv"
            };
            Hesab h3 = new Hesab
            {
                HesabNomresi = "AZ" + novbetiHesabNo++,
                AdSoyad = "Elvin Məmmədov",
                Telefon = "070 333 44 55",
                Fin = "2AB77CD",
                Nov = "Biznes Hesabı",
                Balans = 500,
                Status = "Bloklanıb"
            };

            hesablar.AddRange(new[] { h1, h2, h3 });

            TarixceyeElaveEt(h1.HesabNomresi, "Hesab açılışı", 1450, "İlkin balans yatırıldı");
            TarixceyeElaveEt(h2.HesabNomresi, "Hesab açılışı", 3200, "İlkin balans yatırıldı");
            TarixceyeElaveEt(h3.HesabNomresi, "Hesab açılışı", 500, "İlkin balans yatırıldı");
        }

        // Yeni əməliyyatı tarixçə siyahısına əlavə edən köməkçi metod
        private void TarixceyeElaveEt(string hesabNo, string nov, decimal mebleg, string qeyd)
        {
            tarixce.Add(new Emeliyyat
            {
                Id = novbetiEmeliyyatId++,
                Tarix = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                HesabNomresi = hesabNo,
                Nov = nov,
                Mebleg = mebleg,
                Qeyd = qeyd
            });
        }

        // Statistika kartlarını və hər iki cədvəli yeniləyən əsas metod
        private void MelumatlariYenile(string axtarisSozu = "")
        {
            // Yuxarıdakı 4 statistika kartı üçün hesablamalar
            lblMusteriSay.Text = hesablar.Count.ToString();
            lblAktivHesabSay.Text = hesablar.Count(h => h.Status == "Aktiv").ToString();
            lblUmumiBalans.Text = $"{hesablar.Sum(h => h.Balans):N2} ₼";
            lblEmeliyyatSay.Text = tarixce.Count.ToString();

            // Axtarış sözü yazılıbsa ad, hesab nömrəsi və ya FİN-ə görə süzür
            var siyahi = hesablar.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(axtarisSozu))
            {
                string soz = axtarisSozu.Trim().ToLower();
                siyahi = siyahi.Where(h =>
                    h.AdSoyad.ToLower().Contains(soz) ||
                    h.HesabNomresi.ToLower().Contains(soz) ||
                    h.Fin.ToLower().Contains(soz));
            }

            // Müştəri hesabları cədvəlini doldurur
            dgvHesablar.DataSource = null;
            dgvHesablar.DataSource = siyahi.ToList();

            if (dgvHesablar.Columns.Count > 0)
            {
                dgvHesablar.Columns["HesabNomresi"].HeaderText = "Hesab №";
                dgvHesablar.Columns["HesabNomresi"].FillWeight = 80;
                dgvHesablar.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvHesablar.Columns["Telefon"].HeaderText = "Telefon";
                dgvHesablar.Columns["Fin"].HeaderText = "FİN";
                dgvHesablar.Columns["Fin"].FillWeight = 65;
                dgvHesablar.Columns["Nov"].HeaderText = "Növ";
                dgvHesablar.Columns["Balans"].HeaderText = "Balans (₼)";
                dgvHesablar.Columns["Balans"].DefaultCellStyle.Format = "N2";
                dgvHesablar.Columns["Status"].HeaderText = "Status";
                dgvHesablar.Columns["Status"].FillWeight = 70;
            }

            // Əməliyyat tarixçəsi cədvəlini ən sondan əvvələ sıralayır
            dgvTarixce.DataSource = null;
            dgvTarixce.DataSource = tarixce.OrderByDescending(t => t.Id).ToList();

            if (dgvTarixce.Columns.Count > 0)
            {
                dgvTarixce.Columns["Id"].HeaderText = "№";
                dgvTarixce.Columns["Id"].FillWeight = 35;
                dgvTarixce.Columns["Tarix"].HeaderText = "Tarix / Saat";
                dgvTarixce.Columns["HesabNomresi"].HeaderText = "Hesab №";
                dgvTarixce.Columns["HesabNomresi"].FillWeight = 75;
                dgvTarixce.Columns["Nov"].HeaderText = "Əməliyyat";
                dgvTarixce.Columns["Mebleg"].HeaderText = "Məbləğ (₼)";
                dgvTarixce.Columns["Mebleg"].DefaultCellStyle.Format = "N2";
                dgvTarixce.Columns["Qeyd"].HeaderText = "Qeyd";
                dgvTarixce.Columns["Qeyd"].FillWeight = 140;
            }
        }

        // "Hesab Aç" düyməsinə basıldıqda işləyir
        private void btnHesabAc_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string fin = txtFin.Text.Trim().ToUpper();

            // Vacib xanaların boş olub-olmadığını yoxlayır
            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(fin))
            {
                MessageBox.Show("Zəhmət olmasa bütün vacib sahələri (*) doldurun.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // İlkin balansın düzgün rəqəm və mənfi olmadığını yoxlayır
            if (!decimal.TryParse(txtIlkinBalans.Text.Trim(), out decimal ilkinBalans) || ilkinBalans < 0)
            {
                MessageBox.Show("İlkin balansı düzgün rəqəmlə daxil edin (0 və ya böyük).", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Eyni FİN ilə təkrar hesab açılmasının qarşısını alır
            if (hesablar.Any(h => h.Fin == fin))
            {
                MessageBox.Show("Bu FİN koduna bağlı hesab artıq mövcuddur.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Yeni hesabı yaradıb siyahıya əlavə edir
            string yeniNo = "AZ" + novbetiHesabNo++;
            hesablar.Add(new Hesab
            {
                HesabNomresi = yeniNo,
                AdSoyad = adSoyad,
                Telefon = telefon,
                Fin = fin,
                Nov = cmbHesabNovu.SelectedItem.ToString() ?? "Cari Hesab",
                Balans = ilkinBalans,
                Status = "Aktiv"
            });

            TarixceyeElaveEt(yeniNo, "Hesab açılışı", ilkinBalans, $"{adSoyad} üçün yeni hesab");

            FormuTemizle();
            MelumatlariYenile();
            MessageBox.Show($"{adSoyad} üçün {yeniNo} nömrəli hesab açıldı.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Əməliyyat növü dəyişəndə "Hədəf Hesab №" xanasını yalnız "Köçürmə"də aktiv edir
        private void cmbEmeliyyat_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool kocurmedir = cmbEmeliyyat.SelectedIndex == 2;
            txtHedefHesab.Enabled = kocurmedir;
            if (!kocurmedir)
            {
                txtHedefHesab.Clear();
            }
        }

        // "Əməliyyatı İcra Et" düyməsi (Mədaxil / Məxaric / Köçürmə)
        private void btnEmeliyyat_Click(object sender, EventArgs e)
        {
            if (dgvHesablar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa cədvəldən əməliyyat aparılacaq hesabı seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Seçilmiş hesabı tapır
            string secilenNo = dgvHesablar.SelectedRows[0].Cells["HesabNomresi"].Value.ToString() ?? "";
            var hesab = hesablar.FirstOrDefault(h => h.HesabNomresi == secilenNo);
            if (hesab == null) return;

            // Bloklanmış hesabda əməliyyata icazə vermir
            if (hesab.Status != "Aktiv")
            {
                MessageBox.Show("Bu hesab bloklanıb. Əməliyyat aparmaq üçün əvvəlcə aktivləşdirin.", "Hesab Bloklanıb", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Məbləğin düzgün və müsbət olduğunu yoxlayır
            if (!decimal.TryParse(txtMebleg.Text.Trim(), out decimal mebleg) || mebleg <= 0)
            {
                MessageBox.Show("Məbləği 0-dan böyük düzgün rəqəmlə daxil edin.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int secim = cmbEmeliyyat.SelectedIndex;

            if (secim == 0) // Mədaxil (Pul yatır)
            {
                hesab.Balans += mebleg;
                TarixceyeElaveEt(hesab.HesabNomresi, "Mədaxil", mebleg, "Balansa pul yatırıldı");
                MessageBox.Show($"{hesab.HesabNomresi} hesabına {mebleg:N2} ₼ yatırıldı.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (secim == 1) // Məxaric (Pul çıxar)
            {
                if (hesab.Balans < mebleg)
                {
                    MessageBox.Show("Hesabda kifayət qədər vəsait yoxdur.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                hesab.Balans -= mebleg;
                TarixceyeElaveEt(hesab.HesabNomresi, "Məxaric", mebleg, "Balansdan pul çıxarıldı");
                MessageBox.Show($"{hesab.HesabNomresi} hesabından {mebleg:N2} ₼ çıxarıldı.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (secim == 2) // Köçürmə
            {
                string hedefNo = txtHedefHesab.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(hedefNo))
                {
                    MessageBox.Show("Köçürmə üçün hədəf hesab nömrəsini daxil edin (məs: AZ1002).", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (hedefNo == hesab.HesabNomresi)
                {
                    MessageBox.Show("Eyni hesaba köçürmə etmək mümkün deyil.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var hedefHesab = hesablar.FirstOrDefault(h => h.HesabNomresi == hedefNo);
                if (hedefHesab == null)
                {
                    MessageBox.Show($"{hedefNo} nömrəli hesab tapılmadı.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (hedefHesab.Status != "Aktiv")
                {
                    MessageBox.Show("Hədəf hesab bloklandığı üçün köçürmə edilə bilməz.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (hesab.Balans < mebleg)
                {
                    MessageBox.Show("Köçürmə üçün hesabda kifayət qədər vəsait yoxdur.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                hesab.Balans -= mebleg;
                hedefHesab.Balans += mebleg;
                TarixceyeElaveEt(hesab.HesabNomresi, "Köçürmə (-)", mebleg, $"{hedefHesab.HesabNomresi} hesabına göndərildi");
                TarixceyeElaveEt(hedefHesab.HesabNomresi, "Köçürmə (+)", mebleg, $"{hesab.HesabNomresi} hesabından gəldi");
                MessageBox.Show($"{mebleg:N2} ₼ uğurla {hedefHesab.HesabNomresi} hesabına köçürüldü.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            txtMebleg.Clear();
            txtHedefHesab.Clear();
            MelumatlariYenile(txtAxtar.Text);
        }

        // Seçilmiş hesabı bloklayır və ya yenidən aktiv edir
        private void btnStatusDeyis_Click(object sender, EventArgs e)
        {
            if (dgvHesablar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa cədvəldən bir hesab seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string secilenNo = dgvHesablar.SelectedRows[0].Cells["HesabNomresi"].Value.ToString() ?? "";
            var hesab = hesablar.FirstOrDefault(h => h.HesabNomresi == secilenNo);
            if (hesab == null) return;

            hesab.Status = hesab.Status == "Aktiv" ? "Bloklanıb" : "Aktiv";
            TarixceyeElaveEt(hesab.HesabNomresi, "Status dəyişimi", 0, $"Yeni status: {hesab.Status}");
            MelumatlariYenile(txtAxtar.Text);
        }

        // Seçilmiş hesabı təsdiqlədikdən sonra siyahıdan silir
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvHesablar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən bir hesab seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult tesdiq = MessageBox.Show("Bu hesabı silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tesdiq == DialogResult.Yes)
            {
                string secilenNo = dgvHesablar.SelectedRows[0].Cells["HesabNomresi"].Value.ToString() ?? "";
                var hesab = hesablar.FirstOrDefault(h => h.HesabNomresi == secilenNo);
                if (hesab != null)
                {
                    hesablar.Remove(hesab);
                    TarixceyeElaveEt(secilenNo, "Hesab silindi", 0, $"{hesab.AdSoyad} hesabı bağlandı");
                    MelumatlariYenile(txtAxtar.Text);
                }
            }
        }

        // "Axtar" düyməsi
        private void btnAxtar_Click(object sender, EventArgs e)
        {
            MelumatlariYenile(txtAxtar.Text);
        }

        // "Hamısı" düyməsi (axtarışı təmizləyir)
        private void btnHamisi_Click(object sender, EventArgs e)
        {
            txtAxtar.Clear();
            MelumatlariYenile();
        }

        // "Təmizlə" düyməsi
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        // Yeni hesab formundakı xanaları sıfırlayır
        private void FormuTemizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtFin.Clear();
            txtIlkinBalans.Clear();
            cmbHesabNovu.SelectedIndex = 0;
        }
    }
}

