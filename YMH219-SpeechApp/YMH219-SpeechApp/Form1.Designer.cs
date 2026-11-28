namespace YMH219_SpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStart = new Button();
            btnPause = new Button();
            btnStop = new Button();
            btnClear = new Button();
            txtInput = new TextBox();
            lblStatus = new Label();
            panel1 = new Panel();
            textToSpeech = new Label();
            panel2 = new Panel();
            txtRecognized = new TextBox();
            btnStopListening = new Button();
            btnListen = new Button();
            speechToText = new Label();
            btnClearRecognized = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(29, 172);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(230, 172);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 1;
            btnPause.Text = "Duraklat";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(129, 172);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 2;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(328, 172);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 3;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(29, 60);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(759, 95);
            txtInput.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(29, 42);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(34, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Hazır";
            // 
            // panel1
            // 
            panel1.Controls.Add(textToSpeech);
            panel1.Controls.Add(txtInput);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(btnPause);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 212);
            panel1.TabIndex = 6;
            // 
            // textToSpeech
            // 
            textToSpeech.AutoSize = true;
            textToSpeech.Font = new Font("Consolas", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textToSpeech.Location = new Point(355, 9);
            textToSpeech.Name = "textToSpeech";
            textToSpeech.Size = new Size(100, 22);
            textToSpeech.TabIndex = 6;
            textToSpeech.Text = "Metni Oku";
            textToSpeech.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClearRecognized);
            panel2.Controls.Add(txtRecognized);
            panel2.Controls.Add(btnStopListening);
            panel2.Controls.Add(btnListen);
            panel2.Controls.Add(speechToText);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 218);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 232);
            panel2.TabIndex = 7;
            // 
            // txtRecognized
            // 
            txtRecognized.Location = new Point(29, 75);
            txtRecognized.Multiline = true;
            txtRecognized.Name = "txtRecognized";
            txtRecognized.ReadOnly = true;
            txtRecognized.Size = new Size(759, 104);
            txtRecognized.TabIndex = 3;
            // 
            // btnStopListening
            // 
            btnStopListening.Location = new Point(129, 185);
            btnStopListening.Name = "btnStopListening";
            btnStopListening.Size = new Size(124, 23);
            btnStopListening.TabIndex = 2;
            btnStopListening.Text = "Dinlemeyi Durdur";
            btnStopListening.UseVisualStyleBackColor = true;
            btnStopListening.Click += btnStopListening_Click;
            // 
            // btnListen
            // 
            btnListen.Location = new Point(29, 185);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(75, 23);
            btnListen.TabIndex = 1;
            btnListen.Text = "Dinle";
            btnListen.UseVisualStyleBackColor = true;
            btnListen.Click += btnListen_Click;
            // 
            // speechToText
            // 
            speechToText.AutoSize = true;
            speechToText.Font = new Font("Consolas", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            speechToText.Location = new Point(328, 16);
            speechToText.Name = "speechToText";
            speechToText.Size = new Size(130, 22);
            speechToText.TabIndex = 0;
            speechToText.Text = "Metni Yazdır";
            // 
            // btnClearRecognized
            // 
            btnClearRecognized.Location = new Point(274, 185);
            btnClearRecognized.Name = "btnClearRecognized";
            btnClearRecognized.Size = new Size(75, 23);
            btnClearRecognized.TabIndex = 4;
            btnClearRecognized.Text = "Temizle";
            btnClearRecognized.UseVisualStyleBackColor = true;
            btnClearRecognized.Click += btnClearRecognized_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "SpeechApp";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnStart;
        private Button btnPause;
        private Button btnStop;
        private Button btnClear;
        private TextBox txtInput;
        private Label lblStatus;
        private Panel panel1;
        private Label textToSpeech;
        private Panel panel2;
        private TextBox txtRecognized;
        private Button btnStopListening;
        private Button btnListen;
        private Label speechToText;
        private Button btnClearRecognized;
    }
}
