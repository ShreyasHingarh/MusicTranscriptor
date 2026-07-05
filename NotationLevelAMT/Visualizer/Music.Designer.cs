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
            FrequencyPlot = new ScottPlot.WinForms.FormsPlot();
            SuspendLayout();
            // 
            // updateTimer
            // 
            updateTimer.Interval = 20;
            // 
            // Plot
            // 
            FrequencyPlot.DisplayScale = 1.25F;
            FrequencyPlot.Location = new Point(12, 12);
            FrequencyPlot.Name = "FrequencyPlot";
            FrequencyPlot.Size = new Size(963, 685);
            FrequencyPlot.TabIndex = 0;
            // 
            // Music
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 703);
            Controls.Add(FrequencyPlot);
            Name = "Music";
            Text = "Music";
            Load += Music_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer updateTimer;
        private ScottPlot.WinForms.FormsPlot FrequencyPlot;
    }
}