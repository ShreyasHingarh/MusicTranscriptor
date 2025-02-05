namespace Visualizer
{
    partial class InputForm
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
            Done = new Button();
            ValueOne = new Label();
            ValueTwo = new Label();
            ValueOneBox = new TextBox();
            ValueTwoBox = new TextBox();
            SuspendLayout();
            // 
            // Done
            // 
            Done.Location = new Point(96, 78);
            Done.Name = "Done";
            Done.Size = new Size(94, 29);
            Done.TabIndex = 0;
            Done.Text = "Done";
            Done.UseVisualStyleBackColor = true;
            Done.Click += Done_Click;
            // 
            // ValueOne
            // 
            ValueOne.AutoSize = true;
            ValueOne.Location = new Point(29, 14);
            ValueOne.Name = "ValueOne";
            ValueOne.Size = new Size(50, 20);
            ValueOne.TabIndex = 1;
            ValueOne.Text = "label1";
            // 
            // ValueTwo
            // 
            ValueTwo.AutoSize = true;
            ValueTwo.Location = new Point(29, 52);
            ValueTwo.Name = "ValueTwo";
            ValueTwo.Size = new Size(50, 20);
            ValueTwo.TabIndex = 2;
            ValueTwo.Text = "label1";
            // 
            // ValueOneBox
            // 
            ValueOneBox.Location = new Point(154, 11);
            ValueOneBox.Name = "ValueOneBox";
            ValueOneBox.Size = new Size(125, 27);
            ValueOneBox.TabIndex = 3;
            ValueOneBox.KeyDown += ValueOneBox_KeyDown;
            // 
            // ValueTwoBox
            // 
            ValueTwoBox.Location = new Point(154, 49);
            ValueTwoBox.Name = "ValueTwoBox";
            ValueTwoBox.Size = new Size(125, 27);
            ValueTwoBox.TabIndex = 4;
            ValueTwoBox.KeyDown += ValueTwoBox_KeyDown;
            // 
            // InputForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 117);
            Controls.Add(ValueTwoBox);
            Controls.Add(ValueOneBox);
            Controls.Add(ValueTwo);
            Controls.Add(ValueOne);
            Controls.Add(Done);
            Name = "InputForm";
            Text = "InputForm";
            Load += InputForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Done;
        private Label ValueOne;
        private Label ValueTwo;
        private TextBox ValueOneBox;
        private TextBox ValueTwoBox;
    }
}