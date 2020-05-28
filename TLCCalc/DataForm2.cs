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
using Cursor = System.Windows.Forms.DataVisualization.Charting.Cursor;

namespace TLCCalc
{
    public partial class DataForm2 : Form, SettingsListener
    {
        int specLength;
        SettingsManager manager;
        SettingsForm settingsForm;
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
        public Color getImageSample(Point p)
        {
            Rectangle r = new Rectangle(p.X - 2, p.Y - 2, 4, 4);
            Rectangle imR = Rectangle.Round(GetRectangeOnImage(stripImage, r));
            double avgR = 0, avgG = 0, avgB = 0;
            int startx = activeStrip().area.aoi.X;
            int starty = activeStrip().area.aoi.Y;
            double denom = 0;
            for(int x=imR.X ; x<(imR.X+imR.Width) ; x++)
            {
                for (int y = imR.Y; y < (imR.Y + imR.Height); y++)
                {
                    
                    Color c = activeStrip().area.getColor(x-startx, y-starty);
                    avgR += c.R;
                    avgB += c.B;
                    avgG += c.G;
                    denom += 1;
                }

            }
            return Color.FromArgb((int) (avgR / denom), (int) (avgG / denom),(int) (avgB / denom));
        }
        public enum MouseAction
        {
            None,
            AddPeak,
            DelPeak,
            MergePeak,
            SepPeak
        };
        public bool selectingPeak = false;
        public double peakSelectionStart = 0.0;

        
        public void pickColor(Point pt)
        {
            
        }
        public void onSettingsUpdated(SettingsManager m)
        {
            DefaultMetric = m.Metric;
        }

        public Image iconBoundLeft;
        public Image iconBoundRight;
        public Image iconPeak;
        public string pathBoundLeft = "C:\\Users\\Amy\\redup.png";
        public string pathBoundRight = "C:\\Users\\Amy\\reddown.png";
        public string pathPeak = "C:\\Users\\Amy\\blueup.png";
        public bool SelectingPeak
        {
            get { return selectingPeak; }
            set {
                var area = chart1.ChartAreas[0];
                var cursor = area.CursorX;

                if (value)
                {
                    peakSelectionStart = cursor.Position;
                    //cursor.Position =;
                }
                else
                {
                    if(Action == MouseAction.AddPeak)
                    editor.addPeak((int) (cursor.SelectionStart * specLength), (int) (cursor.SelectionEnd* specLength));
                    if(Action == MouseAction.DelPeak)
                    {
                        editor.deletePeaks((int)(cursor.SelectionStart * specLength), (int)(cursor.SelectionEnd * specLength));
                    }
                    if(Action == MouseAction.MergePeak)
                    {
                        editor.mergePeaks((int)(cursor.SelectionStart * specLength), (int)(cursor.SelectionEnd * specLength));
                    }
                    peakSelectionStart = 0.0;
                    cursor.SelectionStart = double.NaN;
                    cursor.SelectionEnd = double.NaN;
                    dispPeaks();
                }
                selectingPeak = value;
            }
        }
        

        private MouseAction _action = MouseAction.None;
        public List<ToolStripButton> buttons = new List<ToolStripButton>();
        public void clearButtons()
        {
            foreach (var btn in buttons)
            {
                btn.Checked = false;
            }
            chart1.ChartAreas[0].CursorX.Position = Double.NaN;
        }
        public MouseAction Action
        {
            get
            {
                return _action;
            }
            set
            {
                if (value == MouseAction.AddPeak)
                {
                    clearButtons();
                    addPeakButton.Checked = true;

                    peakSelector = chart1.ChartAreas[0].CursorX;
                    //peakSelector.IsUserEnabled = true;
                    //peakSelector.IsUserSelectionEnabled = true;
                    peakSelector.LineWidth = 1;

                }
                if (value == MouseAction.DelPeak)
                {
                    clearButtons();
                    removePeakButton.Checked = true;
                }
                if (value == MouseAction.MergePeak)
                {
                    clearButtons();
                    mergePeakButton.Checked = true;
                }
                if (value == MouseAction.SepPeak)
                {
                    clearButtons();
                    sepPeakButton.Checked = true;


                }
                if (value == MouseAction.None)
                {
                    clearButtons();

                }
                _action = value;

            }
        }
        ColorMetric _defaultMetric = null;
        public ColorMetric DefaultMetric
        {
            get
            {
                if (_defaultMetric == null)
                    return new BrightnessMetric();
                else
                {
                    return _defaultMetric;
                }
            }
            set
            {
                _defaultMetric = value;
                recalcWithMetric(value);
            }
        }

