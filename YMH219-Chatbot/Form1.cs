using System.Net.Http;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _servis;

        public Form1()
        {
            InitializeComponent();

            // Bota rol vermek için sistem talimatı
            _servis = new ChatServisi(
                "qwen2.5:3b",
                "Sen yardımsever bir ders asistanısın. Kullanıcıyla aynı dilde, kısa ve anlaşılır cevap ver.");

            // Olaylar burada bağlanır
            Load += Form1_Load;
            btnGonder.Click += btnGonder_Click;
            btnTemizle.Click += btnTemizle_Click;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            lblDurum.Text = "Hazır.";
            txtMesaj.Focus();
        }

        private void MesajEkle(string gonderen, string metin)
        {
            txtSohbet.AppendText(gonderen + ": " + metin + Environment.NewLine + Environment.NewLine);
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();

            if (string.IsNullOrWhiteSpace(mesaj))
            {
                lblDurum.ForeColor = Color.OrangeRed;
                lblDurum.Text = "Lütfen bir mesaj yazın.";
                return;
            }

            // Mesajı ekrana yaz ve giriş kutusunu temizle
            MesajEkle("Sen", mesaj);
            txtMesaj.Clear();

            // İstek sürerken butonu kapat, arayüz donmasın
            btnGonder.Enabled = false;
            lblDurum.ForeColor = Color.Black;
            lblDurum.Text = "Bot yazıyor...";

            try
            {
                string cevap = await _servis.GonderAsync(mesaj);

                MesajEkle("Bot", cevap);
                lblDurum.ForeColor = Color.Green;
                lblDurum.Text = "Hazır.";
            }
            catch (HttpRequestException)
            {
                // Ollama çalışmıyor veya model bulunamadı
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "Ollama servisine ulaşılamıyor. Ollama'nın çalıştığından emin olun.";
            }
            catch (TaskCanceledException)
            {
                // Zaman aşımı
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "İstek zaman aşımına uğradı. Tekrar deneyin.";
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "Beklenmeyen hata: " + ex.Message;
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Focus();
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            _servis.GecmisiTemizle();
            txtSohbet.Clear();
            lblDurum.ForeColor = Color.Black;
            lblDurum.Text = "Geçmiş temizlendi.";
        }

        private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            // Enter ile gönder, Shift+Enter ile yeni satır
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnGonder.PerformClick();
            }
        }
    }
}