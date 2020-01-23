using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Interpolation;
using System.Windows.Forms.DataVisualization.Charting;
namespace TLCCalc
{
    public partial class DataForm2 : Form
    {
        int specLength;

        public RectangleF GetRectangeOnImage(PictureBox p, Rectangle selectionRect)
        {
            var method = typeof(PictureBox).GetMethod("ImageRectangleFromSizeMode",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var imageRect = (Rectangle)method.Invoke(p, new object[] { p.SizeMode });
            if (p.Image == null)
                return selectionRect;
            var cx = (float)p.Image.Width / (float)imageRect.Width;
            var cy = (float)p.Image.Height / (float)imageRect.Height;
            var r2 = Rectangle.Intersect(imageRect, selectionRect);
            r2.Offset(-imageRect.X, -imageRect.Y);
            return new RectangleF(r2.X * cx, r2.Y * cy, r2.Width * cx, r2.Height * cy);
        }
        public enum MouseAction
        {
            None,
            AddPeak,
            DelPeak
        };
        private MouseAction _action = MouseAction.None;
        public MouseAction Action
        {
            get
            {
                return _action;
            }
            set
            {
                if(value == MouseAction.AddPeak)
                {
                    addPeakButton.Checked = true;
                    removePeakButton.Checked = false;
                }
                if(value == MouseAction.DelPeak)
                {
                    addPeakButton.Checked = false;
                    removePeakButton.Checked = true;
                }
                if (value == MouseAction.None)
                {
                    addPeakButton.Checked = false;
                    removePeakButton.Checked = false;
                }
                _action = value;
            }
        }
        Boolean selectionUnlocked = false;
         Boolean selectingAOI = false;
        public Rectangle AOI;
        public Point imgCorner;
        public Point aoiCorner = new Point(50,50);
        public Rectangle AOIRect = new Rectangle(50,50,50,50);
        public Rectangle AOIPictureBox;
        public PeakDetector detector; 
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
            if(listBox1.Items.Count > 0)
            listBox1.SetSelected(0, true);
        }
        public void addFile()
        {
            OpenFileDialog stripDialog = new OpenFileDialog();
            stripDialog.ShowDialog();
            String stripName = stripDialog.FileName;
            Project.add(stripName);
            generateListView();
            update();
        }

        TLCStrip activeStrip()
        {
            String name = (String)listBox1.SelectedItems[0];
            TLCStrip strip = Project.stripsByName[name];
            return strip;
 
        }
        public void updateGraph()
        {
            double[] spectrum = activeStrip().area.getSpectrum();
            specLength = spectrum.Length;
            chart1.Series.Clear();
            Series s = new Series("Spectrum");
            s.ChartType = SeriesChartType.FastLine;
            double numPoints = spectrum.Length;
            for (int x = 0; x < numPoints; x++) {
                s.Points.AddXY(x / numPoints, spectrum[x]);
            }
            chart1.Series.Add(s);
            chart1.Update();
            if (displayToolStripMenuItem.Checked)
            {
                buildBaseline();
                dispPeaks();
            }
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
            Project = new TLCProject();
            generateListView();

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
            e.Graphics.SmoothingMode =
    System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Pen greenPen = new Pen(Color.Green);

            // Set the width to 6.
            greenPen.Width = 3.0F;

            // Set the DashCap to round.
            greenPen.DashCap = System.Drawing.Drawing2D.DashCap.Round;

            // Create a custom dash pattern.
            greenPen.DashPattern = new float[] { 2.0F, 1.0F, 0.5F, 1.5F };
            // AOIPictureBox = RectangleToClient(AOIRect);
            AOIPictureBox = AOIRect;
            //  AOIPictureBox = new Rectangle(AOIPictureBox.X - stripImage.Location.X,
            //      AOIPictureBox.Y - stripImage.Location.Y, AOIPictureBox.Width, AOIPictureBox.Height);
            e.Graphics.DrawRectangle(greenPen, AOIPictureBox);

            greenPen.Dispose();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            selectionUnlocked = !selectionUnlocked;
            toolStripButton1.Checked = selectionUnlocked;
            /*
            using (FastPixelRef rf = new FastPixelRef(activeStrip().image))
            {
                for (int x = 0; x < rf.bytes; x++)
                {
                    rf.pixels[x] = (byte)((rf.pixels[x] + 5) % 255);
                }
            }
            activeStrip().update();
            update();*/

         }
        private Point toPicboxRelative( Point input)
        {
            return new Point(input.X - stripImage.Location.X, input.Y - stripImage.Location.Y);
        }
        private void stripImage_MouseDown(object sender, MouseEventArgs e)
        {
            if (selectionUnlocked)
            {
                if (!selectingAOI)
                {
                    selectingAOI = true;
                    aoiCorner = e.Location;
                }
            }
        }

        private void stripImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (selectingAOI)
            {
                int x, y;
                x = e.Location.X;
                y = e.Location.Y;
                AOIRect = new Rectangle(aoiCorner.X,aoiCorner.Y, x-aoiCorner.X, y - aoiCorner.Y);
                AOI = Rectangle.Round(GetRectangeOnImage(stripImage, AOIRect));
                this.Text = AOI.ToString();
                stripImage.Invalidate();
            }
        }