        private void clearColorChecked()
        {

        }
        private void recalcWithMetric(ColorMetric m)
        {
            TLCAoi area = activeStrip().area;
            if (area != null)
            {
                area.metric = m;
                updateGraph();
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
        public PeakEditor editor;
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
        public void update()
        {
            Text = Project.name;

            TLCStrip strip = activeStrip();
            stripImage.Image = strip.image;
            stripImage.Update();
            updateGraph();

        }

        public void updateGraph()
        {
            activeStrip().area.metric = DefaultMetric;
            
            double[] spectrum = activeStrip().area.getSpectrum();
            specLength = spectrum.Length; 
            chart1.Series.Clear();
            Series s = new Series("Spectrum");
            s.ChartType = SeriesChartType.FastLine;

            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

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
        private void dispPeaks()
        {
            double[] spec = activeStrip().area.getSpectrum();
            int[] peaks = editor.getPeakLocs();
            List<Peak> peak_data = editor.peaks;
            Series s = new Series("Peaks");
            try
            {
                chart1.Series.Remove(chart1.Series.FindByName("Peaks"));
                chart1.Series.Remove(chart1.Series.FindByName("Peak Bounds"));

            }
            catch { }

            Tuple<int, double>[] ts = editor.getIntegrals(detector.baseline);
            double sum = 0;
            foreach (var t in ts)
            {
                sum += t.Item2;
            }

            s.ChartType = SeriesChartType.Point;
            s.MarkerStyle = MarkerStyle.None;
            s.MarkerColor = Color.Blue;
            s.MarkerSize = 20;
            foreach (Tuple<int, double> t in ts)
            {

                int p = t.Item1;
                double v = t.Item2;

                int idx = s.Points.AddXY((double)p / (double)specLength, spec[p]);
                string rF = ((double)p / (double)specLength).ToString("F2");
                string volume = (Math.Round(t.Item2 * 1000 / sum) / 10).ToString() + "%";
                string label = "";
                if (showRf.Checked)
                {
                    label = label + rF;
                }
                if(showRf.Checked && showVol.Checked)
                {
                    label = label + " | ";
                }
                if (showVol.Checked)
                {
                    label = label + volume;
                }
                s.Points[idx].Label = label;
                s.Points[idx].Font = new Font(s.Points[idx].Font.FontFamily, 11,
                s.Points[idx].Font.Style, s.Points[idx].Font.Unit);

                s.Points[idx].MarkerImage = "C:/Users/Amy/Pictures/blueup1.png";

            }
            chart1.Series.Add(s);
            chart1.Update();

            rfList.Items.Clear();
            Series s2 = new Series("Peak Bounds");
            chart1.Series.Remove(s2);

            s2.ChartType = SeriesChartType.Point;
            s2.MarkerStyle = MarkerStyle.Square;
            s2.MarkerSize = 5;
            s2.MarkerColor = Color.OrangeRed;
            
            s2.Color = Color.OrangeRed;
            foreach (Peak p in editor.peaks)
            {
                int ind = s2.Points.AddXY(((double)p.Left / (double)specLength) - 0.0001, spec[p.Left]);
                s2.Points[ind].IsEmpty = true;
                int idxl = s2.Points.AddXY(((double)p.Left / (double)specLength), spec[p.Left]);
                s2.Points[idxl].MarkerImage = pathBoundLeft;
                int idxr = s2.Points.AddXY(((double)p.Right / (double)specLength), spec[p.Right]);
                s2.Points[idxr].MarkerImage = pathBoundRight;
                ind = s2.Points.AddXY(((double)p.Right / (double)specLength), spec[p.Right]);
                s2.Points[ind].IsEmpty = true;
            }
            chart1.Series.Add(s2);
            chart1.Update();

            foreach (Tuple<int, double> t in ts)
            {
                string[] strs = { (Math.Round((double)t.Item1 * 100 / (double)specLength) / 100).ToString(), (Math.Round(t.Item2 * 1000 / sum) / 10).ToString() + "%" };
                ListViewItem item = new ListViewItem(strs);
                rfList.Items.Add(item);
            }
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
            greenPen.Width = 2.0F;

            // Set the DashCap to round.
            greenPen.DashCap = System.Drawing.Drawing2D.DashCap.Flat;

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
                Point topLeft = new Point(Math.Min(x, aoiCorner.X), Math.Min(y,aoiCorner.Y));
                Point botRight = new Point(Math.Max(x, aoiCorner.X), Math.Max(y, aoiCorner.Y));
                /*
                AOIRect = new Rectangle(aoiCorner.X,aoiCorner.Y, x-aoiCorner.X, y - aoiCorner.Y);
                AOI = Rectangle.Round(GetRectangeOnImage(stripImage, AOIRect));
                */
                AOIRect = new Rectangle(topLeft.X, topLeft.Y, botRight.X - topLeft.X, botRight.Y - topLeft.Y);
                AOI = Rectangle.Round(GetRectangeOnImage(stripImage, AOIRect));
                this.Text = AOI.ToString();
                stripImage.Invalidate();
            }
        }

        private void stripImage_MouseUp(object sender, MouseEventArgs e)
        {

            if (selectionUnlocked)
            {
                if(AOI.Width > 1) { 
                 selectingAOI = false;
                 activeStrip().setAOI(AOI);
                    activeStrip().area.metric = DefaultMetric;

                 update();
                 this.Text = AOI.ToString();
                }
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
                
            double[] spec = activeStrip().area.getSpectrum();
/*
            Series s2 = new Series("Low Points");
                s2.ChartType = SeriesChartType.Line;
                int[] keypts = detector.getLowpoints();
                foreach (int pt in keypts)
                {
                    s2.Points.AddXY((double)pt / (double)specLength, spec[pt]);
                    
                }
                
                chart1.Series.Add(s2);
                chart1.Update();
                */
            detector.detPeaks();
            editor = new PeakEditor(spec, detector.keyPeaks);
            /*
            foreach(DataPoint point in s.Points)
            {
                if (!xValInPeakBounds(point.XValue))
                {
                    point.IsEmpty = true;
                }
            }
            */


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

        // *** Peak selection and interactivity section *** ///
        
        Cursor peakSelector;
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
            if(Action == MouseAction.AddPeak)
            {
                detector.changePeaks(x);
            }
            if(Action == MouseAction.DelPeak)
            {
                detector.changePeaks(x, false);
            }
            if(Action!= MouseAction.None)
            {
                dispPeaks();
            }
            */

        }

        private void mergePeakButton_Click(object sender, EventArgs e)
        {
            if (mergePeakButton.Checked)
            {
                Action = MouseAction.None;
            }
            else
            {
                Action = MouseAction.MergePeak;
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void DataForm2_Load(object sender, EventArgs e)
        {
            ToolStripButton[] btns = { addPeakButton, removePeakButton, mergePeakButton, sepPeakButton };
            foreach(ToolStripButton btn in btns)
            {
                buttons.Add(btn);
            }
            manager = new SettingsManager();
            manager.addListener(this);
            settingsForm = new SettingsForm();
            settingsForm.Manager = manager;
            manager.addListener(settingsForm);
            settingsForm.Show();

        }

        private void chart1_Paint(object sender, PaintEventArgs e)
        {
            // Get chart area bounds.
            /*
            if(Action == MouseAction.AddPeak  || 
               Action == MouseAction.SepPeak) { 
            e.Graphics.SmoothingMode =
   System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Pen greenPen = new Pen(Color.Green);

            greenPen.Width = 2.0F;

            // Set the DashCap to round.
            greenPen.DashCap = System.Drawing.Drawing2D.DashCap.Round;

            
                    }
                    */
        }

        private void chart1_CursorPositionChanged(object sender, CursorEventArgs e)
        {
            
        }

        private void chart1_MouseDown(object sender, MouseEventArgs e)
        {
            if (Action == MouseAction.AddPeak || Action == MouseAction.MergePeak)
            {
                SelectingPeak = true;
            }


        }

        private bool xValInPeakBounds(double x)
        {
            bool inbounds = false;
            try
            {
                foreach (Peak p in editor.peaks)
                {
                    inbounds |= p.inBounds((int)(x * (double)specLength));
                }
            }
            catch { }
            return inbounds;
        }
        private void chart1_MouseUp(object sender, MouseEventArgs e)
        {
            if (Action == MouseAction.AddPeak || Action == MouseAction.MergePeak)
            {
                SelectingPeak = false;
            }
            if (Action == MouseAction.SepPeak)
            {
                var area = chart1.ChartAreas[0];
                var cursor = area.CursorX;
                editor.sepPeak((int)(cursor.Position * specLength));
                dispPeaks();
            }
            if(Action == MouseAction.DelPeak)
            {
                var area = chart1.ChartAreas[0];
                var cursor = area.CursorX;
                editor.delNearest((int)(cursor.Position * specLength));
                dispPeaks();
            }

        }

        private void chart1_MouseMove(object sender, MouseEventArgs e)
        {
            if (Action != MouseAction.None) 
            {
                var area = chart1.ChartAreas[0];
                var cursor = area.CursorX;

                cursor.Position = area.AxisX.PixelPositionToValue(e.X);
                if (SelectingPeak)
                {
                    double lower = Math.Min(peakSelectionStart, cursor.Position);
                    double higher = Math.Max(peakSelectionStart, cursor.Position);
                    cursor.SelectionStart = lower;
                    cursor.SelectionEnd = higher;
                }
            }
        }

        private void sepPeakButton_Click(object sender, EventArgs e)
        {
            if (sepPeakButton.Checked)
            {
                Action = MouseAction.None;
            }
            else
            {
                Action = MouseAction.SepPeak;
            }
        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void rfList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void showRf_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void showVol_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void colorVec_Click(object sender, EventArgs e)
        {

        }

        private void colorBrightness_Click(object sender, EventArgs e)
        {
            manager.ColorFiltering = false;
            //DefaultMetric = new BrightnessMetric();
        }

        private void colorRed_Click(object sender, EventArgs e)
        {
            manager.ColorFiltering = true;

            HueFilterMetric m = new HueFilterMetric(Color.Red);
            m.HueTolerance = 50;
            
        }

        private void colorGreen_Click(object sender, EventArgs e)
        {
            manager.ColorFiltering = true;

            //HueFilterMetric m = new HueFilterMetric( Color.FromArgb(47,99,83) );
            HueFilterMetric m = new HueFilterMetric(Color.Green);

            m.HueTolerance = 50;
            DefaultMetric = m;
        }

        private void colorYellow_Click(object sender, EventArgs e)
        {
            manager.ColorFiltering = true;

            HueFilterMetric m =  new HueFilterMetric(Color.FromArgb(243,212,90));
            m.HueTolerance = 10;
            DefaultMetric = m;
        }

        private void colorVecRed_Click(object sender, EventArgs e)
        {
            DefaultMetric = new ColorDirectionalMetric(ColorDistanceMetric.baselineFromAOI(activeStrip().area), Color.Red);
        }

        private void colorVecGreen_Click(object sender, EventArgs e)
        {
            DefaultMetric = new ColorDirectionalMetric(ColorDistanceMetric.baselineFromAOI(activeStrip().area), Color.Green);
        }

        private void colorVecYellow_Click(object sender, EventArgs e)
        {
            DefaultMetric = new ColorDirectionalMetric(ColorDistanceMetric.baselineFromAOI(activeStrip().area), Color.Yellow);
        }

        private void stripImage_Click(object sender, EventArgs e)
        {
          
        }

        private void pickColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manager.PickingColor = true;
        }

        private void stripImage_MouseClick(object sender, MouseEventArgs e)
        {
            if (manager.PickingColor)
            {
                manager.FilterColor = getImageSample(e.Location);
                manager.PickingColor = false;
            }
        }

        private void exportGraphAndAOIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var area = chart1.ChartAreas[0];
            double innerWidth = chart1.Width *  ((area.Position.Width * (1.0 / 100.0)) * (area.InnerPlotPosition.Width * (1.0 / 100.0))) +10;
            double innerHeight = chart1.Height * ((area.Position.Height * (1.0 / 100.0)) * (area.InnerPlotPosition.Height * (1.0 / 100.0))) +2;

            double innerX = (chart1.Width * (area.Position.X * (1.0/100.0))) + 
                ((chart1.Width * area.Position.Width * (1.0 / 100.0)) *  area.InnerPlotPosition.X * (1.0/100.0));
            double innerY = (chart1.Height * (area.Position.Y * (1.0 / 100.0))) +
                ((chart1.Height * area.Position.Height * (1.0 / 100.0)) * area.InnerPlotPosition.Y * (1.0/100.0));
            Rectangle innerBox = new Rectangle((int)innerX, (int)innerY, (int)innerWidth, (int)(innerHeight));

            double imageWidth = innerWidth;
            //double chartHeight = area.Position.Height * (1.0/100.0) * chart1.Height * area.Inner;

            double aoiScaleFactor =  (innerWidth-10) / activeStrip().area.width;
            
            double imageHeight = innerHeight + (activeStrip().area.height * aoiScaleFactor);
            double aoiHeight = activeStrip().area.height * aoiScaleFactor;

            Bitmap b = new Bitmap((int)imageWidth, (int)imageHeight);
            Bitmap chBmp = new Bitmap(chart1.Width, chart1.Height);
            //Bitmap chBmp = new Bitmap((int)innerWidth, (int)innerHeight);

            Bitmap aoi = activeStrip().image;

            Rectangle graphRect = new Rectangle(0, 0, chart1.Width, chart1.Height);
            Rectangle graphSourceRect = new Rectangle(0, 0, (int)innerWidth, (int)innerHeight);
            Rectangle aoiRect = new Rectangle(0, 0, (int)imageWidth, (int)aoiHeight);
            Rectangle graphDestRect = new Rectangle(0, (int)aoiHeight, (int)innerWidth, (int)innerHeight);
            chart1.DrawToBitmap(chBmp, graphRect);
            using(Graphics gr = Graphics.FromImage(b))
            {
                gr.DrawImage(chBmp, graphDestRect,innerBox, GraphicsUnit.Pixel);

                gr.DrawImage(aoi, aoiRect, activeStrip().area.aoi, GraphicsUnit.Pixel);
                
            }
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter = "PNG Image File|(*.png)";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                b.Save(saveFileDialog1.FileName);
            }

        }
    }
}
