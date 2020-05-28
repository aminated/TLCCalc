using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.LinearRegression;
using MathNet.Numerics;
using System.Diagnostics;
using Interpolation;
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
    // Grades Peak objects by the stage of processing they are in. 
    // Defined: peak location has been determined.
    // PromFound: peak prominence has been evaluated.
    // EdgeFound: Basic dividing edge between peaks found
    // EdgeRefined: Edge has been limited to where it touches or approaches baseline. 
    public enum Stage
    {
        Defined,
        PromFound,
        EdgeFound,
        EdgeRefined
    };
    public class Peak : Pt, IComparable<Peak>
    {
        public Stage st;
        public double prominence;
        public int isolation = 1;
        public int left;
        public int right;
        private int forceLeft = -1;
        private int forceRight = -1;
        public int Left
        {
            get {
                if (forceLeft > 0)
                {
                    return forceLeft;
                }
                else
                {
                    return left;
                }
                }
            set
            {
                forceLeft = value;
            }
        }
        public int Right
        {
            get
            {
                if (forceRight > 0)
                {
                    return forceRight;

                }
                else
                {
                    return right;

                }
            }
            set
            {
                forceRight = value;
            }
        }
        public int CompareTo(Peak p)
        {
            return this.location.CompareTo(p.location);
        }
        public Peak parent = null;
        public Peak(int loc): base(loc)
        {
            st = Stage.Defined;
            prominence = 0;
            left = loc-1;
            right = loc+1;
            parent = null;
        }
        public Peak(Pt point) : base(point.location)
        {
            st = Stage.Defined;
            prominence = 0;
            left = location - 1;
            right = location + 1;
            parent = null;
        }
        public bool inBounds(int x)
        {
            return x > this.Left && x < this.Right;
        }
    }
    public interface Baseline
    {
        void addPoint(Pt p);
        double at(int x);
        
    }
    // A Baseline is a curve defined by a set of low points. 
    // Currently, it interpolates between the points using a cubic spline. 
    public class SplineBaseline : Baseline
    {
        public double[] spec;
        public SortedList<int, Pt> lowPoints;
        protected SplineInterpolator interpolator;
        protected QuadraticBaseline fit;
       
        private void buildInterpolator()
        {
            if(lowPoints.Count < 2)
            {
                throw new Exception("Not enough points to initialize spline");
            }
            Dictionary<double, double> points = new Dictionary<double, double>();
            foreach(KeyValuePair<int, Pt> pair in lowPoints)
            {
                points.Add(pair.Key, spec[pair.Key]);
            }
            points.Add(0, fit.at(0));
            points.Add(spec.Length+1, fit.at(spec.Length));
            interpolator = new SplineInterpolator(points);
        }
        public SplineBaseline(double[] spec)
        {
            this.spec = spec;
            this.fit = new QuadraticBaseline(spec);
            lowPoints = new SortedList<int, Pt>();

        }
        public void addPoint(Pt point)
        {
            lowPoints.Add(point.location, point);
            fit.addPoint(point);
            if(lowPoints.Count > 2)
            {
                buildInterpolator();
            }
        }

        public double at(int x)
        {
            return interpolator.GetValue(x);
        }
    }
    public class FlatBaseline : Baseline
    {
        public void addPoint(Pt p)
        {
            // Do nothing.
        }
        public double at(int x)
        {
            return 0.0;
        }
    }
    public class QuadraticBaseline : Baseline
    {
        public double[] spec;
        public SortedList<int, Pt> lowPoints;
        Polynomial p;
        public int degree = 2;
        public QuadraticBaseline(double[] spec)
        {
            lowPoints = new SortedList<int, Pt>();
            this.spec = spec;
        }
        public QuadraticBaseline(double[] spec, int degree)
        {
            lowPoints = new SortedList<int, Pt>();

            this.spec = spec;
            this.degree = degree;
        }
        void buildInterpolator()
        {
            List<double> xvals = new List<double>();
            List<double> yvals = new List<double>();

            foreach (KeyValuePair<int, Pt> pair in lowPoints)
            {
                xvals.Add(pair.Key);
                yvals.Add(spec[pair.Key]);
            }
            p = Polynomial.Fit(xvals.ToArray(), yvals.ToArray(), degree);

        }
        public double at(int x)
        {
            return p.Evaluate(x);
        }
        public void addPoint(Pt point)
        {
            lowPoints.Add(point.location, point);
            if (lowPoints.Count >= 3)
            {
                buildInterpolator();
            }
        }


    }

    public class PeakDetector
    {
        public List<Peak> peaks;
        public List<Peak> lowPoints;
        public List<Peak> lowKeypoints;
        public List<Peak> keyPeaks;
        public SortedList<double, Peak> peaksByHeight = new SortedList<double, Peak>();
        public SortedList<double, Peak> peaksByProminence = new SortedList<double, Peak>();
        public SortedList<double, Peak> lowByProminence = new SortedList<double, Peak>();
        public SortedList<double, Peak> lowByIsolation = new SortedList<double, Peak>();
        
        public int lowPointThreshold = 4;
        public int peakNumThreshold = 8;
        public double peakProminenceThreshold = 0.20;
        public double[] spec;
        public Baseline baseline;

        public int leftBound = 0;
        public int rightBound;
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
        public Random rand = new Random();

        // Determine peak prominence.
        public void detPeak(Peak p, bool positive = true)
        {
            Debug.Assert(p.st == Stage.Defined);
            int mLeft = 1;
            int mRight = 1;
            int left = p.location , right = p.location;
            bool stopLeft = false;
            bool edgeLeft = false;
            bool stopRight = false;
            bool edgeRight = false;
            while(!(stopLeft && stopRight))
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
                    stopLeft = spec[left] < spec[p.location] || edgeLeft;
                    stopRight = spec[right] < spec[p.location] || edgeRight;
                }
                
                if(left > 0 && !stopLeft) { mLeft += 1; }
                if(right < spec.Length-1 && !stopRight ) { mRight += 1; }
                if(left == 0 && right == spec.Length - 1)
                {
                    break;
                }
            }
            double lVal = spec[left];
            double rVal = spec[right];
            int leftIsolation = 1,
                rightIsolation = 1;
            double leftProminence = 1,
                rightProminence = 1;
            if (positive)
            {
                leftProminence = spec[p.location] - spec[getDividingMin(p, new Pt(left))];
                rightProminence = spec[p.location] - spec[getDividingMin(p, new Pt(right))] ;
                leftIsolation = p.location - left;
                rightIsolation = right - p.location;
            }
            else
            {
                leftProminence = spec[getDividingMax(p, new Pt(left))] - spec[p.location];
                rightProminence = spec[getDividingMax(p, new Pt(right))] - spec[p.location];
                leftIsolation = p.location - left;
                rightIsolation = right - p.location;

            }
            if (edgeLeft)
            {
                p.isolation = rightIsolation;
                p.prominence = rightProminence;
            }
            if (edgeRight)
            {
                p.isolation = leftIsolation;
                p.prominence = leftProminence;
            }
            if (!(edgeRight || edgeLeft))
            {
                p.isolation = Math.Min(leftIsolation, rightIsolation);
                p.prominence = Math.Min(rightProminence, leftProminence);
            }
            /*
            if (stopLeft)
            {
                p.isolation = mLeft;
                p.prominence = positive ? (spec[p.location] - spec[getDividingMin(p, new Pt(left))]) :
                    (spec[getDividingMax(p, new Pt(left))] - spec[p.location]);
            }
            if (stopRight)
            {
                p.isolation = mRight;
                p.prominence = positive ? (spec[p.location] - spec[getDividingMin(p, new Pt(left))]) :
                    (spec[getDividingMax(p, new Pt(left))] - spec[p.location]);
            }
            */
            if (positive) {
                var noise = rand.NextDouble() / 1000;

                peaksByProminence.Add(p.prominence + noise, p);
            }
            else
            {
                // Hack to avoid problems with duplicate keys
                var noise = rand.NextDouble() / 1000;
                lowByIsolation.Add(p.isolation + noise, p);
                lowByProminence.Add(p.prominence + noise, p);
            }
            p.st = Stage.PromFound;

            
        }

        public void getBoundary(Peak p, bool positive = true)
        {
            Debug.Assert(p.st == Stage.PromFound);
            int mLeft = 1;
            int mRight = 1;
            int left = p.location, right = p.location;
            bool stopLeft = false;
            bool edgeLeft = false;
            bool stopRight = false;
            bool edgeRight = false;
            while (!(stopLeft && stopRight))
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

            }
            p.st = Stage.EdgeFound;
        }
        int dist(int a, int b)
        {
            return Math.Abs(a - b);
        }
        public void findDividingEdges(Peak p, List<Peak> peaks)
        {
            int closestLeft = leftBound;
            int closestRight = rightBound;
            foreach(Peak c in peaks){
                if (c.location < p.location && dist(closestLeft,p.location) > dist(c.location, p.location)){
                    closestLeft = c.location;
                }
                if (c.location > p.location && dist(closestRight, p.location) > dist(c.location, p.location))
                {
                    closestRight = c.location;
                }
            }
            p.left = getDividingMin(new Pt(closestLeft), p);
            p.right = getDividingMin(new Pt(closestRight), p);
            p.st = Stage.EdgeFound;

        }
        // Determines peak edges based on closeness to baseline
        // Precondition: peak must have edges defined 
        public void refineBoundary(Peak p, Baseline b, double tolerance)
        {
            Debug.Assert(p.st == Stage.EdgeFound);
            bool stopLeft = false;
            bool stopRight = false;
            bool edgeLeft = false;
            bool edgeRight = false;
            int leftBound = p.left;
            int rightBound = p.right;
            p.left = p.location-1;
            p.right = p.location+1;
            while(!(stopRight && stopLeft))
            {
                edgeRight = p.right == spec.Length - 1;
                edgeLeft = p.left == 0;
                stopLeft = edgeLeft || Math.Abs(spec[p.left] - b.at(p.left)) < tolerance;
                stopRight = edgeRight || Math.Abs(spec[p.right] - b.at(p.right)) < tolerance;
                stopLeft |= p.left < leftBound;
                stopRight |= p.right > rightBound;
                if (!stopLeft) p.left -= 1;
                if (!stopRight) p.right += 1;
            }
        }

        public Tuple<int,double>[] getIntegrals()
        {
            List<Tuple<int, double>> l = new List<Tuple<int, double>>();
            foreach(Peak p in keyPeaks)
            {
                double integral = 0.0;
                for(int i=p.left; i < p.right; i++)
                {
                    integral += spec[i] - baseline.at(i);
                }
                l.Add(new Tuple<int, double>(p.location, integral));
            }
            return l.ToArray();
        }
        
        public void sortPeaks(List<Peak> l, bool ascending = true)
            {
                
            }
        public int[] getPeakLocs()
        {
            List<int> locs = new List<int>();
            foreach(Peak p in keyPeaks)
            {
                locs.Add(p.location);
            }
            locs.Sort();
            return locs.ToArray();
        }
        /* Instructs the detector to add or remove the most prominent peak at the location.
         * The bias setting determines how much prominence is valued compared to the distance to the peak.
         */
        public void changePeaks(double peakX, bool add = true, double bias = 0.01)
        {
            double maxScore = -100;
            Peak bestPeak = null;
            List<Peak> peakList = null;
            if (add) { peakList = peaks; }
            else { peakList = keyPeaks; }
            foreach(Peak p in peakList)
            {
                double score = bias*p.prominence - Math.Pow(((double)p.location / (double)spec.Length) - peakX, 2);
                if(score > maxScore)
                {
                    bestPeak = p;
                    maxScore = score;
                }
            }
            if (add)
            {
                if (!keyPeaks.Contains(bestPeak))
                {
                    keyPeaks.Add(bestPeak);
                }
            }
            else
            {
                keyPeaks.Remove(bestPeak);
            }
            keyPeaks.Sort();
            detBounds();
        }
        public void detPeaks()
        {
            // Stage 4: Determine most important peaks. 
            int nPeaks = peaksByProminence.Count;
            for (int i = 0; i < peakNumThreshold; i++)
            {
                KeyValuePair<double, Peak> pair = peaksByProminence.ElementAt(nPeaks - i - 1);
                if (pair.Value.prominence < peakProminenceThreshold)
                {
                    continue;
                }
                keyPeaks.Add(pair.Value);
                keyPeaks.Sort();
            }
            // Stages 5+6: determine peak boundaries.
            detBounds();
        }

        private void detBounds()
        {
            // Stage 5: Get coarse bounds for all peaks.

            foreach (Peak p in keyPeaks)
            {
                findDividingEdges(p, keyPeaks);
            }
            // Stage 6: Get fine bounds for all peaks.
            foreach (Peak p in keyPeaks)
            {
                refineBoundary(p, baseline, 0.03);
            }
        }

        public int[] getLowpoints()
        {
            List<int> pts = new List<int>();
            foreach(var pt in lowKeypoints)
            {
                pts.Add(pt.location);
            }
            pts.Sort();
            return pts.ToArray();
        }

        public PeakDetector(double[] spectrum, double peakProminenceThreshold = 0.20, int lowPointThreshold = 4, int peakNumThreshold = 8)
        {
            this.peakProminenceThreshold = peakProminenceThreshold;
            this.lowPointThreshold = lowPointThreshold;
            this.peakNumThreshold = peakNumThreshold;
            lowKeypoints = new List<Peak>();
            keyPeaks = new List<Peak>();
            //baseline = new SplineBaseline(spectrum);
            baseline = new QuadraticBaseline(spectrum);
            spec = spectrum;
            // Stage 1: Identify ALL local min and max points
            lowPoints = getLocalMins();
            peaks = getLocalMaxes();
            rightBound = spec.Length;
            // Stage 2: Rank all local min and max points by prominence and isolation
            foreach(Peak p in peaks)
            {
                detPeak(p);
            }
            foreach(Peak p in lowPoints)
            {
                detPeak(p, false);
            }
            // Stage 3: Generate baseline by adding most isolated low points. 
            // Sorting points by isolation helps generate the most even distribution. 
            int lows = lowByProminence.Count;
            for(int i = 0; i < lowPointThreshold; i++)
            {
                KeyValuePair<double, Peak> pair = lowByIsolation.ElementAt(lows-i-1);
                //KeyValuePair<double, Peak> pair = lowByProminence.ElementAt(lows-i-1);
                lowKeypoints.Add(pair.Value);
                baseline.addPoint(pair.Value);
            }
            // Further stages: in function detPeaks(), optional. 

 
        }

       

    }
}
