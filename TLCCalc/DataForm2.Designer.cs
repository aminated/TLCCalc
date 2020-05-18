namespace TLCCalc
{
    partial class DataForm2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataForm2));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.projectMenu = new System.Windows.Forms.ToolStripDropDownButton();
            this.newProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripDropDownButton2 = new System.Windows.Forms.ToolStripDropDownButton();
            this.saveGraphToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.savePeakStatsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.baselineMenu = new System.Windows.Forms.ToolStripDropDownButton();
            this.enableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.displayToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.colorBrightness = new System.Windows.Forms.ToolStripMenuItem();
            this.colorColor = new System.Windows.Forms.ToolStripMenuItem();
            this.colorRed = new System.Windows.Forms.ToolStripMenuItem();
            this.colorGreen = new System.Windows.Forms.ToolStripMenuItem();
            this.colorYellow = new System.Windows.Forms.ToolStripMenuItem();
            this.colorVec = new System.Windows.Forms.ToolStripMenuItem();
            this.colorVecRed = new System.Windows.Forms.ToolStripMenuItem();
            this.colorVecGreen = new System.Windows.Forms.ToolStripMenuItem();
            this.colorVecYellow = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.stripImage = new System.Windows.Forms.PictureBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.addPeakButton = new System.Windows.Forms.ToolStripButton();
            this.removePeakButton = new System.Windows.Forms.ToolStripButton();
            this.mergePeakButton = new System.Windows.Forms.ToolStripButton();
            this.sepPeakButton = new System.Windows.Forms.ToolStripButton();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.showVol = new System.Windows.Forms.CheckBox();
            this.showRf = new System.Windows.Forms.CheckBox();
            this.rfList = new System.Windows.Forms.ListView();
            this.Rf = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.volume = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pickColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportGraphAndAOIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stripImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.projectMenu,
            this.toolStripDropDownButton2,
            this.baselineMenu,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripDropDownButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(641, 27);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // projectMenu
            // 
            this.projectMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newProjectToolStripMenuItem,
            this.addImageToolStripMenuItem,
            this.saveToolStripMenuItem1,
            this.saveAsToolStripMenuItem});
            this.projectMenu.Image = ((System.Drawing.Image)(resources.GetObject("projectMenu.Image")));
            this.projectMenu.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.projectMenu.Name = "projectMenu";
            this.projectMenu.Size = new System.Drawing.Size(77, 24);
            this.projectMenu.Text = "Project";
            // 
            // newProjectToolStripMenuItem
            // 
            this.newProjectToolStripMenuItem.Name = "newProjectToolStripMenuItem";
            this.newProjectToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.newProjectToolStripMenuItem.Text = "New Project";
            // 
            // addImageToolStripMenuItem
            // 
            this.addImageToolStripMenuItem.Name = "addImageToolStripMenuItem";
            this.addImageToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.addImageToolStripMenuItem.Text = "Add Plate...";
            this.addImageToolStripMenuItem.Click += new System.EventHandler(this.addImageToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem1
            // 
            this.saveToolStripMenuItem1.Name = "saveToolStripMenuItem1";
            this.saveToolStripMenuItem1.Size = new System.Drawing.Size(138, 22);
            this.saveToolStripMenuItem1.Text = "Save";
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.saveAsToolStripMenuItem.Text = "Save As...";
            // 
            // toolStripDropDownButton2
            // 
            this.toolStripDropDownButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveGraphToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.savePeakStatsToolStripMenuItem,
            this.exportGraphAndAOIToolStripMenuItem});
            this.toolStripDropDownButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton2.Image")));
            this.toolStripDropDownButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            this.toolStripDropDownButton2.Size = new System.Drawing.Size(101, 24);
            this.toolStripDropDownButton2.Text = "Export Data";
            // 
            // saveGraphToolStripMenuItem
            // 
            this.saveGraphToolStripMenuItem.Name = "saveGraphToolStripMenuItem";
            this.saveGraphToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.saveGraphToolStripMenuItem.Text = "Export graph";
            this.saveGraphToolStripMenuItem.Click += new System.EventHandler(this.saveGraphToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.saveToolStripMenuItem.Text = "Export graph as table";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // savePeakStatsToolStripMenuItem
            // 
            this.savePeakStatsToolStripMenuItem.Name = "savePeakStatsToolStripMenuItem";
            this.savePeakStatsToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.savePeakStatsToolStripMenuItem.Text = "Export peak stats";
            // 
            // baselineMenu
            // 
            this.baselineMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.enableToolStripMenuItem,
            this.displayToolStripMenuItem});
            this.baselineMenu.Image = ((System.Drawing.Image)(resources.GetObject("baselineMenu.Image")));
            this.baselineMenu.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.baselineMenu.Name = "baselineMenu";
            this.baselineMenu.Size = new System.Drawing.Size(83, 24);
            this.baselineMenu.Text = "Baseline";
            // 
            // enableToolStripMenuItem
            // 
            this.enableToolStripMenuItem.CheckOnClick = true;
            this.enableToolStripMenuItem.Name = "enableToolStripMenuItem";
            this.enableToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.enableToolStripMenuItem.Text = "Enable";
            this.enableToolStripMenuItem.CheckedChanged += new System.EventHandler(this.enableToolStripMenuItem_CheckedChanged);
            this.enableToolStripMenuItem.Click += new System.EventHandler(this.enableToolStripMenuItem_Click);
            // 
            // displayToolStripMenuItem
            // 
            this.displayToolStripMenuItem.CheckOnClick = true;
            this.displayToolStripMenuItem.Enabled = false;
            this.displayToolStripMenuItem.Name = "displayToolStripMenuItem";
            this.displayToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.displayToolStripMenuItem.Text = "Display";
            this.displayToolStripMenuItem.CheckedChanged += new System.EventHandler(this.displayToolStripMenuItem_CheckedChanged);
            this.displayToolStripMenuItem.Click += new System.EventHandler(this.displayToolStripMenuItem_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(111, 24);
            this.toolStripButton1.Text = "Area of Interest";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(24, 24);
            this.toolStripButton2.Text = "toolStripButton2";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorBrightness,
            this.colorColor,
            this.colorVec});
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(33, 24);
            this.toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // colorBrightness
            // 
            this.colorBrightness.Name = "colorBrightness";
            this.colorBrightness.Size = new System.Drawing.Size(153, 22);
            this.colorBrightness.Text = "Brightness";
            this.colorBrightness.Click += new System.EventHandler(this.colorBrightness_Click);
            // 
            // colorColor
            // 
            this.colorColor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorRed,
            this.colorGreen,
            this.colorYellow,
            this.pickColorToolStripMenuItem});
            this.colorColor.Name = "colorColor";
            this.colorColor.Size = new System.Drawing.Size(180, 22);
            this.colorColor.Text = "Color";
            // 
            // colorRed
            // 
            this.colorRed.Name = "colorRed";
            this.colorRed.Size = new System.Drawing.Size(108, 22);
            this.colorRed.Text = "Red";
            this.colorRed.Click += new System.EventHandler(this.colorRed_Click);
            // 
            // colorGreen
            // 
            this.colorGreen.Name = "colorGreen";
            this.colorGreen.Size = new System.Drawing.Size(108, 22);
            this.colorGreen.Text = "Green";
            this.colorGreen.Click += new System.EventHandler(this.colorGreen_Click);
            // 
            // colorYellow
            // 
            this.colorYellow.Name = "colorYellow";
            this.colorYellow.Size = new System.Drawing.Size(108, 22);
            this.colorYellow.Text = "Yellow";
            this.colorYellow.Click += new System.EventHandler(this.colorYellow_Click);
            // 
            // colorVec
            // 
            this.colorVec.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorVecRed,
            this.colorVecGreen,
            this.colorVecYellow});
            this.colorVec.Name = "colorVec";
            this.colorVec.Size = new System.Drawing.Size(153, 22);
            this.colorVec.Text = "Color Presence";
            this.colorVec.Click += new System.EventHandler(this.colorVec_Click);
            // 
            // colorVecRed
            // 
            this.colorVecRed.Name = "colorVecRed";
            this.colorVecRed.Size = new System.Drawing.Size(108, 22);
            this.colorVecRed.Text = "Red";
            this.colorVecRed.Click += new System.EventHandler(this.colorVecRed_Click);
            // 
            // colorVecGreen
            // 
            this.colorVecGreen.Name = "colorVecGreen";
            this.colorVecGreen.Size = new System.Drawing.Size(108, 22);
            this.colorVecGreen.Text = "Green";
            this.colorVecGreen.Click += new System.EventHandler(this.colorVecGreen_Click);
            // 
            // colorVecYellow
            // 
            this.colorVecYellow.Name = "colorVecYellow";
            this.colorVecYellow.Size = new System.Drawing.Size(108, 22);
            this.colorVecYellow.Text = "Yellow";
            this.colorVecYellow.Click += new System.EventHandler(this.colorVecYellow_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer1.Size = new System.Drawing.Size(641, 472);
            this.splitContainer1.SplitterDistance = 275;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 3;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.listBox1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.stripImage);
            this.splitContainer2.Size = new System.Drawing.Size(641, 275);
            this.splitContainer2.SplitterDistance = 142;
            this.splitContainer2.SplitterWidth = 3;
            this.splitContainer2.TabIndex = 0;
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(2, 4);
            this.listBox1.Margin = new System.Windows.Forms.Padding(2);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(138, 264);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // stripImage
            // 
            this.stripImage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stripImage.Location = new System.Drawing.Point(2, 2);
            this.stripImage.Margin = new System.Windows.Forms.Padding(2);
            this.stripImage.Name = "stripImage";
            this.stripImage.Size = new System.Drawing.Size(497, 272);
            this.stripImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.stripImage.TabIndex = 2;
            this.stripImage.TabStop = false;
            this.stripImage.Click += new System.EventHandler(this.stripImage_Click);
            this.stripImage.Paint += new System.Windows.Forms.PaintEventHandler(this.stripImage_Paint);
            this.stripImage.MouseClick += new System.Windows.Forms.MouseEventHandler(this.stripImage_MouseClick);
            this.stripImage.MouseDown += new System.Windows.Forms.MouseEventHandler(this.stripImage_MouseDown);
            this.stripImage.MouseMove += new System.Windows.Forms.MouseEventHandler(this.stripImage_MouseMove);
            this.stripImage.MouseUp += new System.Windows.Forms.MouseEventHandler(this.stripImage_MouseUp);
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.toolStrip2);
            this.splitContainer3.Panel1.Controls.Add(this.chart1);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.showVol);
            this.splitContainer3.Panel2.Controls.Add(this.showRf);
            this.splitContainer3.Panel2.Controls.Add(this.rfList);
            this.splitContainer3.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer3_Panel2_Paint);
            this.splitContainer3.Size = new System.Drawing.Size(641, 194);
            this.splitContainer3.SplitterDistance = 470;
            this.splitContainer3.SplitterWidth = 3;
            this.splitContainer3.TabIndex = 0;
            // 
            // toolStrip2
            // 
            this.toolStrip2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addPeakButton,
            this.removePeakButton,
            this.mergePeakButton,
            this.sepPeakButton});
            this.toolStrip2.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.toolStrip2.Location = new System.Drawing.Point(446, 3);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(24, 103);
            this.toolStrip2.TabIndex = 1;
            this.toolStrip2.Text = "toolStrip2";
            this.toolStrip2.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip2_ItemClicked);
            // 
            // addPeakButton
            // 
            this.addPeakButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.addPeakButton.Image = ((System.Drawing.Image)(resources.GetObject("addPeakButton.Image")));
            this.addPeakButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addPeakButton.Name = "addPeakButton";
            this.addPeakButton.Size = new System.Drawing.Size(22, 20);
            this.addPeakButton.Text = "toolStripButton3";
            this.addPeakButton.Click += new System.EventHandler(this.addPeakButton_Click);
            // 
            // removePeakButton
            // 
            this.removePeakButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.removePeakButton.Image = ((System.Drawing.Image)(resources.GetObject("removePeakButton.Image")));
            this.removePeakButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.removePeakButton.Name = "removePeakButton";
            this.removePeakButton.Size = new System.Drawing.Size(22, 20);
            this.removePeakButton.Text = "removePeakBtn";
            this.removePeakButton.Click += new System.EventHandler(this.removePeakButton_Click);
            // 
            // mergePeakButton
            // 
            this.mergePeakButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.mergePeakButton.Image = ((System.Drawing.Image)(resources.GetObject("mergePeakButton.Image")));
            this.mergePeakButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.mergePeakButton.Name = "mergePeakButton";
            this.mergePeakButton.Size = new System.Drawing.Size(22, 20);
            this.mergePeakButton.Text = "toolStripButton3";
            this.mergePeakButton.Click += new System.EventHandler(this.mergePeakButton_Click);
            // 
            // sepPeakButton
            // 
            this.sepPeakButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sepPeakButton.Image = ((System.Drawing.Image)(resources.GetObject("sepPeakButton.Image")));
            this.sepPeakButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sepPeakButton.Name = "sepPeakButton";
            this.sepPeakButton.Size = new System.Drawing.Size(22, 20);
            this.sepPeakButton.Text = "toolStripButton4";
            this.sepPeakButton.Click += new System.EventHandler(this.sepPeakButton_Click);
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea5.AxisX.LabelStyle.Enabled = false;
            chartArea5.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chart1.Legends.Add(legend5);
            this.chart1.Location = new System.Drawing.Point(2, 2);
            this.chart1.Margin = new System.Windows.Forms.Padding(2);
            this.chart1.Name = "chart1";
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chart1.Series.Add(series5);
            this.chart1.Size = new System.Drawing.Size(440, 189);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            this.chart1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseClick);
            this.chart1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseDown);
            this.chart1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseMove);
            this.chart1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.chart1_MouseUp);
            // 
            // showVol
            // 
            this.showVol.Appearance = System.Windows.Forms.Appearance.Button;
            this.showVol.AutoSize = true;
            this.showVol.Location = new System.Drawing.Point(86, 3);
            this.showVol.Name = "showVol";
            this.showVol.Size = new System.Drawing.Size(79, 23);
            this.showVol.TabIndex = 2;
            this.showVol.Text = "Mark Volume";
            this.showVol.UseVisualStyleBackColor = true;
            this.showVol.CheckedChanged += new System.EventHandler(this.showVol_CheckedChanged);
            // 
            // showRf
            // 
            this.showRf.Appearance = System.Windows.Forms.Appearance.Button;
            this.showRf.AutoSize = true;
            this.showRf.Checked = true;
            this.showRf.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showRf.Location = new System.Drawing.Point(3, 3);
            this.showRf.Name = "showRf";
            this.showRf.Size = new System.Drawing.Size(84, 23);
            this.showRf.TabIndex = 1;
            this.showRf.Text = "Mark Rf value";
            this.showRf.UseVisualStyleBackColor = true;
            this.showRf.CheckedChanged += new System.EventHandler(this.showRf_CheckedChanged);
            // 
            // rfList
            // 
            this.rfList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rfList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Rf,
            this.volume});
            this.rfList.HideSelection = false;
            this.rfList.Location = new System.Drawing.Point(3, 30);
            this.rfList.Margin = new System.Windows.Forms.Padding(2);
            this.rfList.Name = "rfList";
            this.rfList.Size = new System.Drawing.Size(169, 161);
            this.rfList.TabIndex = 0;
            this.rfList.UseCompatibleStateImageBehavior = false;
            this.rfList.View = System.Windows.Forms.View.Details;
            this.rfList.SelectedIndexChanged += new System.EventHandler(this.rfList_SelectedIndexChanged);
            // 
            // Rf
            // 
            this.Rf.Text = "Rf";
            this.Rf.Width = 46;
            // 
            // volume
            // 
            this.volume.Text = "Peak Volume";
            this.volume.Width = 75;
            // 
            // pickColorToolStripMenuItem
            // 
            this.pickColorToolStripMenuItem.Name = "pickColorToolStripMenuItem";
            this.pickColorToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.pickColorToolStripMenuItem.Text = "Pick Color...";
            this.pickColorToolStripMenuItem.Click += new System.EventHandler(this.pickColorToolStripMenuItem_Click);
            // 
            // exportGraphAndAOIToolStripMenuItem
            // 
            this.exportGraphAndAOIToolStripMenuItem.Name = "exportGraphAndAOIToolStripMenuItem";
            this.exportGraphAndAOIToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.exportGraphAndAOIToolStripMenuItem.Text = "Export graph and AOI";
            this.exportGraphAndAOIToolStripMenuItem.Click += new System.EventHandler(this.exportGraphAndAOIToolStripMenuItem_Click);
            // 
            // DataForm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 497);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "DataForm2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.DataForm2_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.DataForm2_Paint);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stripImage)).EndInit();
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            this.splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton projectMenu;
        private System.Windows.Forms.ToolStripMenuItem newProjectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton2;
        private System.Windows.Forms.ToolStripMenuItem saveGraphToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem savePeakStatsToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PictureBox stripImage;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripMenuItem addImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ListView rfList;
        private System.Windows.Forms.ColumnHeader Rf;
        private System.Windows.Forms.ColumnHeader volume;
        private System.Windows.Forms.ToolStripDropDownButton baselineMenu;
        private System.Windows.Forms.ToolStripMenuItem enableToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem displayToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton addPeakButton;
        private System.Windows.Forms.ToolStripButton mergePeakButton;
        private System.Windows.Forms.ToolStripButton sepPeakButton;
        private System.Windows.Forms.ToolStripButton removePeakButton;
        private System.Windows.Forms.CheckBox showVol;
        private System.Windows.Forms.CheckBox showRf;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem colorBrightness;
        private System.Windows.Forms.ToolStripMenuItem colorColor;
        private System.Windows.Forms.ToolStripMenuItem colorVec;
        private System.Windows.Forms.ToolStripMenuItem colorRed;
        private System.Windows.Forms.ToolStripMenuItem colorYellow;
        private System.Windows.Forms.ToolStripMenuItem colorGreen;
        private System.Windows.Forms.ToolStripMenuItem colorVecRed;
        private System.Windows.Forms.ToolStripMenuItem colorVecGreen;
        private System.Windows.Forms.ToolStripMenuItem colorVecYellow;
        private System.Windows.Forms.ToolStripMenuItem pickColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportGraphAndAOIToolStripMenuItem;
    }
}