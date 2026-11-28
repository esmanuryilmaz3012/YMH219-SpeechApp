using System;
using System.Collections.Generic;
using System.IO;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using Whisper.net;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer synthesizer;

        private WhisperFactory whisperFactory;
        private WaveInEvent waveIn;
        private readonly List<float> audioBuffer = new List<float>();
        private readonly object bufferLock = new object();
        private bool isListening;

        public Form1()
        {
            InitializeComponent();

            synthesizer = new SpeechSynthesizer();
            synthesizer.SpeakCompleted += Synthesizer_SpeakCompleted;

            InitializeRecognizer();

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
            RunOnUi(() => UpdateStatus("Tamamlandı"));
        }

        // ===================== SPEECH-TO-TEXT (WHISPER) =====================

        private void InitializeRecognizer()
        {
            string modelPath = Path.Combine(AppContext.BaseDirectory, "ggml-base.bin");

            if (!File.Exists(modelPath))
            {
                btnListen.Enabled = false;
                UpdateStatus("Whisper modeli bulunamadı");
                MessageBox.Show(
                    "Whisper modeli bulunamadı.\n\nBeklenen dosya:\n" + modelPath,
                    "Model Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                whisperFactory = WhisperFactory.FromPath(modelPath);

                waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(16000, 16, 1),
                    BufferMilliseconds = 100
                };
                waveIn.DataAvailable += WaveIn_DataAvailable;
                waveIn.RecordingStopped += WaveIn_RecordingStopped;
            }
            catch (Exception ex)
            {
                btnListen.Enabled = false;
                UpdateStatus("Konuşma tanıma başlatılamadı");
                MessageBox.Show("Konuşma tanıma başlatılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListen_Click(object sender, EventArgs e)
        {
            if (whisperFactory == null || isListening)
                return;

            try
            {
                lock (bufferLock)
                    audioBuffer.Clear();

                waveIn.StartRecording();
                isListening = true;
                UpdateStatus("Dinleniyor...");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mikrofon başlatılamadı. Mikrofonun takılı ve izinlerin açık olduğundan emin ol.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopListening_Click(object sender, EventArgs e)
        {
            if (!isListening)
                return;

            // Asıl işlem WaveIn_RecordingStopped içinde yapılır.
            waveIn.StopRecording();
        }

        // Mikrofondan gelen 16 bit ses örneklerini 0-1 aralığında float'a çevirip biriktirir.
        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            lock (bufferLock)
            {
                for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
                {
                    short sample = BitConverter.ToInt16(e.Buffer, i);
                    audioBuffer.Add(sample / 32768f);
                }
            }
        }

        private void WaveIn_RecordingStopped(object sender, StoppedEventArgs e)
        {
            isListening = false;

            if (e.Exception != null)
            {
                RunOnUi(() =>
                {
                    UpdateStatus("Hata oluştu");
                    MessageBox.Show("Mikrofon hatası: " + e.Exception.Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                });
                return;
            }

            float[] samples;
            lock (bufferLock)
                samples = audioBuffer.ToArray();

            RunOnUi(() => UpdateStatus("Metin çözümleniyor..."));

            // Whisper ağır bir işlem yapar, formu dondurmamak için ayrı thread'de çalıştırıyoruz.
            Task.Run(() => Transcribe(samples));
        }

        private void Transcribe(float[] samples)
        {
            // 1 saniyeden kısa kayıtları atla.
            if (samples.Length < 16000)
            {
                RunOnUi(() => UpdateStatus("Ses çok kısa"));
                return;
            }

            try
            {
                var sb = new StringBuilder();

                using var processor = whisperFactory.CreateBuilder()
                    .WithLanguage("tr")
                    .WithSegmentEventHandler(segment => sb.Append(segment.Text))
                    .Build();

                processor.Process(samples);

                string text = sb.ToString().Trim();

                if (text.Length > 0)
                    AppendRecognizedText(text);

                RunOnUi(() => UpdateStatus("Dinleme durduruldu"));
            }
            catch (Exception ex)
            {
                RunOnUi(() =>
                {
                    UpdateStatus("Çözümleme hatası");
                    MessageBox.Show("Metin çözümlenemedi: " + ex.Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                });
            }
        }

        private void AppendRecognizedText(string text)
        {
            RunOnUi(() => txtRecognized.AppendText(text + Environment.NewLine));
        }

        // ===================== ORTAK =====================

        // Arka plan thread'lerinden gelen çağrıları form thread'ine taşır.
        private void RunOnUi(Action action)
        {
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (isListening)
                waveIn.StopRecording();

            waveIn?.Dispose();
            whisperFactory?.Dispose();
            synthesizer.Dispose();

            base.OnFormClosing(e);
        }
        private void btnClearRecognized_Click(object sender, EventArgs e)
        {
            if (isListening)
                waveIn.StopRecording();
            txtRecognized.Clear();
            UpdateStatus("Metin kutusu temizlendi");
        }
    }
}