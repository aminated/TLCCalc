using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.IntegralTransforms;
namespace TLCCalc
{
    public static class Tools
    {
        public static double clamp(double x, double min, double max)
        {
            if (x > max)
                return max;
            if (x < min)
                return min;
            return x;
        }
    }
    
    interface SeriesCorrector
    {
        double[] correct(double[] input);
    }
    class MultiCorrector : SeriesCorrector
    {
        List<SeriesCorrector> pipeline;
        public MultiCorrector()
        {
            pipeline = new List<SeriesCorrector>();
        }
        public MultiCorrector(SeriesCorrector c)
        {
            pipeline = new List<SeriesCorrector>();
            pipeline.Add(c);
        }
        public MultiCorrector(List<SeriesCorrector> p)
        {
            pipeline = p;
        }
        public double [] correct(double[] input)
        {
            double[] data = input;
            foreach(SeriesCorrector s in pipeline)
            {
                data = s.correct(data);
            }
            return data;
            
        }
        public MultiCorrector then(SeriesCorrector n)
        {
            List<SeriesCorrector> pl = new List<SeriesCorrector>(pipeline);
            pl.Add(n);
            return new MultiCorrector(pl);
        }
    }

    class DynamicRangeCorrector : SeriesCorrector
    {
        public double[] correct(double [] input)
        {

            double low = 999999999;
            double high = -999999999;
            foreach(double num in input)
            {
                if (low > num) low = num;
                if (high < num) high = num;
            }
            double[] output = new double[input.Length];
            for(int i = 0; i < input.Length; i++)
            {
                output[i] = (input[i] - low) / (high - low);
            }
            return output;

        }
    }
    
    class AverageCorrector : SeriesCorrector
    {
        int window = 1;
        public AverageCorrector(int window) {
            this.window = window;
        }
        int clamp(int value, int min, int max) {
            if (value > max) return max;
            if (value < min) return min;
            return value;
        }

        public double[] correct(double[] spec)
        {
            int len = spec.Length;
            double[] newspec = new double[len];
            for (int x = 0; x < len; x++) {
                double sum = 0;
                double denom = 0;
                for (int i = clamp(x - window, 0, len - 1); i < clamp(x + window, 0, len-1); i++)
                {
                    sum += spec[i];
                    denom += 1;
                }
                newspec[x] = sum / denom;
            }
            return newspec;
        }
    } 
    /*
    public class FourierCorrector : SeriesCorrector
    {
        double maxFreqs, minFreqs;
        FourierCorrector(double max_freqs, double min_freqs = 0)
        {
            maxFreqs = max_freqs;
            minFreqs = min_freqs;
        }
    }
    */
}
