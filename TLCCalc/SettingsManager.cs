using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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
        Bitmap rangeDisplay;
        // Color settings 
        ColorMetric metric = new BrightnessMetric();
        bool colorFiltering = false;
        bool pickingColor = false;
        Color filterColor = Color.Yellow;
        double colorTolerance = 30;
        double saturationCutoff = 0.01;
        double peakBoundThreshold = 0.005;
        // TODO: SeriesCorrector settings - smoothing?

        // Peak detecion settings
        double peakTheshold = 0.20;
        int peakCount = 8;
        int baselineCount = 4;


        // Tool functions:
        void generateRange()
        {
            Bitmap bmp = new Bitmap(360, 20);
            using(FastPixelRef img = new FastPixelRef(bmp) )
            {

            }
        }
        public SettingsManager()
        {
            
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
            foreach(SettingsListener l in listeners){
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
