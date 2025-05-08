
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Visualizer
{

    /// <summary>
    /// Fix Spectrogram visualizer fully
    /// Way to read the spectrogram and analyze it to produce some music notes (monophonic is probably what I will start with but extend to polyphonic would be pretty sick)
    /// Read the rhythms
    /// Find tempo
    /// Dynamics?
    /// Find time and key signature
    /// Be able to print out different clefs
    /// Differentiate between different instruments
    /// </summary>
    public partial class Form1 : Form
    {
        Data Current = new Data(4096, 3814, STFT.HannWindow, "..\\Trimmed.wav", 1.035, -950, 1.7, 100, 800);
        public EventHandler UpdateHandler;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileOpener.InitialDirectory = "C:\\";
            FileOpener.Filter = "WAV files (*.wav)|*.wav";
            FileOpener.FilterIndex = 1;
            FileOpener.RestoreDirectory = true;
            UpdateHandler += Game1.updateHandler;
            Game1.FileHandler += changeAudioToolStripMenuItem_Click;
        }

        private void windowSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.windowSize, "WindowSize"), new Info());
            input.ShowDialog();
            if (input.Values.Count == 1)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Window Size Changed from {input.Values[0]} to {input.Values[1]} \n";
            Current.windowSize = (int)input.Values[1];
        }

        private void overlapSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.overlapSize, "OverlapSize"), new Info());
            input.ShowDialog();
            if (input.Values.Count == 1)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Overlap Size Changed from {input.Values[0]} to {input.Values[1]} \n";
            Current.overlapSize = (int)input.Values[1];
        }
        private string GetRelativePath(string absolutePath, string basePath)
        {
            Uri fileUri = new Uri(absolutePath);
            Uri baseUri = new Uri(basePath);
            return baseUri.MakeRelativeUri(fileUri).ToString().Replace("/", "\\");
        }
        private void changeAudioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpener.ShowDialog() == DialogResult.OK)
            {
                Current.FilePath = GetRelativePath(FileOpener.FileName, AppDomain.CurrentDomain.BaseDirectory);

                Log.Text += $"File path changed to {Current.FilePath} \n";
            }
        }

        private void hannWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Current.Function = STFT.HannWindow;
            Log.Text += $"Window Function Changed Hann Window \n";
        }
        private void hammWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Current.Function = STFT.HammWindow;
            Log.Text += $"Window Function Changed Hamm Window \n";
        }

        private void displayBoudnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.Bound, "ColorBound"), new Info());
            input.ShowDialog();
            if (input.Values.Count == 1)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Color Bound Changed from {input.Values[0]} to {input.Values[1]} \n";
            Current.Bound = (int)input.Values[1];
        }

        private void colorMultiplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.Multiplier, "Multiplier"), new Info());
            input.ShowDialog();
            if (input.Values.Count == 1)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Color Multiplier Changed from {input.Values[0]} to {input.Values[1]} \n";
            Current.Multiplier = input.Values[1];
        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.Pow, "Pow"), new Info(Current.Offset, "Offset"));
            input.ShowDialog();
            if (input.Values.Count == 2)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Log Function Changed from {input.Values[0]} ^ ({input.Values[1]} + i) to " +
                                $"{input.Values[2]} ^ ({input.Values[3]} + i) \n";
            Current.Pow = input.Values[2];
            Current.Offset = input.Values[3];
        }

        private void displayBoundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InputForm input = new InputForm(new Info(Current.DisplayBound, "DisplayBound"), new Info());
            input.ShowDialog();
            if (input.Values.Count == 1)
            {
                Log.Text += $"Closed";
                return;
            }
            Log.Text += $"Display Bound Changed from {input.Values[0]} to {input.Values[1]} \n";
            Current.DisplayBound = (int)input.Values[1];
        }

        private void Update_Click(object sender, EventArgs e)
        {
            UpdateHandler?.Invoke(Current, EventArgs.Empty);
            Log.Text += "Saved Changes \n";
            Log.Text += "LOADING.... \n";
        }

        private void RestoreDefaults_Click(object sender, EventArgs e)
        {        
            Current = new Data(2048, 1024, STFT.HannWindow, "..\\Trimmed.wav", 1.035, -950, 1.25, 100, 0);

            UpdateHandler?.Invoke(Current, EventArgs.Empty);
            Log.Text += "Restored Defaults \n";
        }

        private void GenerateMusic_Click(object sender, EventArgs e)
        {
            Music musicGen = new Music(Game1.stft);
            musicGen.ShowDialog();
        }
    }
}
            