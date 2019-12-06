using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace TLCCalc
{
    interface ColorMetric
    {
        // Measures the intensity of a single pixel of color. 
        // Returns a float in the range of 0.0-1.0.
        float measure(Color c);

    }
    class BrightnessMetric : ColorMetric
    {
        public float measure(Color c)
        {
           return 1 - c.GetBrightness();
        }
    }
    /*
    class ColorDistanceMetric : ColorMetric
    {
        public ColorDistanceMetric(TLCAoi img)
        {
            for(x=0;x<img.)
        }
        public float measure(Color c)
        {

        }
    }
    */
}