        private void stripImage_MouseUp(object sender, MouseEventArgs e)
        {
            if (selectionUnlocked)
            {
                selectingAOI = false;
                activeStrip().setAOI(AOI);
                update();
                this.Text = AOI.ToString();

            }
        }

        private void DataForm2_Paint(object sender, PaintEventArgs e)
        {
            if (selectingAOI)
            {

            }
        }

        private void addImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addFile();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            activeStrip().image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            activeStrip().update();
            update();
        }

        private void saveGraphToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter = "PNG Image File|(*.png)";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.SaveImage(saveFileDialog1.FileName, ChartImageFormat.Png);
            }
        }

        private void splitContainer3_Panel2_Paint(object sender, PaintEventArgs e)
        {
 
        }

        private void enableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "CSV / Excel compatible|(*.csv)";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            String output = "";
            double[] vals = activeStrip().area.getSpectrum();
            
            output = String.Join("\n", vals.Select(num => num.ToString()));
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                File.WriteAllText(saveFileDialog1.FileName, output);

        }

        private void displayToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void enableToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            if (enableToolStripMenuItem.Checked)
            {
                detector = new PeakDetector(activeStrip().area.getSpectrum());
                displayToolStripMenuItem.Enabled = true;
            }
            else
            {
                displayToolStripMenuItem.Checked = false;
                displayToolStripMenuItem.Enabled = false;
            }
        }

        private void dispPeaks()
        {
            detector.detPeaks();
            double[] spec = activeStrip().area.getSpectrum();
            int[] peaks = detector.getPeakLocs();
            Series s = new Series("Peaks");
            s.ChartType = SeriesChartType.Point;
            s.MarkerStyle = MarkerStyle.Cross;
            s.MarkerSize = 10;
            foreach(int p in peaks)
            {
                s.Points.AddXY((double) p / (double)specLength, spec[p]);
            }
            chart1.Series.Add(s);
            chart1.Update();
            Tuple<int, double>[] ts = detector.getIntegrals();
            rfList.Items.Clear();
            Series s2 = new Series("Peak Bounds");
            s2.ChartType = SeriesChartType.Point;
            s2.MarkerStyle = MarkerStyle.Square;
            s2.MarkerSize = 5;
            s2.MarkerColor = Color.OrangeRed;
            foreach (Peak p in detector.keyPeaks)
            {
                s2.Points.AddXY(((double)p.left / (double)specLength), spec[p.left]);
                s2.Points.AddXY(((double)p.right / (double)specLength), spec[p.right]);

            }
            chart1.Series.Add(s2);
            chart1.Update();
            double sum = 0;
            foreach(var t in ts)
            {
                sum += t.Item2;
            }
            foreach (Tuple<int,double> t in ts)
            {
                string[] strs = { (Math.Round((double)t.Item1*100 / (double) specLength)/100).ToString(), (Math.Round(t.Item2*1000/sum)/10).ToString()+"%" };
                ListViewItem item = new ListViewItem( strs );
                rfList.Items.Add(item);
            }


        }
        private void buildBaseline()
        {
            detector = new PeakDetector(activeStrip().area.getSpectrum());

            Baseline inp = detector.baseline;
                Series s = new Series("Baseline");
                s.ChartType = SeriesChartType.FastLine;
                for (int x = 1; x < specLength - 1; x++)
                {
                    double xVal = (double)x / (double)specLength;
                    s.Points.AddXY(xVal, inp.at(x));
                }
                chart1.Series.Add(s);
                chart1.Update();
                Series s2 = new Series("Low Points");
                s2.ChartType = SeriesChartType.Line;
                int[] keypts = detector.getLowpoints();
                double[] spec = activeStrip().area.getSpectrum();
                foreach (int pt in keypts)
                {
                    s2.Points.AddXY((double)pt / (double)specLength, spec[pt]);
                }
                chart1.Series.Add(s2);
                chart1.Update();
            

        }
        private void displayToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
        if (displayToolStripMenuItem.Checked)
        {
                buildBaseline();
            }
            else
            {
                chart1.Series.Clear();
                updateGraph();
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {
            

        }

        private void addPeakButton_Click(object sender, EventArgs e)
        {
            if (addPeakButton.Checked)
            {
                Action = MouseAction.None;
            }
            else
            {
                Action = MouseAction.AddPeak;
            }
        }

        private void removePeakButton_Click(object sender, EventArgs e)
        {
            if (removePeakButton.Checked)
            {
                Action = MouseAction.None;
            }
            else
            {
                Action = MouseAction.DelPeak;
            }
        }

        private void chart1_MouseClick(object sender, MouseEventArgs e)
        {
            /*
            var chartArea = chart1.ChartAreas[0];
            var x = chartArea.AxisX.PixelPositionToValue(e.X);
            var y = chartArea.AxisY.PixelPositionToValue(e.Y);
            MessageBox.Show(x.ToString() + y.ToString());
    */    
    }
    }
}
