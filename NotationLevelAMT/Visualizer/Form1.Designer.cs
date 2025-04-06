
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
            Game1 = new Game1();
            BackingPanel = new Panel();
            game11 = new Game1();
            menuStrip1 = new MenuStrip();
            sTFTControlsToolStripMenuItem = new ToolStripMenuItem();
            windowSizeToolStripMenuItem = new ToolStripMenuItem();
            overlapSizeToolStripMenuItem = new ToolStripMenuItem();
            wIndowingFunctionToolStripMenuItem = new ToolStripMenuItem();
            hannWindowToolStripMenuItem = new ToolStripMenuItem();
            hammWindowToolStripMenuItem = new ToolStripMenuItem();
            changeAudioToolStripMenuItem = new ToolStripMenuItem();
            displaySettingsToolStripMenuItem = new ToolStripMenuItem();
            colorMultiplierToolStripMenuItem = new ToolStripMenuItem();
            displayBoudnToolStripMenuItem = new ToolStripMenuItem();
            logToolStripMenuItem = new ToolStripMenuItem();
            displayBoundToolStripMenuItem = new ToolStripMenuItem();
            FileOpener = new OpenFileDialog();
            Log = new RichTextBox();
            Update = new Button();
            RestoreDefaults = new Button();
            richTextBox1 = new RichTextBox();
            GenerateMusic = new Button();
            BackingPanel.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Game1
            // 
            Game1.Location = new Point(0, 0);
            Game1.MouseHoverUpdatesOnly = false;
            Game1.Name = "Game1";
            Game1.Size = new Size(0, 0);
            Game1.TabIndex = 0;
            // 
            // BackingPanel
            // 
            BackingPanel.AutoScroll = true;
            BackingPanel.Controls.Add(game11);
            BackingPanel.Location = new Point(12, 35);
            BackingPanel.Name = "BackingPanel";
            BackingPanel.Size = new Size(1260, 806);
            BackingPanel.TabIndex = 1;
            // 
            // game11
            // 
            game11.Location = new Point(3, 3);
            game11.MouseHoverUpdatesOnly = false;
            game11.Name = "game11";
            game11.Size = new Size(2048, 950);
            game11.TabIndex = 0;
            game11.Text = "game11";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { sTFTControlsToolStripMenuItem, displaySettingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1782, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "Settings";
            // 
            // sTFTControlsToolStripMenuItem
            // 
            sTFTControlsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { windowSizeToolStripMenuItem, overlapSizeToolStripMenuItem, wIndowingFunctionToolStripMenuItem, changeAudioToolStripMenuItem });
            sTFTControlsToolStripMenuItem.Name = "sTFTControlsToolStripMenuItem";
            sTFTControlsToolStripMenuItem.Size = new Size(111, 24);
            sTFTControlsToolStripMenuItem.Text = "STFT Settings";
            // 
            // windowSizeToolStripMenuItem
            // 
            windowSizeToolStripMenuItem.Name = "windowSizeToolStripMenuItem";
            windowSizeToolStripMenuItem.Size = new Size(228, 26);
            windowSizeToolStripMenuItem.Text = "Window Size";
            windowSizeToolStripMenuItem.Click += windowSizeToolStripMenuItem_Click;
            // 
            // overlapSizeToolStripMenuItem
            // 
            overlapSizeToolStripMenuItem.Name = "overlapSizeToolStripMenuItem";
            overlapSizeToolStripMenuItem.Size = new Size(228, 26);
            overlapSizeToolStripMenuItem.Text = "Overlap Size";
            overlapSizeToolStripMenuItem.Click += overlapSizeToolStripMenuItem_Click;
            // 
            // wIndowingFunctionToolStripMenuItem
            // 
            wIndowingFunctionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hannWindowToolStripMenuItem, hammWindowToolStripMenuItem });
            wIndowingFunctionToolStripMenuItem.Name = "wIndowingFunctionToolStripMenuItem";
            wIndowingFunctionToolStripMenuItem.Size = new Size(228, 26);
            wIndowingFunctionToolStripMenuItem.Text = "Windowing Function";
            // 
            // hannWindowToolStripMenuItem
            // 
            hannWindowToolStripMenuItem.Name = "hannWindowToolStripMenuItem";
            hannWindowToolStripMenuItem.Size = new Size(192, 26);
            hannWindowToolStripMenuItem.Text = "HannWindow";
            hannWindowToolStripMenuItem.Click += hannWindowToolStripMenuItem_Click;
            // 
            // hammWindowToolStripMenuItem
            // 
            hammWindowToolStripMenuItem.Name = "hammWindowToolStripMenuItem";
            hammWindowToolStripMenuItem.Size = new Size(192, 26);
            hammWindowToolStripMenuItem.Text = "HammWindow";
            hammWindowToolStripMenuItem.Click += hammWindowToolStripMenuItem_Click;
            // 
            // changeAudioToolStripMenuItem
            // 
            changeAudioToolStripMenuItem.Name = "changeAudioToolStripMenuItem";
            changeAudioToolStripMenuItem.Size = new Size(228, 26);
            changeAudioToolStripMenuItem.Text = "Change Audio";
            changeAudioToolStripMenuItem.Click += changeAudioToolStripMenuItem_Click;
            // 
            // displaySettingsToolStripMenuItem
            // 
            displaySettingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { colorMultiplierToolStripMenuItem, displayBoudnToolStripMenuItem, logToolStripMenuItem, displayBoundToolStripMenuItem });
            displaySettingsToolStripMenuItem.Name = "displaySettingsToolStripMenuItem";
            displaySettingsToolStripMenuItem.Size = new Size(129, 24);
            displaySettingsToolStripMenuItem.Text = "Display Settings";
            // 
            // colorMultiplierToolStripMenuItem
            // 
            colorMultiplierToolStripMenuItem.Name = "colorMultiplierToolStripMenuItem";
            colorMultiplierToolStripMenuItem.Size = new Size(196, 26);
            colorMultiplierToolStripMenuItem.Text = "Color Multiplier";
            colorMultiplierToolStripMenuItem.Click += colorMultiplierToolStripMenuItem_Click;
            // 
            // displayBoudnToolStripMenuItem
            // 
            displayBoudnToolStripMenuItem.Name = "displayBoudnToolStripMenuItem";
            displayBoudnToolStripMenuItem.Size = new Size(196, 26);
            displayBoudnToolStripMenuItem.Text = "Color Bound";
            displayBoudnToolStripMenuItem.Click += displayBoudnToolStripMenuItem_Click;
            // 
            // logToolStripMenuItem
            // 
            logToolStripMenuItem.Name = "logToolStripMenuItem";
            logToolStripMenuItem.Size = new Size(196, 26);
            logToolStripMenuItem.Text = "Log Scaling";
            logToolStripMenuItem.Click += logToolStripMenuItem_Click;
            // 
            // displayBoundToolStripMenuItem
            // 
            displayBoundToolStripMenuItem.Name = "displayBoundToolStripMenuItem";
            displayBoundToolStripMenuItem.Size = new Size(196, 26);
            displayBoundToolStripMenuItem.Text = "Display Bound";
            displayBoundToolStripMenuItem.Click += displayBoundToolStripMenuItem_Click;
            // 
            // FileOpener
            // 
            FileOpener.FileName = "openFileDialog1";
            // 
            // Log
            // 
            Log.BackColor = SystemColors.InactiveCaptionText;
            Log.ForeColor = Color.FloralWhite;
            Log.Location = new Point(1286, 218);
            Log.Name = "Log";
            Log.ReadOnly = true;
            Log.Size = new Size(484, 460);
            Log.TabIndex = 3;
            Log.Text = "";
            // 
            // Update
            // 
            Update.Location = new Point(1301, 699);
            Update.Name = "Update";
            Update.Size = new Size(227, 52);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // RestoreDefaults
            // 
            RestoreDefaults.Location = new Point(1403, 776);
            RestoreDefaults.Name = "RestoreDefaults";
            RestoreDefaults.Size = new Size(262, 54);
            RestoreDefaults.TabIndex = 5;
            RestoreDefaults.Text = "Restore Defaults";
            RestoreDefaults.UseVisualStyleBackColor = true;
            RestoreDefaults.Click += RestoreDefaults_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(1301, 52);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(448, 130);
            richTextBox1.TabIndex = 6;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // GenerateMusic
            // 
            GenerateMusic.Location = new Point(1543, 699);
            GenerateMusic.Name = "GenerateMusic";
            GenerateMusic.Size = new Size(227, 52);
            GenerateMusic.TabIndex = 7;
            GenerateMusic.Text = "Generate Music";
            GenerateMusic.UseVisualStyleBackColor = true;
            GenerateMusic.Click += GenerateMusic_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1782, 853);
            Controls.Add(GenerateMusic);
            Controls.Add(richTextBox1);
            Controls.Add(RestoreDefaults);
            Controls.Add(Update);
            Controls.Add(Log);
            Controls.Add(BackingPanel);
            Controls.Add(menuStrip1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            BackingPanel.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Game1 Game1;
        private Panel BackingPanel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem sTFTControlsToolStripMenuItem;
        private ToolStripMenuItem displaySettingsToolStripMenuItem;
        private ToolStripMenuItem windowSizeToolStripMenuItem;
        private ToolStripMenuItem overlapSizeToolStripMenuItem;
        private ToolStripMenuItem wIndowingFunctionToolStripMenuItem;
        private ToolStripMenuItem changeAudioToolStripMenuItem;
        private ToolStripMenuItem hannWindowToolStripMenuItem;
        private ToolStripMenuItem hammWindowToolStripMenuItem;
        private OpenFileDialog FileOpener;
        private ToolStripMenuItem colorMultiplierToolStripMenuItem;
        private ToolStripMenuItem displayBoudnToolStripMenuItem;
        private ToolStripMenuItem logToolStripMenuItem;
        private ToolStripMenuItem displayBoundToolStripMenuItem;
        private RichTextBox Log;
        private Button Update;
        private Button RestoreDefaults;
        private Game1 game11;
        private RichTextBox richTextBox1;
        private Button GenerateMusic;
    }
}
