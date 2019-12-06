using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLCCalc
{
    public class Pt
    {
        public int location;
        public Pt(int loc)
        {
            location = loc;
        }
    }
    public class Peak : Pt
    {
        public double prominence;
        public int isolation = 1;
        public int left;
        public int right;
        public Peak parent = null;
        public Peak(int loc): base(loc)
        {
            
            prominence = 0;
            left = loc-1;
            right = loc+1;
            parent = null;
        }
        public Peak(Pt point) : base(point.location)
        {

            prominence = 0;
            left = location - 1;
            right = location + 1;
            parent = null;
        }
    }
    public class Baseline
    {
        public double[] spec;
        public List<Peak> lowPoints;
        public Baseline(double[] spec)
        {
            this.spec = spec;
        }
    }
    class PeakDetector
    {
        public List<Peak> peaks;
        public SortedList<double, Peak> peaksByHeight = new SortedList<double, Peak>();
        public SortedList<double, Peak> peaksByProminence = new SortedList<double, Peak>();

        public double[] spec;
        public double baseline;

        int getDividingMin(Pt a, Pt b)
        {
                Pt left = a.location < b.location ? a : b;
                Pt right = a.location < b.location ? b : a;
                int minPos= left.location;
                double minVal = spec[left.location];
                for(int i=left.location; i<right.location; i++)
                {
                    if(spec[i] < minVal) {
                        minPos = i;
                        minVal = spec[i];
                    }
                }
                return minPos;
        }
        int getDividingMax(Pt a, Pt b)
        {
            Pt left = a.location < b.location ? a : b;
            Pt right = a.location < b.location ? b : a;
            int minPos = left.location;
            double minVal = spec[left.location];
            for (int i = left.location; i < right.location; i++)
            {
                if (spec[i] < minVal)
                {
                    minPos = i;
                    minVal = spec[i];
                }
            }
            return minPos;
        }
        public List<Peak> getLocalMaxes()
        {
            List<Peak> outPeaks = new List<Peak>();
            for (int i = 1; i < spec.Length - 1; i++)
            {
                if (spec[i] > spec[i - 1] && spec[i] > spec[i + 1])
                {
                    outPeaks.Add(new Peak(i));
                }
            }
            return outPeaks;
        }
        public List<Peak> getLocalMins()
        {
            List<Peak> outPeaks = new List<Peak>();
            for (int i = 1; i < spec.Length - 1; i++)
            {
                if (spec[i] < spec[i - 1] && spec[i] < spec[i + 1])
                {
                    outPeaks.Add(new Peak(i));
                }
            }
            return outPeaks;
        }

        // Determine peak prominence.
        public void detPeak(Peak p, bool positive = true)
        {
            int mLeft = 1;
            int mRight = 1;
            int left = p.location , right = p.location;
            bool stopLeft = false;
            bool edgeLeft = false;
            bool stopRight = false;
            bool edgeRight = false;
            while(!(stopLeft || stopRight))
            {
                left = p.location - mLeft;
                edgeLeft = left == 0;
                right = p.location + mRight;
                edgeRight = right == spec.Length - 1;

                if (positive)
                {
                    stopLeft = spec[left] >= spec[p.location] || edgeLeft;
                    stopRight = spec[right] >= spec[p.location] || edgeRight;
                }
                else
                {
                    stopLeft = spec[left] <= spec[p.location] || edgeLeft;
                    stopRight = spec[right] <= spec[p.location] || edgeRight;
                }
                if(left > 0 && !stopLeft) { mLeft += 1; }
                if(right < spec.Length-1 ) { mRight += 1; }
                if(left == 0 && right == spec.Length - 1)
                {
                    break;
                }
            }
            if (stopLeft)
            {
                p.isolation = mLeft;
                p.prominence = positive ? getDividingMin(p, new Pt(left)) :
                    getDividingMax(p, new Pt(left));
            }
            if (stopRight)
            {
                p.isolation = mRight;
                p.prominence = positive ? getDividingMin(p, new Pt(right)) :
                    getDividingMax(p, new Pt(right));
            }

            
        }

        public void sortPeaks(List<Peak> l, bool ascending = true)
            {
                
            }
        PeakDetector(double[] spectrum)
        {
            spec = spectrum;
            
        }
       

    }
}
