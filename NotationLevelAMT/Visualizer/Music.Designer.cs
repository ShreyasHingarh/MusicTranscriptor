using MonoGame.Forms.NET.Controls;

using ScottPlot;
namespace Visualizer
{
    partial class Music
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            updateTimer = new System.Windows.Forms.Timer(components);
            SheetView = new SheetDisplay();
            SuspendLayout();
            // 
            // updateTimer
            // 
            updateTimer.Interval = 20;
            // 
            // SheetView
            // 
            SheetView.Dock = DockStyle.Fill;
            SheetView.Location = new Point(0, 0);
            SheetView.MouseHoverUpdatesOnly = false;
            SheetView.Name = "SheetView";
            SheetView.Size = new Size(982, 703);
            SheetView.TabIndex = 0;
            SheetView.Text = "SheetView";
            // 
            // Music
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 703);
            Controls.Add(SheetView);
            MinimumSize = new Size(982, 703);
            Name = "Music";
            Text = "Music";
            Load += Music_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer updateTimer;
        private SheetDisplay SheetView;
    }
}
