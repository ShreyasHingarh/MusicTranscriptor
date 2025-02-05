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
            Game1 = new Game1();
            BackingPanel = new Panel();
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
            BackingPanel.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Game1
            // 
            Game1.Location = new Point(0, 0);
            Game1.MouseHoverUpdatesOnly = false;
            Game1.Name = "Game1";
            Game1.Size = new Size(896, 390);
            Game1.TabIndex = 0;
            Game1.Text = "Game1";
            // 
            // BackingPanel
            // 
            BackingPanel.AutoScroll = true;
            BackingPanel.Controls.Add(Game1);
            BackingPanel.Location = new Point(12, 35);
            BackingPanel.Name = "BackingPanel";
            BackingPanel.Size = new Size(1259, 806);
            BackingPanel.TabIndex = 1;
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
            Log.Enabled = false;
            Log.ForeColor = Color.FloralWhite;
            Log.Location = new Point(1286, 285);
            Log.Name = "Log";
            Log.Size = new Size(484, 460);
            Log.TabIndex = 3;
            Log.Text = "";
            // 
            // Update
            // 
            Update.Location = new Point(1416, 777);
            Update.Name = "Update";
            Update.Size = new Size(262, 52);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1782, 853);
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
    }
}
