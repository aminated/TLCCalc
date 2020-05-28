using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TLCCalc
{
    public partial class SettingsForm : Form, SettingsListener
    {
        SettingsManager manager = null;
        public SettingsForm()
        {
            InitializeComponent();

        }
        public SettingsManager Manager
        {
            get
            {
                if (manager == null) { manager = new SettingsManager(); }
                return manager;

            }
            set => manager = value;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            Manager.refresh();
        }

        private void checkAutoApply_CheckedChanged(object sender, EventArgs e)
        {
            Manager.autoRefresh = checkAutoApply.Checked;
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorPicker.ShowDialog();
            Manager.FilterColor = ColorPicker.Color;
        }

        public void onSettingsUpdated(SettingsManager m)
        {
            btnPickColor.BackColor = m.FilterColor;
            ColorPicker.Color = m.FilterColor;
            textBox1.Text = m.FilterColor.ToString();
            pictureBox1.Image = manager.rangeDisplay;
            pictureBox1.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Manager.PickingColor = true;
        }

        private void colorEnable_CheckedChanged(object sender, EventArgs e)
        {
            Manager.ColorFiltering = colorEnable.Checked;
        }

        private void toleranceSlider_Scroll(object sender, EventArgs e)
        {
            Manager.ColorTolerance = toleranceSlider.Value;
        }
    }
}
