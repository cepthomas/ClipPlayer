using System.Windows.Forms;
using Ephemera.NBagOfUis;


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
            btnPlay = new ToolStripButton();
            btnRewind = new ToolStripButton();
            sldVolume = new ToolStripSlider();
            progress = new ToolStripProgressBarEx();
            btnLoop = new ToolStripButton();
            btnSettings = new ToolStripButton();
            cmbDrumChannel = new ToolStripComboBox();
            toolStrip.SuspendLayout();
            SuspendLayout();
            // 
            // toolTip
            // 
            toolTip.AutomaticDelay = 0;
            toolTip.AutoPopDelay = 0;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 0;
            // 
            // rtbLog
            // 
            rtbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.Location = new System.Drawing.Point(2, 41);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new System.Drawing.Size(382, 278);
            rtbLog.TabIndex = 86;
            rtbLog.Text = "";
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { btnPlay, btnRewind, sldVolume, progress, btnLoop, btnSettings, cmbDrumChannel });
            toolStrip.Location = new System.Drawing.Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new System.Drawing.Size(389, 38);
            toolStrip.TabIndex = 88;
            toolStrip.Text = "toolStrip";
            // 
            // btnPlay
            // 
            btnPlay.CheckOnClick = true;
            btnPlay.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnPlay.Image = Properties.Resources.glyphicons_174_play;
            btnPlay.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnPlay.Margin = new Padding(3, 4, 3, 4);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new System.Drawing.Size(29, 30);
            btnPlay.Text = "btnPlay";
            btnPlay.ToolTipText = "Play or stop";
            // 
            // btnRewind
            // 
            btnRewind.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnRewind.Image = Properties.Resources.glyphicons_173_rewind;
            btnRewind.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnRewind.Margin = new Padding(3, 4, 3, 4);
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new System.Drawing.Size(29, 30);
            btnRewind.Text = "btnRewind";
            btnRewind.ToolTipText = "Rewind";
            // 
            // sldVolume
            // 
            sldVolume.AutoSize = false;
            sldVolume.BorderStyle = BorderStyle.FixedSingle;
            sldVolume.DrawColor = System.Drawing.Color.White;
            sldVolume.Label = "";
            sldVolume.Margin = new Padding(3, 4, 3, 4);
            sldVolume.Maximum = 2D;
            sldVolume.Minimum = 0D;
            sldVolume.Name = "sldVolume";
            sldVolume.Resolution = 0.1D;
            sldVolume.Size = new System.Drawing.Size(40, 30);
            sldVolume.Text = "sldVolume";
            sldVolume.ToolTipText = "Volume";
            // 
            // progress
            // 
            progress.AutoSize = false;
            progress.Border = 1;
            progress.DrawColor = System.Drawing.Color.LightPink;
            progress.Margin = new Padding(3, 4, 3, 4);
            progress.MarqueeAnimationSpeed = 100;
            progress.Maximum = 100;
            progress.Minimum = 0;
            progress.Name = "progress";
            progress.Padding = new Padding(0);
            progress.Size = new System.Drawing.Size(100, 30);
            progress.Step = 10;
            progress.Style = ProgressBarStyle.Blocks;
            // 
            // btnLoop
            // 
            btnLoop.CheckOnClick = true;
            btnLoop.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLoop.Image = Properties.Resources.glyphicons_82_refresh;
            btnLoop.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnLoop.Margin = new Padding(3, 4, 3, 4);
            btnLoop.Name = "btnLoop";
            btnLoop.Size = new System.Drawing.Size(29, 30);
            btnLoop.Text = "btnLoop";
            btnLoop.ToolTipText = "Loop clip";
            // 
            // btnSettings
            // 
            btnSettings.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSettings.Image = Properties.Resources.glyphicons_137_cogwheel;
            btnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnSettings.Margin = new Padding(3, 4, 3, 4);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new System.Drawing.Size(29, 30);
            btnSettings.Text = "btnSettings";
            btnSettings.ToolTipText = "Edit settings";
            // 
            // cmbDrumChannel
            // 
            cmbDrumChannel.AutoSize = false;
            cmbDrumChannel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrumChannel.Name = "cmbDrumChannel";
            cmbDrumChannel.Size = new System.Drawing.Size(70, 28);
            cmbDrumChannel.ToolTipText = "Alternate drum channel";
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

        private ToolStripProgressBarEx progress;
        private Ephemera.NBagOfUis.ToolStripSlider sldVolume;
        private ToolStripButton btnPlay;
        private ToolStripButton btnRewind;
        private ToolStripButton btnSettings;
        private ToolStripButton btnLoop;
        private ToolStripComboBox cmbDrumChannel;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Timer timer;
        private ToolStrip toolStrip;
    }
}