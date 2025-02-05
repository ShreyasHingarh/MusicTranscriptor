using FourierTransform;

using Microsoft.Xna.Framework;

using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Visualizer
{
    public struct DataArgs
    {
        public List<double> Values;
        public DataArgs(params double[] vals)
        {
            Values = vals.ToList();
        }
    }

    public partial class Form1 : Form
    {
        public EventHandler<DataArgs> UpdateHandler;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Game1.Size = new Size(3000, BackingPanel.Height);
            FileOpener.InitialDirectory = "C:\\";
            FileOpener.Filter = "WAV files (*.wav)|*.wav";
            FileOpener.FilterIndex = 1;
            FileOpener.RestoreDirectory = true;
            UpdateHandler += Game1.HandleUpdates;
        }

        private void windowSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.windowSize, "WindowSize"), new Info());
            input.ShowDialog();
            UpdateHandler?.Invoke("WindowSizeUpdate", new DataArgs(input.Values[0], input.Values[1]));
        }

        private void overlapSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.windowSize, "OverlapSize"), new Info());
            input.ShowDialog();
            UpdateHandler?.Invoke("OverlapUpdate", new DataArgs(input.Values[0], input.Values[1]));
        }

        private void changeAudioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpener.ShowDialog() == DialogResult.OK)
            {
                string filePath = FileOpener.FileName;
                ;
            }
        }

        private void hannWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Game1.Function = STFT.HannWindow;
            UpdateHandler?.Invoke("HannWIndow", new DataArgs());
        }

        private void hammWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Game1.Function = STFT.HammWindow;
            UpdateHandler?.Invoke("HammWIndow", new DataArgs());
        }

        private void displayBoudnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.stft.Bound, "ColorBound"), new Info());
            input.ShowDialog();
            UpdateHandler?.Invoke("Color Bound", new DataArgs(input.Values[0], input.Values[1]));
        }

        private void colorMultiplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.stft.Multiplier, "Multiplier"), new Info());
            input.ShowDialog();
            UpdateHandler?.Invoke("Color Multiplier", new DataArgs(input.Values[0], input.Values[1]));
        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.stft.Pow, "Pow"), new Info(Game1.stft.Offset, "Offset"));
            input.ShowDialog();
            UpdateHandler?.Invoke("LogChanged", new DataArgs(input.Values[0], input.Values[1],
                    input.Values[2], input.Values[3]));
        }

        private void displayBoundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Game1.stft.DisplayBound, "DisplayBound"), new Info());
            input.ShowDialog();
            UpdateHandler?.Invoke("DisplayBoundUpdate", new DataArgs(input.Values[0], input.Values[1]));
        }

        private void Update_Click(object sender, EventArgs e)
        {

        }
    }
}
