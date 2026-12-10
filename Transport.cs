using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ephemera.MidiLib;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;


namespace ClipPlayer
{

    //#region Types
    ///// <summary>State machine state.</summary>
    //public enum SmState { Stopped, Playing, Paused, Complete, Error }

    ///// <summary>State machine input.</summary>
    //public enum SmEvent { Stop, Play, Rewind, Complete }
    //#endregion


    public partial class Transport : Form
    {
        #region Fields
        /// <summary>My logger.</summary>
        readonly Logger _logger = LogManager.CreateLogger("Main");

        /// <summary>Settings.</summary>
        readonly UserSettings _settings;

        /// <summary>Current file.</summary>
        string _fn = "";

        /// <summary>Audio device.</summary>
        readonly AudioClipPlayer? _audioPlayer = null;

        /// <summary>Midi device.</summary>
        readonly MidiClipPlayer? _midiPlayer = null;

        /// <summary>Default device.</summary>
        readonly NullPlayer _nullPlayer = new();

        /// <summary>Current play device.</summary>
        IPlayer _player;

        /// <summary>Listen for new instances.</summary>
        Ipc.Server? _server;

        // /// <summary>Multiprocess logger for debug.</summary>
        // readonly NBagOfTricks.SimpleIpc.MpLog _log = new(Common.LogFileName, "TRNS");

        /// <summary>For tracking mouse moves.</summary>
        int _lastXPos = 0;

        /// <summary>Ready or not.</summary>
        readonly bool _valid = true;

        /// <summary>Dev.</summary>
        readonly bool _debug = true;
        #endregion

        #region Lifecycle
        /// <summary>
        /// Constructor.
        /// </summary>
        public Transport(string fn)
        {
            try
            {
                _fn = fn;

                // Load settings first before initializing.
                string appDir = MiscUtils.GetAppDataDir("ClipPlayer", "Ephemera");
                _settings = (UserSettings)SettingsCore.Load(appDir, typeof(UserSettings));

                InitializeComponent();

                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);

                if (!_debug)
                {
                    ClientSize = new(ClientSize.Width, rtbLog.Top);
                }

                sldVolumeXX.Value = _settings.Volume;
                var pos = _settings.FormGeometry;
                Location = new(pos.X, pos.Y);

                // Init logging.
                LogManager.MinLevelFile = _settings.FileLogLevel;
                LogManager.MinLevelNotif = _settings.NotifLogLevel;
                LogManager.LogMessage += LogManager_LogMessage;
                LogManager.Run(Path.Join(appDir, "log.txt"), 100000);

                _logger.Info("Transport started");

                // Cosmetics.
                toolStrip.Renderer = new ToolStripCheckBoxRenderer() { SelectedColor = _settings.DrawColor };
                progressXX.ForeColor = _settings.DrawColor;
                sldVolumeXX.DrawColor = _settings.DrawColor;
                btnPlayXX.BackColor = _settings.SelectedColor;
                btnLoopXX.BackColor = _settings.SelectedColor;

                // Init the playback devices.
                _nullPlayer = new();
                _nullPlayer.PlayerEvent += Player_Event;
                _player = _nullPlayer;

                try
                {
                    _midiPlayer = new(_settings);
                    _midiPlayer.PlayerEvent += Player_Event;
                }
                catch (Exception)
                {
                    MessageBox.Show($"Invalid midi output device: {_settings.MidiDeviceName}");
                    _valid = false;
                }

                try
                {
                    _audioPlayer = new(_settings);
                    _audioPlayer.PlayerEvent += Player_Event;
                }
                catch (Exception)
                {
                    MessageBox.Show($"Invalid audio output device: {_settings.WavOutDevice}");
                    _valid = false;
                }

                if (!_valid) // TODO2 do like Wavicler? force edit
                {
                    // Disable everything except settings button.
                    sldVolumeXX.Enabled = false;
                    btnPlayXX.Enabled = false;
                    btnLoopXX.Enabled = false;
                    btnRewindXX.Enabled = false;
                    cmbDrumChannelXX.Enabled = false;

                    btnSettingsXX.Click += Settings_Click;
                }
                else
                {
                    // Hook up UI handlers.
                    btnPlayXX.CheckedChanged += (_, __) => { if (btnPlayXX.Checked) _player.Play(); else _player.Pause(); };
                    btnRewindXX.Click += (_, __) => { _player.Rewind(); };
                    sldVolumeXX.ValueChanged += (_, __) => { _player.Volume = sldVolumeXX.Value; };
                    btnSettingsXX.Click += Settings_Click;
                    progressXX.MouseDown += Progress_MouseDown;
                    progressXX.MouseMove += Progress_MouseMove;

                    // Drum channel selection.
                    cmbDrumChannelXX.BackColor = _settings.SelectedColor;
                    for (int i = 0; i < MidiDefs.MAX_CHANNEL; i++)
                    {
                        cmbDrumChannelXX.Items.Add($"{i + 1}");
                    }
                    cmbDrumChannelXX.SelectedIndex = MidiDefs.DEFAULT_DRUM_CHANNEL - 1;
                    cmbDrumChannelXX.SelectedIndexChanged += (_, __) => { _midiPlayer?.DrumChannel = cmbDrumChannelXX.SelectedIndex + 1; };
                }

                // Go-go-go.
                timer.Interval = 50;
                timer.Tick += (sender, args) =>
                {
                    int prog = 0;
                    if (_player is not null)
                    {
                        prog = (int)(_player.Current.TotalMilliseconds * progressXX.Maximum /
                         _player.Length.TotalMilliseconds);
                    }
                    // TODO?? file reader is ahead of the UI but shouldn't exceed 100%.
                    if (prog <= 100) { progressXX.Value = prog; }
                };
                timer.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ClipPlayer failed: {ex.Message}");
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Form is legal now. Init things that want to log.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            if (_valid)
            {
                // Go!
                if (OpenFile())
                {
                    // Start listening for new app instances.
                    _server = new Ipc.Server(Common.PipeName, Common.LogFileName);
                    _server.Receive += Server_IpcReceive;
                    _server.Start();
                }
                else
                {
                    // Bail out
                    Environment.ExitCode = 1;
                    Close();
                }
            }

            base.OnLoad(e);
        }

