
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
            UpdateHandler += game11.updateHandler;

            FrequencyBox.SelectedIndex = 0;
            TimeBox.SelectedIndex = 0;
            ScaleBox.SelectedIndex = 1;
        }

        private void Play_Click(object sender, EventArgs e)
        {
            Game1.stft.RunAudio();
        }

        private void Pause_Click(object sender, EventArgs e)
        {
            Game1.stft.PauseAudio();
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            Game1.stft.Restart();
        }

        private void FrequencyBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FrequencySize sizeChosen;
            if (FrequencyBox.SelectedIndex == 0)
            {
                sizeChosen = FrequencySize.One;
            }
            else if (FrequencyBox.SelectedIndex == 1)
            {
                sizeChosen = FrequencySize.Five;
            }
            else if (FrequencyBox.SelectedIndex == 2)
            {
                sizeChosen = FrequencySize.Ten;
            }
            else
            {
                sizeChosen = FrequencySize.TwentyFive;
            }
            game11.updateHandler(sizeChosen, e);
            Game1.stft.Restart();
            Game1.stft.PauseAudio();
        }

        private void TimeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            game11.updateHandler(TimeBox.SelectedIndex, e);
            Game1.stft.Restart();
            Game1.stft.PauseAudio();
        }

        private void ScaleBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            game11.updateHandler(ScaleBox.SelectedIndex == 2 ? true : false, e);
            Game1.stft.Restart();
            Game1.stft.PauseAudio();
        }

        private void ChooseFile_pressed(object sender, EventArgs e)
        {
            FileOpener.ShowDialog();
        }

        private void FileOpener_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            game11.updateHandler(FileOpener.FileName, EventArgs.Empty);
        }

        private void SheetMusic_Click(object sender, EventArgs e)
        {
            Game1.IsPaused = true;
            Music music = new Music(Game1.stft);
            music.ShowDialog();
            Game1.IsPaused = false;
        }
    }
} 