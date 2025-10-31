using System;
using System.Globalization;
using System.IO;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace SpeechToTextApp
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine recognizer;
        private string logFilePath = Path.Combine(Application.StartupPath, "logs.txt");

        public Form1()
        {
            InitializeComponent();
            InitializeRecognizer();
            Log("Uygulama başlatıldı.");
        }

        private void InitializeRecognizer()
        {
            try
            {
                CultureInfo ci = new CultureInfo("en-US"); // veya "tr-TR" sistem diline göre

                //recognizer = new SpeechRecognitionEngine(ci);
                recognizer = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US"));
                recognizer.LoadGrammar(new DictationGrammar());
                recognizer.SetInputToDefaultAudioDevice();

                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.SpeechRecognitionRejected += Recognizer_SpeechRecognitionRejected;
                recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;

                btnStop.Enabled = false;
                lblStatus.Text = "Durum: Hazır";
                Log("Recognizer başarıyla başlatıldı. Culture: " + ci.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Recognizer başlatılamadı: " + ex.Message);
                lblStatus.Text = "Durum: Hata";
                Log("Recognizer başlatılamadı: " + ex);
            }
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string text = e.Result.Text;
            float conf = e.Result.Confidence;

            BeginInvoke(new Action(() =>
            {
                txtTranscript.AppendText(text + Environment.NewLine);
                lblStatus.Text = $"Durum: Algılandı (Güven: {conf:F2})";
                Log($"Algılandı: {text} (Güven: {conf:F2})");
            }));
        }

        private void Recognizer_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                lblStatus.Text = "Durum: Anlaşılamadı";
                Log("Konuşma reddedildi (anlaşılamadı).");
            }));
        }

        private void Recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                BeginInvoke(new Action(() =>
                {
                    lblStatus.Text = "Durum: Hata - " + e.Error.Message;
                    Log("RecognizeCompleted hata: " + e.Error.Message);
                }));
            }
            else
            {
                Log("RecognizeCompleted başarılı (Error yok).");
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "Durum: Dinleniyor...";
                Log("Dinleme başlatıldı (RecognizeAsync).");

                recognizer.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma hatası: " + ex.Message);
                lblStatus.Text = "Durum: Hata";
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                Log("Başlatma hatası: " + ex);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                recognizer.RecognizeAsyncStop();
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                lblStatus.Text = "Durum: Durduruldu";
                Log("Dinleme durduruldu (RecognizeAsyncStop).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durdurma hatası: " + ex.Message);
                Log("Durdurma hatası: " + ex);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try
            {
                if (recognizer != null)
                {
                    recognizer.RecognizeAsyncCancel();
                    recognizer.Dispose();
                    Log("Recognizer kapatıldı ve kaynaklar temizlendi.");
                }
            }
            catch (Exception ex)
            {
                Log("Form kapanırken hata: " + ex);
            }
        }

        // LOG YARDIMCI METODU
        private void Log(string message)
        {
            try
            {
                string logText = $"[{DateTime.Now:HH:mm:ss}] {message}";
                File.AppendAllText(logFilePath, logText + Environment.NewLine);
                Console.WriteLine(logText);
            }
            catch
            {
                // log hatası görmezden gelinebilir
            }
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            try
            {
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "Durum: Dinleniyor...";
                Log("Dinleme başlatıldı (RecognizeAsync).");

                recognizer.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma hatası: " + ex.Message);
                lblStatus.Text = "Durum: Hata";
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                Log("Başlatma hatası: " + ex);
            }

        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {
            try
            {
                recognizer.RecognizeAsyncStop();
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                lblStatus.Text = "Durum: Durduruldu";
                Log("Dinleme durduruldu (RecognizeAsyncStop).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durdurma hatası: " + ex.Message);
                Log("Durdurma hatası: " + ex);
            }

        }
    }
}
