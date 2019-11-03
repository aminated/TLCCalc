using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
namespace TLCCalc
{   
    public class TLCProject
    {
        public List<TLCStrip> strips;
        public String locationDir;
        public String name;
        public Dictionary<String, TLCStrip> stripsByName { get; private set; }
        void makeDefaultDir()
        {
            String homeDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

            for (int x = 0; x < 99; x++)
            {
                String path = homeDir + "\\project" + x.ToString();
                if (!File.Exists(path))
                {
                    name = "project" + x.ToString();
                    makeDir(path);
                    break;
                }
            }
        }
        TLCStrip add(String fileName)
        {
            TLCStrip strip = new TLCStrip(fileName);
            strips.Add(strip);
            stripsByName.Add(strip.name, strip);
            return strip;
        }
        void makeDir(String path)
        {
            locationDir = path;
            Directory.CreateDirectory(locationDir);
        }
        public TLCProject()
        {
            strips = new List<TLCStrip>();
            stripsByName = new Dictionary<String, TLCStrip>();
        }
        public TLCProject(String imgName)
        {
            strips = new List<TLCStrip>();

            stripsByName = new Dictionary<String, TLCStrip>();
            makeDefaultDir();
            add(imgName);
        }


    }
    public class TLCStripSerializable
    {

    }
    public class TLCProjectSerializable
    {
        


    }
    enum Direction
    {
      UP,
      DOWN,
      LEFT,
      RIGHT

    };
    // Direct-access handle for getting and setting image pixels quickly. 
    public class FastPixelRef : IDisposable
    {
         
        Bitmap image;
        public byte[] pixels;
        public int width;
        public int height;
        public int bytes;
        BitmapData bmpData;
        public FastPixelRef(Bitmap img) 
        {
            image = img;
            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);
            bmpData =
                image.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite,
                image.PixelFormat);

            // Get the address of the first line.
            IntPtr ptr = bmpData.Scan0;

            // Declare an array to hold the bytes of the bitmap.
            bytes = Math.Abs(bmpData.Stride) * image.Height;
            pixels = new byte[bytes];

            // Copy the RGB values into the array.
            System.Runtime.InteropServices.Marshal.Copy(ptr, pixels, 0, bytes);

        }
        public FastPixelRef(Bitmap img, Rectangle rect)
        {
            image = img;
            bmpData =
                image.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadWrite,
                image.PixelFormat);

            // Get the address of the first line.
            IntPtr ptr = bmpData.Scan0;

            // Declare an array to hold the bytes of the bitmap.
            bytes = 3 * rect.Width * rect.Height;
            pixels = new byte[bytes];

            // Copy the RGB values into the array.
            System.Runtime.InteropServices.Marshal.Copy(ptr, pixels, 0, bytes);

        }
        public void Dispose()
        {
            // Copy the RGB values back to the bitmap
            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, bmpData.Scan0, bytes);

            // Unlock the bits.
            image.UnlockBits(bmpData);
        }
    

    }
   public class TLCAoi
    {
        Bitmap image;
        int width, height;
        byte[] pixels;
        ColorMetric metric;
        public Rectangle aoi;
        public TLCAoi(Bitmap img)
        {
            image = img;
            width = img.Width;
            height = img.Height;
            aoi = new Rectangle(0, 0, img.Width, img.Height);
            using (FastPixelRef pxlRef = new FastPixelRef(image))
            {
                pixels = new byte[pxlRef.bytes];
                pxlRef.pixels.CopyTo(pixels, 0);

            }
            metric = new BrightnessMetric();
        }
        public TLCAoi(Bitmap img, Rectangle aoi)
        {
            image = img;
            width = aoi.Width ;
            height = aoi.Height ;

            using (FastPixelRef pxlRef = new FastPixelRef(image, aoi))
            {
                pixels = new byte[pxlRef.bytes];
                pxlRef.pixels.CopyTo(pixels, 0);

            }
            metric = new BrightnessMetric();
        }
        Color getColor(int x, int y)
        {
            int offset = (y*width + x) * 3;
            return Color.FromArgb(pixels[offset],
                                  pixels[offset + 1],
                                  pixels[offset + 2]);


        }
        public float[] getSpectrum()
        {
            float[] output = new float[width];
            for(int x = 0; x < width; x++)
            {
                output[x] = getIntegralValue(x);
            }
            return output;

        }
        public float getIntegralValue(int offset)
        {
            Debug.Assert(offset < width);
            float sum = 0;
            float denom = height;
            for(int y = 0; y < height; y++)
            {
                sum += metric.measure(getColor(offset, y)) / denom;
            }
            return sum;

            
        }



    }
    public class TLCStrip
    {
        public String name { get; set; }
        public String fileName { get; private set; }
        public Bitmap image { get; private set; }
        public TLCAoi area;

        Rectangle aoi;
        public void update()
        {
            area = new TLCAoi(this.image);

        }
        public TLCStrip(String fileName)
        {
            this.name = Path.GetFileNameWithoutExtension(fileName);
            this.fileName = fileName;
            Bitmap img = new Bitmap(fileName);
            Bitmap clone = new Bitmap(img.Width, img.Height,
            System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            using (Graphics gr = Graphics.FromImage(clone))
            {
                gr.DrawImage(img, new Rectangle(0, 0, clone.Width, clone.Height));
            }
            this.image = clone;
            area = new TLCAoi(this.image);

        }
        
    }
}
