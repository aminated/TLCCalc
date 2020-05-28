using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace TLCCalc
{
   
    public interface SettingsListener
    {
        /// <summary>
        /// Called whenever a setting changes. 
        /// </summary>
        /// <param name="s">The SettingsManager in which the setting was changed.</param>
        void onSettingsUpdated(SettingsManager s);
       
    }
    public class SettingsManager
    {
        // Tools:
        List<SettingsListener> listeners = new List<SettingsListener>();
        public bool autoRefresh = false;
        public Bitmap rangeDisplay;
        // Color settings 
        ColorMetric metric = new BrightnessMetric();
        bool colorFiltering = false;
        bool pickingColor = false;
        Color filterColor = Color.Yellow;
        double colorTolerance = 30;
        double saturationCutoff = 0.04;
        double peakBoundThreshold = 0.005;
        // TODO: SeriesCorrector settings - smoothing?
        
        // Peak detecion settings
        double peakTheshold = 0.20;
        int peakCount = 8;
        int baselineCount = 4;


        // Tool functions:
        void generateRange()
        {
            Bitmap bmp = new Bitmap(360, 50,
            System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            double hue = filterColor.GetHue();
            using (FastPixelRef img = new FastPixelRef(bmp) )
            {
                for(int x = 0; x < 360; x++)
                {
                    double lightness;
                    if (Program.modDistance(hue, x, 360.0) < colorTolerance)
                    {
                        lightness = 1.0;
                    }
                    else
                    {
                        lightness = 0.5;
                    }
                    Color c = Program.ColorFromHSV(x, 1.0, lightness);
                   for (int y = 0; y < 50; y++)
                    {

                        img.setColor(x, y, c);
                    }
                }
            }
            rangeDisplay = bmp;
        }
        public SettingsManager()
        {
            generateRange();
        }
        void buildMetric()
        {
            if (colorFiltering)
            {
                HueFilterMetric m = new HueFilterMetric(filterColor);
                m.HueTolerance = colorTolerance;
                m.SaturationCutoff = saturationCutoff;
                metric = m;
            }
            else
            {
                metric = new BrightnessMetric();
            }
        }

        // Public Functions Start:
        public void addListener(SettingsListener l)
        {
            listeners.Add(l);
        }
        public void dropListener(SettingsListener l)
        {
            listeners.Remove(l);
        }
        public void refresh()
        {
            generateRange();

            foreach (SettingsListener l in listeners){
                l.onSettingsUpdated(this);
            }
        }
        public void valueChanged()
        {

            if (autoRefresh)
                refresh();
        }

        public bool ColorFiltering
        {
            get
            {
                return colorFiltering;
            }
            set
            {
                colorFiltering = value;
                valueChanged();
            }
        }

        public Color FilterColor { get => filterColor; set { filterColor = value; valueChanged(); } }
        public double ColorTolerance { get => colorTolerance; set { colorTolerance = value; valueChanged(); } }
        public double SaturationCutoff { get => saturationCutoff; set { saturationCutoff = value; valueChanged(); } }
        public double PeakTheshold { get => peakTheshold; set {peakTheshold = value; valueChanged(); } }
        public int PeakCount { get => peakCount; set { peakCount = value; valueChanged(); } }
        public int BaselineCount { get => baselineCount; set { baselineCount = value; valueChanged(); } }
        public bool PickingColor { get => pickingColor; set { pickingColor = value; if (!value) { refresh(); } } }
        public ColorMetric Metric { get
            {
                buildMetric();
                return metric;
            }
            set
            {
                metric = value; valueChanged();
            }
        }


    }

}
