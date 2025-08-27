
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

            FrequencyBox.SelectedIndex = 0;
            TimeBox.SelectedIndex = 0;
            ScaleBox.SelectedIndex = 1;
        }

        private void Play_Click(object sender, EventArgs e)
        {

        }

        private void Pause_Click(object sender, EventArgs e)
        {

        }

        private void Restart_Click(object sender, EventArgs e)
        {

        }

        private void FrequencyBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TimeBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ScaleBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
            