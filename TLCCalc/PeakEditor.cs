using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TLCCalc
{
    // Lightweight class of tools for modifying a collection of peaks. 
    public class PeakEditor
    {
        public List<Peak> peaks;
        double[] spec;
        public PeakEditor(double[] spec, List<Peak> peaks) {
            this.spec = spec;
            this.peaks = new List<Peak>(peaks);
        }
        public void sortPeaks()
        {

        }
        bool isEdgePeak(Peak p, bool right = true)
        {
            var edgeLeft = true;
            var edgeRight = true;

            foreach(Peak p2 in peaks)
            {
                edgeLeft &= p.location <= p2.location;
                edgeRight &= p.location >= p2.location;
            }
            return right ? edgeRight : edgeLeft;
        }

        //PRECONDITION: p may not be an edge peak in the chosen direction. 
        Peak findNeighoringPeak(Peak p, bool right = true)
        {
            Peak neighborRight = null;
            Peak neighborLeft = null;
            int locLeft = 0;
            int locRight = int.MaxValue;

            foreach(Peak p2 in peaks)
            {
                if(p2.location < p.location && p2.location > locLeft)
                {
                    neighborLeft = p2;
                    locLeft = p2.location;
                }
                if (p2.location > p.location && p2.location < locRight)
                {
                    neighborRight = p2;
                    locRight = p2.location;
                }

            }
            return right ? neighborRight : neighborLeft;
        }
        int getDividingMin(Pt a, Pt b)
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
        int findMax(int left, int right)
        {
            int lmax = -1;
            double vmax = -1;
            for(int i = left; i <= right; i++)
            {
                if(spec[i] > vmax)
                {
                    lmax = i;
                    vmax = spec[i];
                }
            }
            return lmax;
        }
        Peak findPeakByBoundary(int left, int right)
        {
            Peak topPeak = null;
            double topHeight = 0;
            foreach(Peak p in peaks)
            {
                if(p.location >= left && p.location <= right)
                {
                    if(spec[p.location] > topHeight)
                    {
                        topHeight = spec[p.location];
                        topPeak = p;
                    }
                }
            }
            return topPeak;
        }
        // PRECONDITION: area must be empty of peaks.
        Peak createPeak(int left, int right)
        {
            Peak p = new Peak(findMax(left, right));
            p.Left = left;
            p.Right = right;
            foreach(Peak p2 in peaks)
            {
                if(p2.location < p.location && p2.Right > p.Left)
                {
                    p2.Right = p.Left;
                }
                if (p2.location > p.location && p2.Left < p.Right)
                {
                    p2.Left = p.Right;
                }
            }
            peaks.Sort();

            return p;
        }

        public void deletePeaks(int left, int right)
        {
            List<Peak> toRemove = new List<Peak>();
            foreach (Peak p in peaks)
            {
                if (p.location >= left && p.location <= right)
                {
                    toRemove.Add(p);
                }
            }
            foreach(Peak p in toRemove)
            {
                peaks.Remove(p);

            }
            peaks.Sort();
        }

        // Add a peak by its boundary, or redraw an existing peak's boundary.
        public void addPeak(int left, int right)
        {
                Peak highest = findPeakByBoundary(left, right);
            if (highest != null)
            {
                deletePeaks(left, right);

                highest.Left = left;
                highest.Right = right;
                peaks.Add(highest);
            }
            else
            {
                highest = createPeak(left, right);
                peaks.Add(highest);
            }
            peaks.Sort();
        }
        public void sepPeak(int cutLine)
        {
            Peak p = null;
            foreach(Peak p2 in peaks)
            {
                if (cutLine > p2.Left && cutLine < p2.Right)
                    p = p2;
            }
            if(cutLine >= p.location)
            {
                Peak p3 = new Peak(findMax(cutLine, p.Right));
                p3.Left = cutLine;
                p3.Right = p.Right;
                p.Right = cutLine-1;
                peaks.Add(p3);

            }
            else
            {
                Peak p3 = new Peak(findMax(p.Left, cutLine));
                p3.Left = p.Left;
                p3.Right = cutLine;
                p.Left = cutLine + 1;
                peaks.Add(p3);
            }
            peaks.Sort();
        }
        Peak findNearest(int target)
        {
            int distNearest = int.MaxValue;
            Peak nearest = null;
            foreach(Peak p in peaks)
            {
                if (Math.Pow(p.location - target,2) < distNearest){
                    nearest = p;
                    distNearest = (int)Math.Pow(p.location - target, 2);
                } 
            }
            return nearest;
        }
        public void delNearest(int target)
        {
            peaks.Remove(findNearest(target));
        }
        void sep2Peaks(Peak fst, Peak snd)
        {

        }
        public Tuple<int,double>[] getIntegrals(Baseline baseline)
        {
            List<Tuple<int, double>> l = new List<Tuple<int, double>>();
            foreach (Peak p in peaks)
            {
                double integral = 0.0;
                for (int i = p.Left; i < p.Right; i++)
                {
                    integral += spec[i] - baseline.at(i);
                }
                l.Add(new Tuple<int, double>(p.location, integral));
            }
            return l.ToArray();
        }
        public int[] getPeakLocs()
        {
            List<int> locs = new List<int>();
            foreach (Peak p in peaks)
            {
                locs.Add(p.location);
            }
            locs.Sort();
            return locs.ToArray();
        }
        /*
        void sepPeak()
        */
        public void mergePeaks(int left, int right)
        {
            Peak highest = findPeakByBoundary(left, right);
            int leftmost = 9999999;
            int rightmost = -9999999;
            foreach(Peak p in peaks)
            {
                if(p.location >= left && p.location <= right)
                {
                    if(leftmost > p.Left)
                    {
                        leftmost = p.Left;
                    }
                    if(rightmost < p.Right)
                    {
                        rightmost = p.Right;
                    }
                }


            }
            highest.Left = leftmost;
            highest.Right = rightmost;
            deletePeaks(left, right);
            peaks.Add(highest);
            peaks.Sort();
        }
        /*
        private void detBounds()
        {
            // Stage 5: Get coarse bounds for all peaks.

            foreach (Peak p in peaks)
            {
                findDividingEdges(p, peaks);
            }
            // Stage 6: Get fine bounds for all peaks.

        }
        */
        /*
        public void refineBounds(Baseline bl)
        {
            foreach (Peak p in peaks)
            {
                refineBoundary(p, baseline, 0.03);
            }
        }
        */
    }
}
