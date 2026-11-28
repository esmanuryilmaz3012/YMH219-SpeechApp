using System;
using System.Speech.Synthesis;
using System.Windows.Forms;
using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer synthesizer;
        private SpeechRecognitionEngine recognizer;

        public Form1()
        {
            InitializeComponent();

            synthesizer = new SpeechSynthesizer();
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;
            recognizer = new SpeechRecognitionEngine(new CultureInfo("tr-TR"));
            recognizer.SetInputToDefaultAudioDevice();
            recognizer.LoadGrammar(new DictationGrammar());
            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
            recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;

            UpdateStatus("Hazır");
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (synthesizer.State == SynthesizerState.Paused)
            {
                synthesizer.Resume();
                UpdateStatus("Okunuyor...");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Lütfen okutulacak bir metin girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (synthesizer.State == SynthesizerState.Speaking)
                return;

            synthesizer.SpeakAsync(txtInput.Text);
            UpdateStatus("Okunuyor...");
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (synthesizer.State == SynthesizerState.Speaking)
            {
                synthesizer.Pause();
                UpdateStatus("Duraklatıldı");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (synthesizer.State == SynthesizerState.Paused)
                synthesizer.Resume();

            synthesizer.SpeakAsyncCancelAll();
            UpdateStatus("Durduruldu");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnStop_Click(sender, e);
            txtInput.Clear();
            UpdateStatus("Temizlendi");
        }

        private void Synthesizer_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            // Bu olay arka plan thread'inde tetiklenir.
            // Form kontrollerine doğrudan dokunulamaz, Invoke gerekir.
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatus("Tamamlandı")));
            }
            else
            {
                UpdateStatus("Tamamlandı");
            }
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            synthesizer.Dispose();
            base.OnFormClosing(e);
        }

        private void btnListen_Click(object sender, EventArgs e)
        {
            try
            {
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                UpdateStatus("Dinleniyor...");
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Mikrofon bulunamadı veya konuşma tanıma etkinleştirilemedi.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopListening_Click(object sender, EventArgs e)
        {
            recognizer.RecognizeAsyncStop();
            UpdateStatus("Dinleme durduruldu");
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result.Confidence < 0.5f)
                return;

            AppendRecognizedText(e.Result.Text);
        }

        private void Recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                UpdateStatus("Hata oluştu");
                MessageBox.Show("Konuşma tanıma hatası: " + e.Error.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AppendRecognizedText(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AppendRecognizedText(text)));
                return;
            }

            txtRecognized.AppendText(text + Environment.NewLine);
        }

    }
}