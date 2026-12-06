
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
            progress = new Ephemera.NBagOfUis.Meter();
            toolTip = new System.Windows.Forms.ToolTip(components);
            sldVolume = new Ephemera.NBagOfUis.Slider();
            chkPlay = new System.Windows.Forms.CheckBox();
            chkLoop = new System.Windows.Forms.CheckBox();
            btnRewind = new System.Windows.Forms.Button();
            btnSettings = new System.Windows.Forms.Button();
            cmbDrumChannel = new System.Windows.Forms.ComboBox();
            rtbLog = new System.Windows.Forms.RichTextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // progress
            // 
            progress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            progress.DrawColor = System.Drawing.Color.White;
            progress.Label = "";
            progress.Location = new System.Drawing.Point(128, 4);
            progress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            progress.Maximum = 100D;
            progress.MeterType = Ephemera.NBagOfUis.MeterType.Log;
            progress.Minimum = 0D;
            progress.Name = "progress";
            progress.Orientation = System.Windows.Forms.Orientation.Horizontal;
            progress.Size = new System.Drawing.Size(110, 44);
            progress.TabIndex = 3;
            toolTip.SetToolTip(progress, "Progress");
            // 
            // toolTip
            // 
            toolTip.AutomaticDelay = 50;
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 50;
            toolTip.ReshowDelay = 10;
            // 
            // sldVolume
            // 
            sldVolume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            sldVolume.DrawColor = System.Drawing.Color.White;
            sldVolume.Label = "";
            sldVolume.Location = new System.Drawing.Point(80, 4);
            sldVolume.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            sldVolume.Maximum = 10D;
            sldVolume.Minimum = 0D;
            sldVolume.Name = "sldVolume";
            sldVolume.Orientation = System.Windows.Forms.Orientation.Horizontal;
            sldVolume.Resolution = 0.1D;
            sldVolume.Size = new System.Drawing.Size(44, 44);
            sldVolume.TabIndex = 9;
            toolTip.SetToolTip(sldVolume, "Volume");
            // 
            // chkPlay
            // 
            chkPlay.Appearance = System.Windows.Forms.Appearance.Button;
            chkPlay.FlatAppearance.BorderSize = 0;
            chkPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            chkPlay.Image = Properties.Resources.glyphicons_174_play;
            chkPlay.Location = new System.Drawing.Point(2, 4);
            chkPlay.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            chkPlay.Name = "chkPlay";
            chkPlay.Size = new System.Drawing.Size(36, 45);
            chkPlay.TabIndex = 10;
            toolTip.SetToolTip(chkPlay, "Start or stop");
            chkPlay.UseVisualStyleBackColor = true;
            // 
            // chkLoop
            // 
            chkLoop.Appearance = System.Windows.Forms.Appearance.Button;
            chkLoop.FlatAppearance.BorderSize = 0;
            chkLoop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            chkLoop.Image = Properties.Resources.glyphicons_82_refresh;
            chkLoop.Location = new System.Drawing.Point(244, 4);
            chkLoop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            chkLoop.Name = "chkLoop";
            chkLoop.Size = new System.Drawing.Size(36, 45);
            chkLoop.TabIndex = 85;
            toolTip.SetToolTip(chkLoop, "Go round and round");
            chkLoop.UseVisualStyleBackColor = true;
            // 
            // btnRewind
            // 
            btnRewind.FlatAppearance.BorderSize = 0;
            btnRewind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRewind.Image = Properties.Resources.glyphicons_173_rewind;
            btnRewind.Location = new System.Drawing.Point(37, 4);
            btnRewind.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new System.Drawing.Size(36, 45);
            btnRewind.TabIndex = 82;
            toolTip.SetToolTip(btnRewind, "Go back jack");
            btnRewind.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSettings.Image = Properties.Resources.glyphicons_137_cogwheel;
            btnSettings.Location = new System.Drawing.Point(279, 4);
            btnSettings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new System.Drawing.Size(36, 45);
            btnSettings.TabIndex = 83;
            toolTip.SetToolTip(btnSettings, "Your settings");
            btnSettings.UseVisualStyleBackColor = true;
            // 
            // cmbDrumChannel
            // 
            cmbDrumChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDrumChannel.FormattingEnabled = true;
            cmbDrumChannel.Location = new System.Drawing.Point(318, 13);
            cmbDrumChannel.Name = "cmbDrumChannel";
            cmbDrumChannel.Size = new System.Drawing.Size(57, 28);
            cmbDrumChannel.TabIndex = 87;
            toolTip.SetToolTip(cmbDrumChannel, "Drum channel");
            // 
            // rtbLog
            // 
            rtbLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbLog.Location = new System.Drawing.Point(2, 56);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new System.Drawing.Size(373, 263);
            rtbLog.TabIndex = 86;
            rtbLog.Text = "";
            // 
            // Transport
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(380, 323);
            Controls.Add(cmbDrumChannel);
            Controls.Add(rtbLog);
            Controls.Add(chkLoop);
            Controls.Add(btnSettings);
            Controls.Add(btnRewind);
            Controls.Add(chkPlay);
            Controls.Add(sldVolume);
            Controls.Add(progress);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "Transport";
            Text = "Clip Player";
            ResumeLayout(false);

        }

        #endregion
        private Ephemera.NBagOfUis.Meter progress;
        private System.Windows.Forms.ToolTip toolTip;
        private Ephemera.NBagOfUis.Slider sldVolume;
        private System.Windows.Forms.CheckBox chkPlay;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.CheckBox chkLoop;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.ComboBox cmbDrumChannel;
        private System.Windows.Forms.Timer timer1;
    }
}