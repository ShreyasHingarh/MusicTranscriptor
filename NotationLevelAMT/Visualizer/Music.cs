using Microsoft.Xna.Framework.Graphics;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ScottPlot;

namespace Visualizer
{
    public partial class Music : Form
    {
        STFT current;
        SheetMusic music;
        public Music(STFT stft)
        {
            InitializeComponent();
            current = stft;
        }    
        private void Music_Load(object sender, EventArgs e)
        {
            string x = File.ReadAllText("C:\\Users\\shrey\\OneDrive\\Documents\\Projects\\GitHub\\Github\\Passion\\NotationLevelAMT\\Visualizer\\temp.json");
            List<double[]>? data = JsonConvert.DeserializeObject<List<double[]>>(x);

            var frequen = Transcriptor.Transcript(data, out music,
                hopSize: 296,
                bpm: 120);
            int frameCount = frequen.Length;
            int pointCount = frequen[0].Length;

 
            Coordinates[] toDrawData = new Coordinates[pointCount * frameCount];
            int a = 0;
            for (int frame = 0; frame < frameCount; frame++)
            {
                for (int bin = 0; bin < pointCount; bin++)
                {
                    toDrawData[a] = new Coordinates(frame, frequen[frame][bin]);
                    a++;
                }
            }            

            FrequencyPlot.Plot.Clear();

            //for (int frame = 0; frame < frequen.Length; frame++)
            //{
            //    double[] amplitudes = data[frame];
            //    var scatter = ;

            //    scatter.LineWidth = 0;
            //    scatter.MarkerSize = 5;
            //}
            FrequencyPlot.Plot.Add.Scatter(toDrawData);

            FrequencyPlot.Plot.Title("Frequency Points");
            FrequencyPlot.Plot.XLabel("Frequency");
            FrequencyPlot.Plot.YLabel("Amplitude");

            FrequencyPlot.Refresh();
        }
    }
}
