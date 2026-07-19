using SharpDX.Direct2D1.Effects;

namespace Visualizer
{
    public sealed class Data
    {
        public int windowSize;
        public int overlapSize;
        public Func<int, int, double> Function;
        public string FilePath;
        public double Multiplier;
        public FrequencySize frequencySize;
        public int TimeToDisplay = 10;
        public bool Scale = false;
        public Data(int win, int over, Func<int,int, double > Func, string file, double mult, FrequencySize size, int time, bool scale) 
        {
            windowSize = win;
            overlapSize = over;
            Function = Func;
            FilePath = file;
            Multiplier = mult;
            frequencySize = size;
            TimeToDisplay = time;
            Scale = scale;
        }
        public Data CreateCopy() => new Data(windowSize, overlapSize, Function, FilePath, Multiplier, frequencySize, TimeToDisplay, Scale);
    }
}
