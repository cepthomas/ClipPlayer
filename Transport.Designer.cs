using System.Windows.Forms;


namespace ClipPlayer
{
    partial class Transport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            rtbLog = new RichTextBox();
            timer = new Timer(components);
            toolStrip = new ToolStrip();
            btnPlayXX = new ToolStripButton();
            btnRewindXX = new ToolStripButton();
            sldVolumeXX = new Ephemera.NBagOfUis.ToolStripSlider();
            progressXX = new ToolStripProgressBar();
            btnLoopXX = new ToolStripButton();
            btnSettingsXX = new ToolStripButton();
            cmbDrumChannelXX = new ToolStripComboBox();
            toolStrip.SuspendLayout();
            SuspendLayout();
            // 
            // toolTip
            // 
            toolTip.AutomaticDelay = 50;
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 50;
            toolTip.ReshowDelay = 10;
            // 
            // rtbLog
            // 
            rtbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbLog.BorderStyle = BorderStyle.FixedSingle;
            rtbLog.Location = new System.Drawing.Point(2, 41);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new System.Drawing.Size(382, 278);
            rtbLog.TabIndex = 86;
            rtbLog.Text = "";
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { btnPlayXX, btnRewindXX, sldVolumeXX, progressXX, btnLoopXX, btnSettingsXX, cmbDrumChannelXX });
            toolStrip.Location = new System.Drawing.Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new System.Drawing.Size(389, 38);
            toolStrip.TabIndex = 88;
            toolStrip.Text = "toolStrip1";
            // 
            // btnPlayXX
            // 
            btnPlayXX.CheckOnClick = true;
            btnPlayXX.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnPlayXX.Image = Properties.Resources.glyphicons_174_play;
            btnPlayXX.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnPlayXX.Margin = new Padding(3, 4, 3, 4);
            btnPlayXX.Name = "btnPlayXX";
            btnPlayXX.Size = new System.Drawing.Size(29, 30);
            btnPlayXX.Text = "toolStripButton1";
            btnPlayXX.ToolTipText = "TT toolStripButton1";
            // 
            // btnRewindXX
            // 
            btnRewindXX.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnRewindXX.Image = Properties.Resources.glyphicons_173_rewind;
            btnRewindXX.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnRewindXX.Margin = new Padding(3, 4, 3, 4);
            btnRewindXX.Name = "btnRewindXX";
            btnRewindXX.Size = new System.Drawing.Size(29, 30);
            btnRewindXX.Text = "REW toolStripButton1";
            // 
            // sldVolumeXX
            // 
            sldVolumeXX.AutoSize = false;
            sldVolumeXX.BorderStyle = BorderStyle.FixedSingle;
            sldVolumeXX.DrawColor = System.Drawing.Color.White;
            sldVolumeXX.Label = "";
            sldVolumeXX.Margin = new Padding(3, 4, 3, 4);
            sldVolumeXX.Maximum = 2D;
            sldVolumeXX.Minimum = 0D;
            sldVolumeXX.Name = "sldVolumeXX";
            sldVolumeXX.Resolution = 0.1D;
            sldVolumeXX.Size = new System.Drawing.Size(40, 30);
            sldVolumeXX.Text = "toolStripSlider1";
            sldVolumeXX.ToolTipText = "VOL";
            // 
            // progressXX
            // 
            progressXX.Margin = new Padding(3, 4, 3, 4);
            progressXX.Name = "progressXX";
            progressXX.Size = new System.Drawing.Size(100, 30);
            progressXX.ToolTipText = "PROG";
            // 
            // btnLoopXX
            // 
            btnLoopXX.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLoopXX.Image = Properties.Resources.glyphicons_82_refresh;
            btnLoopXX.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnLoopXX.Margin = new Padding(3, 4, 3, 4);
            btnLoopXX.Name = "btnLoopXX";
            btnLoopXX.Size = new System.Drawing.Size(29, 30);
            btnLoopXX.Text = "toolStripButton1";
            btnLoopXX.ToolTipText = "TT LOOP";
            // 
            // btnSettingsXX
            // 
            btnSettingsXX.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSettingsXX.Image = Properties.Resources.glyphicons_137_cogwheel;
            btnSettingsXX.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnSettingsXX.Margin = new Padding(3, 4, 3, 4);
            btnSettingsXX.Name = "btnSettingsXX";
            btnSettingsXX.Size = new System.Drawing.Size(29, 30);
            btnSettingsXX.Text = "toolStripButton1";
            btnSettingsXX.ToolTipText = "TT SET";
            // 
            // cmbDrumChannelXX
            // 
            cmbDrumChannelXX.AutoSize = false;
            cmbDrumChannelXX.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrumChannelXX.Name = "cmbDrumChannelXX";
            cmbDrumChannelXX.Size = new System.Drawing.Size(70, 38);
            cmbDrumChannelXX.ToolTipText = "TT CMB";
            cmbDrumChannelXX.Click += cmbDrumChannelXX_Click;
            // 
            // Transport
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(389, 323);
            Controls.Add(toolStrip);
            Controls.Add(rtbLog);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Transport";
            Text = "Clip Player";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripProgressBar progressXX;
        private Ephemera.NBagOfUis.ToolStripSlider sldVolumeXX;
        private ToolStripButton btnPlayXX;
        private ToolStripButton btnRewindXX;
        private ToolStripButton btnSettingsXX;
        private ToolStripButton btnLoopXX;
        private ToolStripComboBox cmbDrumChannelXX;

        // private Ephemera.NBagOfUis.ProgressBarEx progress;
        // private Ephemera.NBagOfUis.Slider sldVolume;
        // private System.Windows.Forms.CheckBox chkPlay;
        // private System.Windows.Forms.Button btnRewind;
        // private System.Windows.Forms.Button btnSettings;
        // private System.Windows.Forms.CheckBox chkLoop;
        // private System.Windows.Forms.ComboBox cmbDrumChannel;

        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Timer timer;
        private ToolStrip toolStrip;
    }
}