using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TLCCalc
{
    public partial class dataForm : Form
    {
        public dataForm()
        {
            InitializeComponent();
        }
        private TLCProject _project;
        public TLCProject Project
        {
            get { return _project; }
            set { _project = value; }

}
        List<String> imageList;
        public void generateListView()
        {
            imageList = new List<String>();
            foreach (TLCStrip strip in Project.strips)
            {
                imageList.Add(strip.name);
            }
            listBox1.Items.Clear();
            listBox1.Items.AddRange(imageList.ToArray());
            listBox1.SetSelected(0, true);
        }
        TLCStrip activeStrip()
        {
            String name = (String)listBox1.SelectedItems[0];
            TLCStrip strip = Project.stripsByName[name];
            return strip;
        }
        public void update()
        {
            Text = Project.name;

            TLCStrip strip = activeStrip();
            stripImage.Image = strip.image;

        }

        public void createProject()
        {

        }
        public void createProjectFromStrip()
        { 
            OpenFileDialog stripDialog = new OpenFileDialog();
            stripDialog.ShowDialog();
            String stripName = stripDialog.FileName;
            Project = new TLCProject(stripName);
            generateListView();
            update();

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void DataControlSettingsPanels_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void saveGraphToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBox1.SelectedItems.Count > 1)
            {
              //  listBox1.SelectedItems
            }
            update();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
