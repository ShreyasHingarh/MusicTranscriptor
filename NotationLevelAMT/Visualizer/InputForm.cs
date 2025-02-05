using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visualizer
{
    public struct Info
    {
        public double OriginalValue;
        public string LabelName;
        public bool shouldGen = true;
        public Info(double o, string l)
        {
            OriginalValue = o;
            LabelName = l;
        }
        public Info() 
        {
            shouldGen = false;
        }
    }
    public partial class InputForm : Form
    {
        public List<double> Values { get; set; }
        public InputForm(Info infoOne, Info infoTwo)
        {
            InitializeComponent();
            Values = new List<double>();
            ValueOne.Text = infoOne.LabelName;
            ValueOneBox.Text = infoOne.OriginalValue.ToString();
            Values.Add(infoOne.OriginalValue);

            if (infoTwo.shouldGen)
            {
                ValueTwo.Text = infoTwo.LabelName;
                ValueTwoBox.Text = infoTwo.OriginalValue.ToString();
                Values.Add(infoTwo.OriginalValue);
            }
            else
            {
                ValueTwo.Visible = false;
                ValueTwoBox.Visible = false;
            }
        }

        private void InputForm_Load(object sender, EventArgs e)
        {

        }

        private void Done_Click(object sender, EventArgs e)
        {
            double valOne;
            if (!double.TryParse(ValueOneBox.Text, out valOne)) return;
            Values.Add(valOne);
            double valTwo = -4;
            if (ValueTwo.Visible && !double.TryParse(ValueTwoBox.Text, out valTwo))
            {
                Values.Remove(valOne);
                return;
            }
            if (ValueTwo.Visible)
            {
                Values.Add(valTwo);
            }
            this.Close();
        }

        private void ValueTwoBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Done_Click(sender, EventArgs.Empty);
            }
        }

        private void ValueOneBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Done_Click(sender, EventArgs.Empty);
            }
        }
    }
}
