using System;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer synthesizer;

        public Form1()
        {
            InitializeComponent();

            synthesizer = new SpeechSynthesizer();
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;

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

    }
}