using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace TLCCalc
{
    public partial class DataForm2 : Form
    {
 
        public Point real2Img(Point input)
        {
            int scaleFactor = Math.Min(stripImage.Width / stripImage.Image.Width,
                                         stripImage.Height / stripImage.Image.Height);
            Point origin = stripImage.Location;
            return new Point((input.X - origin.X) * scaleFactor, (input.Y - origin.Y) * scaleFactor);
        }
       // public Point img2Real
       /*
        Boolean selectingAOI = false;
        public Rectangle AOI

        {
            get
            {
                if (selectingAOI)
                {
                    Point basis = stripImage.Location;
                    
                    return new Rectangle(0,0,)
                }
                return activeStrip().area.aoi;
            }
            set
            {

            }
        }
        */
        public DataForm2()
        {
            InitializeComponent();
        }

        private void imgStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private TLCProject _project;
        public TLCProject Project
        {
            get { return _project; }
            set { _project = value; }

        }
        List<String> imageList;
        public void generateListView()
        {
            imageList = new List<String>();
            foreach (TLCStrip strip in Project.strips)
            {
                imageList.Add(strip.name);
            }
            listBox1.Items.Clear();
            listBox1.Items.AddRange(imageList.ToArray());
            listBox1.SetSelected(0, true);
        }
        TLCStrip activeStrip()
        {
            String name = (String)listBox1.SelectedItems[0];
            TLCStrip strip = Project.stripsByName[name];
            return strip;
        }
        public void updateGraph()
        {
            float[] spectrum = activeStrip().area.getSpectrum();
            chart1.Series.Clear();
            Series s = new Series("Spectrum");
            s.ChartType = SeriesChartType.FastLine;
            float numPoints = spectrum.Length;
            for (int x = 0; x < numPoints; x++) {
                s.Points.AddXY(x / numPoints, spectrum[x]);
            }
            chart1.Series.Add(s);
            chart1.Update();
        }
        public void update()
        {
            Text = Project.name;

            TLCStrip strip = activeStrip();
            stripImage.Image = strip.image;
            stripImage.Update();
            updateGraph();

        }

        public void createProject()
        {

        }
        public void createProjectFromStrip()
        {
            OpenFileDialog stripDialog = new OpenFileDialog();
            stripDialog.ShowDialog();
            String stripName = stripDialog.FileName;
            Project = new TLCProject(stripName);
            generateListView();
            update();

        }


        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 1)
            {
                //  listBox1.SelectedItems
            }
            update();
        }

        private void stripImage_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            using (FastPixelRef rf = new FastPixelRef(activeStrip().image))
            {
                for (int x = 0; x < rf.bytes; x++)
                {
                    rf.pixels[x] = (byte)((rf.pixels[x] + 5) % 255);
                }
            }
            activeStrip().update();
            update();
         }
    }
}
