namespace TLCCalc
{
    partial class SettingsForm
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
            this.ColorMetricGroup = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.colorEnable = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.toleranceSlider = new System.Windows.Forms.TrackBar();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPickColor = new System.Windows.Forms.Button();
            this.PeakDetectionGroup = new System.Windows.Forms.GroupBox();
            this.SeriesCorrectionGroup = new System.Windows.Forms.GroupBox();
            this.ColorPicker = new System.Windows.Forms.ColorDialog();
            this.btnApply = new System.Windows.Forms.Button();
            this.checkAutoApply = new System.Windows.Forms.CheckBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ColorMetricGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.toleranceSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ColorMetricGroup
            // 
            this.ColorMetricGroup.Controls.Add(this.pictureBox1);
            this.ColorMetricGroup.Controls.Add(this.textBox1);
            this.ColorMetricGroup.Controls.Add(this.colorEnable);
            this.ColorMetricGroup.Controls.Add(this.label2);
            this.ColorMetricGroup.Controls.Add(this.toleranceSlider);
            this.ColorMetricGroup.Controls.Add(this.button1);
            this.ColorMetricGroup.Controls.Add(this.label1);
            this.ColorMetricGroup.Controls.Add(this.btnPickColor);
            this.ColorMetricGroup.Location = new System.Drawing.Point(13, 13);
            this.ColorMetricGroup.Name = "ColorMetricGroup";
            this.ColorMetricGroup.Size = new System.Drawing.Size(505, 156);
            this.ColorMetricGroup.TabIndex = 0;
            this.ColorMetricGroup.TabStop = false;
            this.ColorMetricGroup.Text = "Color Metric";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(277, 40);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 6;
            // 
            // colorEnable
            // 
            this.colorEnable.AutoSize = true;
            this.colorEnable.Location = new System.Drawing.Point(9, 19);
            this.colorEnable.Name = "colorEnable";
            this.colorEnable.Size = new System.Drawing.Size(125, 17);
            this.colorEnable.TabIndex = 5;
            this.colorEnable.Text = "Enable Color Filtering";
            this.colorEnable.UseVisualStyleBackColor = true;
            this.colorEnable.CheckedChanged += new System.EventHandler(this.colorEnable_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tolerance:";
            // 
            // toleranceSlider
            // 
            this.toleranceSlider.Location = new System.Drawing.Point(79, 67);
            this.toleranceSlider.Maximum = 90;
            this.toleranceSlider.Name = "toleranceSlider";
            this.toleranceSlider.Size = new System.Drawing.Size(192, 45);
            this.toleranceSlider.TabIndex = 3;
            this.toleranceSlider.TickFrequency = 5;
            this.toleranceSlider.Value = 10;
            this.toleranceSlider.Scroll += new System.EventHandler(this.toleranceSlider_Scroll);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(160, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Pick from Image";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Select Color:";
            // 
            // btnPickColor
            // 
            this.btnPickColor.Location = new System.Drawing.Point(79, 38);
            this.btnPickColor.Name = "btnPickColor";
            this.btnPickColor.Size = new System.Drawing.Size(75, 23);
            this.btnPickColor.TabIndex = 0;
            this.btnPickColor.Text = "Color";
            this.btnPickColor.UseVisualStyleBackColor = true;
            this.btnPickColor.Click += new System.EventHandler(this.btnPickColor_Click);
            // 
            // PeakDetectionGroup
            // 
            this.PeakDetectionGroup.Location = new System.Drawing.Point(13, 276);
            this.PeakDetectionGroup.Name = "PeakDetectionGroup";
            this.PeakDetectionGroup.Size = new System.Drawing.Size(505, 79);
            this.PeakDetectionGroup.TabIndex = 1;
            this.PeakDetectionGroup.TabStop = false;
            this.PeakDetectionGroup.Text = "Peak Detection";
            // 
            // SeriesCorrectionGroup
            // 
            this.SeriesCorrectionGroup.Location = new System.Drawing.Point(13, 175);
            this.SeriesCorrectionGroup.Name = "SeriesCorrectionGroup";
            this.SeriesCorrectionGroup.Size = new System.Drawing.Size(505, 95);
            this.SeriesCorrectionGroup.TabIndex = 2;
            this.SeriesCorrectionGroup.TabStop = false;
            this.SeriesCorrectionGroup.Text = "Smoothing / Spectrum Correction";
            // 
            // ColorPicker
            // 
            this.ColorPicker.Color = System.Drawing.Color.Red;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(173, 362);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // checkAutoApply
            // 
            this.checkAutoApply.AutoSize = true;
            this.checkAutoApply.Location = new System.Drawing.Point(283, 366);
            this.checkAutoApply.Name = "checkAutoApply";
            this.checkAutoApply.Size = new System.Drawing.Size(76, 17);
            this.checkAutoApply.TabIndex = 4;
            this.checkAutoApply.Text = "Auto-apply";
            this.checkAutoApply.UseVisualStyleBackColor = true;
            this.checkAutoApply.CheckedChanged += new System.EventHandler(this.checkAutoApply_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(278, 67);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(221, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 411);
            this.Controls.Add(this.checkAutoApply);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.SeriesCorrectionGroup);
            this.Controls.Add(this.PeakDetectionGroup);
            this.Controls.Add(this.ColorMetricGroup);
            this.Name = "SettingsForm";
            this.Text = "Settings";
            this.ColorMetricGroup.ResumeLayout(false);
            this.ColorMetricGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.toleranceSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox ColorMetricGroup;
        private System.Windows.Forms.GroupBox PeakDetectionGroup;
        private System.Windows.Forms.GroupBox SeriesCorrectionGroup;
        private System.Windows.Forms.TrackBar toleranceSlider;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPickColor;
        private System.Windows.Forms.ColorDialog ColorPicker;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.CheckBox checkAutoApply;
        private System.Windows.Forms.CheckBox colorEnable;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}