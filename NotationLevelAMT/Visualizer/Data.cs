namespace Visualizer
{
    public class Data
    {
        public int windowSize;
        public int overlapSize;
        public Func<int, int, double> Function;
        public string FilePath;
        public double Pow;
        public double Offset;
        public double Multiplier;
        public int Bound;
        public int DisplayBound;
        public Data(int win, int over, Func<int,int, double > Func, string file, 
            double p, double off, double mult, int bound, int displayBound) 
        {
            windowSize = win;
            overlapSize = over;
            Function = Func;
            FilePath = file;
            Pow = p;
            Offset = off;
            Multiplier = mult;
            Bound = bound;
            DisplayBound = displayBound;
        }
        public Data CreateCopy() => new Data(windowSize, overlapSize, Function, FilePath, Pow, Offset, Multiplier, Bound, DisplayBound);
    }
}