        /// <summary>
        /// Goodbye.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _settings.FormGeometry = new(Location, Size);
            _settings.Save();
            LogManager.Stop();

            base.OnFormClosing(e);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components is not null))
            {
                components.Dispose();
            }

            _midiPlayer?.Stop();
            _midiPlayer?.Dispose();

            _audioPlayer?.Stop();
            _audioPlayer?.Dispose();

            _server?.Stop();
            _server?.Dispose();

            base.Dispose(disposing);
        }
        #endregion




        /// <summary>Current state.</summary>
        SmState _state = SmState.Stopped;

        ////////////////// To add /////////////////////////
        ToolStripButton btnPlay = new();
        ToolStripButton btnLoop = new();

        void Stop() { }
        void Play() { }
        void Rewind() { }
        void Play_Click(object? sender, EventArgs e) { }




        /// <summary>
        /// General state machine.
        /// </summary>
        void UpdateState(SmEvent @event)
        {
            // Unhook. TODO1 better??
            btnPlay.CheckedChanged -= Play_Click;

            switch (@event, _state)
            {
                case (SmEvent.Stop, _):
                    btnPlay.Checked = false;
                    Stop();
                    break;

                case (SmEvent.Play, _):
                    btnPlay.Checked = true;
                    Play();
                    break;

                case (SmEvent.Rewind, _):
                    Rewind();
                    break;

                case (SmEvent.Complete, _):
                    Rewind();
                    if (btnLoop.Checked)
                    {
                        btnPlay.Checked = true;
                        Play();
                    }
                    else
                    {
                        btnPlay.Checked = false;
                        Stop();
                    }
                    break;

                case (_, _):
                    _state = SmState.Error;
                    _logger.Error("Well, that shouldn't happen!");
                    break;
            }

            // Rehook.
            btnPlay.CheckedChanged += Play_Click;
        }

        //void Player_Event(object? sender, PlayerEventArgs e)
        //{
        //    this.InvokeIfRequired(_ =>
        //    {
        //        switch (_player.State)
        //        {
        //            case RunState.Playing:
        //                break;

        //            case RunState.Paused:
        //                break;

        //            case RunState.Stopped:
        //                break;

        //            case RunState.Complete:
        //                if (_settings.AutoClose)
        //                {
        //                    Environment.Exit(Environment.ExitCode);
        //                }
        //                else
        //                {
        //                    _player.Rewind();
        //                    if (btnLoopXX.Checked)
        //                    {
        //                        _player.Play();
        //                    }
        //                    else
        //                    {
        //                        btnPlayXX.Checked = false;
        //                    }
        //                }
        //                break;

        //            case RunState.Error:
        //                _logger.Error($"Player error: {e.Text}");
        //                _player.Rewind();
        //                btnPlayXX.Checked = false;
        //                break;
        //        }
        //    });
        //}



        #region Play file
        /// <summary>
        /// Open the file to play. Caller has already set _fn to requested file name.
        /// </summary>
        /// <returns></returns>
        bool OpenFile()
        {
            bool ok = true;
            btnPlayXX.Checked = false;
            cmbDrumChannelXX.SelectedIndex = MidiDefs.DEFAULT_DRUM_CHANNEL - 1; // reset

            try
            {
                switch (Path.GetExtension(_fn).ToLower())
                {
                    case ".mid":
                        if (_midiPlayer is null)
                        {
                            _logger.Error("Invalid midi output device");
                            MessageBox.Show("Invalid midi output device");
                            ok = false;
                        }
                        else
                        {
                            _player = _midiPlayer;
                        }
                        break;

                    case ".wav":
                    case ".mp3":
                    case ".m4a":
                    case ".flac":
                        if (_audioPlayer is null)
                        {
                            _logger.Error("Invalid audio output device");
                            MessageBox.Show("Invalid audio output device");
                            ok = false;
                        }
                        else
                        {
                            _player = _audioPlayer;
                        }
                        break;

                    default:
                        MessageBox.Show($"Invalid file: {_fn}");
                        _player = _nullPlayer;
                        ok = false;
                        _fn = "";
                        break;
                }

                if (ok)
                {
                    if (_player.OpenFile(_fn))
                    {
                        Text = $"{Path.GetFileName(_fn)} {_player.GetInfo()}";
                        _logger.Info($"Open file:{_fn}");
                        _player.Volume = sldVolumeXX.Value;
                        _player.Rewind();
                        // Make it so.
                        btnPlayXX.Checked = true;
                    }
                    else
                    {
                        MessageBox.Show("Couldn't open file");
                        _fn = "";
                        ok = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open file: {ex.Message}");
                _fn = "";
                ok = false;
            }

            if (_fn != "")
            {
                _logger.Info($"File to play:{_fn}");
            }

            return ok;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Player_Event(object? sender, PlayerEventArgs e)
        {
            this.InvokeIfRequired(_ =>
            {
                UpdateState(e.Event);

                //switch (_player.State)
                //{
                //    case RunState.Playing:
                //        break;

                //    case RunState.Paused:
                //        break;

                //    case RunState.Stopped:
                //        break;

                //    case RunState.Complete:
                //        if (_settings.AutoClose)
                //        {
                //            Environment.Exit(Environment.ExitCode);
                //        }
                //        else
                //        {
                //            _player.Rewind();
                //            if (btnLoopXX.Checked)
                //            {
                //                _player.Play();
                //            }
                //            else
                //            {
                //                btnPlayXX.Checked = false;
                //            }
                //        }
                //        break;

                //    case RunState.Error:
                //        _logger.Error($"Player error: {e.Text}");
                //        _player.Rewind();
                //        btnPlayXX.Checked = false;
                //        break;
                //}
            });
        }
        #endregion

        #region Pipe event handler
        /// <summary>
        /// Something has arrived.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Server_IpcReceive(object? sender, Ipc.ReceiveEventArgs e)
        {
            this.InvokeIfRequired(_ =>
            {
                if (e.Error)
                {
                    _logger.Warn($"Server error:{e.Message}");
                }
                else if (e.Message == _fn)
                {
                    // Don't try to reopen.
                    _player.Rewind();
                    _player.Play();
                }
                else
                {
                    _fn = e.Message;
                    bool ok = OpenFile();
                    if (!ok)
                    {
                        // Bail out
                        Environment.ExitCode = 1;
                        Close();
                    }
                }
            });
        }
        #endregion

        #region User settings
        /// <summary>
        /// Edit the common options in a property grid.
        /// </summary>
        void Settings_Click(object? sender, EventArgs e)
        {
            var changes = SettingsEditor.Edit(_settings, "User Settings", 450);

            // Detect changes of interest.
            bool restart = false;

            foreach (var (name, cat) in changes)
            {
                switch (name)
                {
                    case "WavOutDevice":
                    case "Latency":
                    case "MidiDeviceName":
                    case "DrawColor":
                    case "SelectedColor":
                        restart = true;
                        break;
                }
            }

            if (restart)
            {
                MessageBox.Show("Restart required for device changes to take effect");
            }

            _settings.Save();
        }
        #endregion

        #region Misc functions
        /// <summary>
        /// Show log events.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void LogManager_LogMessage(object? sender, LogMessageEventArgs e)
        {
            // Usually come from a different thread.
            if (IsHandleCreated)
            {
                this.InvokeIfRequired(_ =>
                {
                    rtbLog.AppendText($"> {e.Message}{Environment.NewLine}");
                    rtbLog.ScrollToCaret();
                });
            }
        }
        #endregion

        #region Mouse processing
        /// <summary>
        /// Handle dragging.
        /// </summary>
        void Progress_MouseDown(object? sender, MouseEventArgs e)
        {
            TimeSpan ts = GetTimeFromMouse(e.X);
            _player.Current = ts;
            Invalidate();
        }

        /// <summary>
        /// Handle mouse position changes.
        /// </summary>
        void Progress_MouseMove(object? sender, MouseEventArgs e)
        {
            if (e.X != _lastXPos)
            {
                TimeSpan ts = GetTimeFromMouse(e.X);
                //                toolTip.SetToolTip(progressXX, ts.ToString(@"mm\:ss\.fff"));
                _lastXPos = e.X;
            }
        }

        /// <summary>
        /// Convert x pos to TimeSpan.
        /// </summary>
        /// <param name="x"></param>
        TimeSpan GetTimeFromMouse(int x)
        {
            int msec = x * (int)_player.Length.TotalMilliseconds / progressXX.Width;
            msec = MathUtils.Constrain(msec, 0, (int)_player.Length.TotalMilliseconds);
            return new TimeSpan(0, 0, 0, 0, msec);
        }
        #endregion

        private void cmbDrumChannelXX_Click(object sender, EventArgs e)
        {

        }
    }
}
