using System;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Globalization;
using Windows.Media.SpeechRecognition;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer synthesizer;
        private SpeechRecognizer recognizer;

        public Form1()
        {
            InitializeComponent();

            synthesizer = new SpeechSynthesizer();
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;

            _ = InitializeRecognizerAsync();

            UpdateStatus("Hazır");
        }

        // ===================== TEXT-TO-SPEECH =====================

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
            if (InvokeRequired)
                Invoke(new Action(() => UpdateStatus("Tamamlandı")));
            else
                UpdateStatus("Tamamlandı");
        }

        // ===================== SPEECH-TO-TEXT =====================

        private async Task InitializeRecognizerAsync()
        {
            try
            {
                recognizer = new SpeechRecognizer(new Language("tr-TR"));

                recognizer.Constraints.Add(
                    new SpeechRecognitionTopicConstraint(SpeechRecognitionScenario.Dictation, "dikte"));

                SpeechRecognitionCompilationResult result = await recognizer.CompileConstraintsAsync();

                if (result.Status != SpeechRecognitionResultStatus.Success)
                {
                    btnListen.Enabled = false;
                    UpdateStatus("Türkçe konuşma tanıma başlatılamadı");
                    return;
                }

                recognizer.ContinuousRecognitionSession.ResultGenerated += Session_ResultGenerated;
                recognizer.ContinuousRecognitionSession.Completed += Session_Completed;
            }
            catch (Exception ex)
            {
                btnListen.Enabled = false;
                UpdateStatus("Konuşma tanıma kullanılamıyor");
                MessageBox.Show("Konuşma tanıma başlatılamadı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnListen_Click(object sender, EventArgs e)
        {
            if (recognizer == null) return;

            try
            {
                await recognizer.ContinuousRecognitionSession.StartAsync();
                UpdateStatus("Dinleniyor...");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dinleme başlatılamadı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStopListening_Click(object sender, EventArgs e)
        {
            if (recognizer == null) return;

            await recognizer.ContinuousRecognitionSession.StopAsync();
            UpdateStatus("Dinleme durduruldu");
        }

        private void Session_ResultGenerated(
            SpeechContinuousRecognitionSession sender,
            SpeechContinuousRecognitionResultGeneratedEventArgs args)
        {
            if (args.Result.Confidence == SpeechRecognitionConfidence.Low)
                return;

            AppendRecognizedText(args.Result.Text);
        }

        private void Session_Completed(
            SpeechContinuousRecognitionSession sender,
            SpeechContinuousRecognitionCompletedEventArgs args)
        {
            if (args.Status != SpeechRecognitionResultStatus.Success)
            {
                BeginInvoke(new Action(() =>
                {
                    UpdateStatus("Hata oluştu");
                    MessageBox.Show("Konuşma tanıma durdu: " + args.Status,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            }
        }

        private void AppendRecognizedText(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => AppendRecognizedText(text)));
                return;
            }

            txtRecognized.AppendText(text + Environment.NewLine);
        }

        // ===================== ORTAK =====================

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            synthesizer.Dispose();
            recognizer?.Dispose();
            base.OnFormClosing(e);
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}