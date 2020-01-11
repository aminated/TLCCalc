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

        }

        private void splitContainer3_Panel2_Paint(object sender, PaintEventArgs e)
        {
 
        }

        private void enableToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
