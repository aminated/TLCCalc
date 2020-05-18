using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace TLCCalc
{
    public interface ColorMetric
    {
        // Measures the intensity of a single pixel of color. 
        // Returns a double in the range of 0.0-1.0.
        double measure(Color c);

    }
    public struct CVec
    {
        double R, G, B;
        public CVec(double r, double g, double b)
        {
            this.R = r;
            this.G = g;
            this.B = b;
        }
        public CVec(Color c)
        {
            this.R = c.R / 255.0;
            this.G = c.G / 255.0;
            this.B = c.B / 255.0;
        }
        public double abs()
        {
            return Math.Sqrt(R * R + G * G + B * B);
        }
        public double dot(CVec other)
        {
            return this.R * other.R + this.G * other.G + this.B * other.B;
        }
        public CVec scale(double a)
        {
            return new CVec(R * a, G * a, B * a);
        }
        public CVec projectOnto(CVec onto)
        {
            return onto.scale( this.dot(onto) / Math.Pow(onto.abs(),2) ) ;
        }
        public double projectAbsOnto(CVec onto)
        {
            return this.dot(onto) / onto.abs();
        }
        public static CVec operator- (CVec self, CVec other)
        {
            return new CVec(self.R - other.R, self.G - other.G, self.B - other.B);
        }
        public Color toColor()
        {
            return Color.FromArgb((int)(255 * R), (int)(255 * G), (int)(255 * B));
        }
        public static implicit operator Color(CVec vec) => vec.toColor();
        public static implicit operator CVec(Color c) => new CVec(c);

        public double distance(CVec other)
        {
            return (this - other).abs();
        }
    }
    public class BrightnessMetric : ColorMetric
    {
        public double measure(Color c)
        {
           return 1 - c.GetBrightness();
        }
    }
    public class HueFilterMetric : ColorMetric
    {
        ColorMetric metric;
        public double HueTolerance = 30;
        public double SaturationCutoff = 0.05;
        Color hue;
        public HueFilterMetric(Color hue)
        {
            metric = new BrightnessMetric();
            this.hue = hue;
        }
        public double measure(Color c)
        {
            float targetHue = hue.GetHue();
            float cHue = c.GetHue();
            float cSat = c.GetSaturation();
            if( ((Math.Abs((cHue - targetHue)) < HueTolerance) || (Math.Abs((cHue - targetHue)) > (360 - HueTolerance)) && cSat > SaturationCutoff))
            {
                return metric.measure(c);
            }
            else
            {
                return 0;
            }
        }
    }
    public class ColorDistanceMetric : ColorMetric
    {
        public CVec baseline;
        public ColorDistanceMetric(Color baseline)
        {
            this.baseline = new CVec(baseline);
        }
        public static Color baselineFromAOI(TLCAoi aoi)
        {
            double avgR = 0;
            double avgG = 0;
            double avgB = 0;
            double denom = aoi.width * aoi.height;
            for(int x = 0; x < aoi.width; x++)
            {
                for(int y=0; y< aoi.height; y++)
                {
                    Color c = aoi.getColor(x, y);
                    
                    avgR += c.R;
                    avgB += c.B;
                    avgG += c.G;
                }
            }
            avgR /= denom;
            avgB /= denom;
            avgG /= denom;
            return Color.FromArgb((int)(avgR), (int)(avgG), (int)(avgB) );
        }
        public double measure(Color c)
        {
            CVec cv = new CVec(c);
            return cv.distance(baseline);
        }
    }
    public class ColorDirectionalMetric : ColorMetric
    {
        CVec baseline;
        CVec filter;
        public ColorDirectionalMetric(Color baseline, Color filter)
        {
            this.baseline =  (CVec) baseline;
            this.filter = (CVec) filter;
        }
        public double measure(Color c)
        {
            CVec cv = c;
            CVec dir = c - baseline;
            double proj = dir.projectAbsOnto(filter);
            return proj;
        }
    }
    
    // Returns distance from color to black in the direction of the target color.
    public class ColorVectorMetric : ColorMetric
    {
        ColorMetric metric;

        Color r;
        CVec vec;
        public ColorVectorMetric(Color r)
        {
            this.r = r;
            vec = new CVec(r);
            metric = new BrightnessMetric();
        }
        public double measure(Color c)
        {
            CVec cv = new CVec(c);
            return cv.projectAbsOnto(vec) * metric.measure(c);

        }
    }
    /*
    class ColorDistanceMetric : ColorMetric
    {
        public ColorDistanceMetric(TLCAoi img)
        {
            for(x=0;x<img.)
        }
        public double measure(Color c)
        {

        }
    }
    */
}
