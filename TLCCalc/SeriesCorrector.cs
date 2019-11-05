using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.IntegralTransforms;
namespace TLCCalc
{   
    interface SeriesCorrector
    {
        float[] correct(float[] input);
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
        public float [] correct(float[] input)
        {
            float[] data = input;
            foreach(SeriesCorrector s in pipeline)
            {
                data = s.correct(data);
            }
            return data;
        }
        public MultiCorrector then(SeriesCorrector n)
        {
            List<SeriesCorrector> pl = new List<SeriesCorrector>(pipeline);
            return new MultiCorrector(pl);
        }
    }

    class DynamicRangeCorrector : SeriesCorrector
    {
        public float[] correct(float [] input)
        {

            float low = 999999999;
            float high = -999999999;
            foreach(float num in input)
            {
                if (low > num) low = num;
                if (high < num) high = num;
            }
            float[] output = new float[input.Length];
            for(int i = 0; i < input.Length; i++)
            {
                output[i] = (input[i] - low) / (high - low);
            }
            return output;

        }
    }
    /*
    public class FourierCorrector : SeriesCorrector
    {
        float maxFreqs, minFreqs;
        FourierCorrector(float max_freqs, float min_freqs = 0)
        {
            maxFreqs = max_freqs;
            minFreqs = min_freqs;
        }
    }
    */
}
