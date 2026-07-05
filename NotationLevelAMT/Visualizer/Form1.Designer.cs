
namespace Visualizer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            FileOpener = new OpenFileDialog();
            BackingPanel = new Panel();
            game11 = new Game1();
            FrequencyBox = new ComboBox();
            TimeBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ScaleBox = new ComboBox();
            ChooseFile = new Button();
            Play = new PictureBox();
            Pause = new PictureBox();
            Restart = new PictureBox();
            SheetMusic = new Button();
            BackingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Play).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Pause).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Restart).BeginInit();
            SuspendLayout();
            // 
            // FileOpener
            // 
            FileOpener.FileName = "openFileDialog1";
            FileOpener.FileOk += FileOpener_FileOk;
            // 
            // BackingPanel
            // 
            BackingPanel.AutoScroll = true;
            BackingPanel.Controls.Add(game11);
            BackingPanel.Location = new Point(70, 12);
            BackingPanel.Name = "BackingPanel";
            BackingPanel.Size = new Size(800, 450);
            BackingPanel.TabIndex = 1;
            // 
            // game11
            // 
            game11.Location = new Point(0, 0);
            game11.MouseHoverUpdatesOnly = false;
            game11.Name = "game11";
            game11.Size = new Size(800, 450);
            game11.TabIndex = 2;
            game11.Text = "game11";
            // 
            // FrequencyBox
            // 
            FrequencyBox.BackColor = SystemColors.InactiveCaption;
            FrequencyBox.FormattingEnabled = true;
            FrequencyBox.Items.AddRange(new object[] { "1 khz", "5 khz", "10 khz", "25 khz" });
            FrequencyBox.Location = new Point(37, 517);
            FrequencyBox.Name = "FrequencyBox";
            FrequencyBox.Size = new Size(151, 28);
            FrequencyBox.TabIndex = 2;
            FrequencyBox.SelectedIndexChanged += FrequencyBox_SelectedIndexChanged;
            // 
            // TimeBox
            // 
            TimeBox.BackColor = SystemColors.InactiveCaption;
            TimeBox.FormattingEnabled = true;
            TimeBox.Items.AddRange(new object[] { "5 sec", "10 sec", "20 sec" });
            TimeBox.Location = new Point(225, 517);
            TimeBox.Name = "TimeBox";
            TimeBox.Size = new Size(151, 28);
            TimeBox.TabIndex = 3;
            TimeBox.SelectedIndexChanged += TimeBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.InactiveCaption;
            label1.Location = new Point(78, 487);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 4;
            label1.Text = "Frequency";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.InactiveCaption;
            label2.Location = new Point(282, 486);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 5;
            label2.Text = "Time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.InactiveCaption;
            label3.Location = new Point(475, 487);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 6;
            label3.Text = "Scale";
            // 
            // ScaleBox
            // 
            ScaleBox.BackColor = SystemColors.InactiveCaption;
            ScaleBox.FormattingEnabled = true;
            ScaleBox.Items.AddRange(new object[] { "Logarithmic", "Linear" });
            ScaleBox.Location = new Point(422, 517);
            ScaleBox.Name = "ScaleBox";
            ScaleBox.Size = new Size(151, 28);
            ScaleBox.TabIndex = 7;
            ScaleBox.SelectedIndexChanged += ScaleBox_SelectedIndexChanged;
            // 
            // ChooseFile
            // 
            ChooseFile.BackColor = SystemColors.InactiveCaption;
            ChooseFile.Location = new Point(629, 478);
            ChooseFile.Name = "ChooseFile";
            ChooseFile.Size = new Size(95, 29);
            ChooseFile.TabIndex = 8;
            ChooseFile.Text = "Choose File";
            ChooseFile.UseVisualStyleBackColor = false;
            ChooseFile.Click += ChooseFile_pressed;
            // 
            // Play
            // 
            Play.Image = (Image)resources.GetObject("Play.Image");
            Play.Location = new Point(613, 513);
            Play.Name = "Play";
            Play.Size = new Size(50, 50);
            Play.TabIndex = 9;
            Play.TabStop = false;
            Play.Click += Play_Click;
            // 
            // Pause
            // 
            Pause.Image = (Image)resources.GetObject("Pause.Image");
            Pause.Location = new Point(707, 513);
            Pause.Name = "Pause";
            Pause.Size = new Size(50, 50);
            Pause.TabIndex = 10;
            Pause.TabStop = false;
            Pause.Click += Pause_Click;
            // 
            // Restart
            // 
            Restart.Image = (Image)resources.GetObject("Restart.Image");
            Restart.Location = new Point(802, 513);
            Restart.Name = "Restart";
            Restart.Size = new Size(50, 50);
            Restart.TabIndex = 11;
            Restart.TabStop = false;
            Restart.Click += Restart_Click;
            // 
            // SheetMusic
            // 
            SheetMusic.BackColor = SystemColors.InactiveCaption;
            SheetMusic.Location = new Point(735, 478);
            SheetMusic.Name = "SheetMusic";
            SheetMusic.Size = new Size(107, 29);
            SheetMusic.TabIndex = 12;
            SheetMusic.Text = "Sheet Music";
            SheetMusic.UseVisualStyleBackColor = false;
            SheetMusic.Click += SheetMusic_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.Lavender;
            ClientSize = new Size(882, 578);
            Controls.Add(SheetMusic);
            Controls.Add(Restart);
            Controls.Add(Pause);
            Controls.Add(Play);
            Controls.Add(ChooseFile);
            Controls.Add(ScaleBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(TimeBox);
            Controls.Add(FrequencyBox);
            Controls.Add(BackingPanel);
            Name = "Form1";
            Text = "c";
            Load += Form1_Load;
            BackingPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Play).EndInit();
            ((System.ComponentModel.ISupportInitialize)Pause).EndInit();
            ((System.ComponentModel.ISupportInitialize)Restart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog FileOpener;
        private Panel BackingPanel;
        private Game1 game11;
        private ComboBox FrequencyBox;
        private ComboBox TimeBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox ScaleBox;
        private Button ChooseFile;
        private PictureBox Play;
        private PictureBox Pause;
        private PictureBox Restart;
        private Button SheetMusic;
    }
}
