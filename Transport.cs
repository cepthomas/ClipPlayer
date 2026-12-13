using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ephemera.AudioLib;
using Ephemera.MidiLib;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;

namespace ClipPlayer;

public partial class Transport : Form
{
    #region Fields
    /// <summary>My logger.</summary>
    readonly Logger _logger = LogManager.CreateLogger("Main");

    /// <summary>Settings.</summary>
    readonly UserSettings _settings;

    /// <summary>Current file or null if none.</summary>
    string? _fn = null;

    /// <summary>Audio device.</summary>
    readonly AudioClipPlayer _audioPlayer;

    /// <summary>Midi device.</summary>
    readonly MidiClipPlayer _midiPlayer;

    /// <summary>Default device.</summary>
    readonly NullPlayer _nullPlayer = new();

    /// <summary>Current play device.</summary>
    IPlayer _player;

    /// <summary>Listen for new instances.</summary>
    readonly Ipc.Server _server = new();

    // /// <summary>Current state.</summary>
    // SmState _state = SmState.Stopped;

    /// <summary>For tracking mouse moves.</summary>
    int _lastXPos = 0;

    /// <summary>Dev.</summary>
    readonly bool _debug = true;

    ///// <summary>Multiprocess logger for IPC debug.</summary>
    //readonly Ipc.MpLog? _log = Ipc.MpLog.Create("TRANSP");
    #endregion

    #region Lifecycle
    /// <summary>
    /// Constructor.
    /// </summary>
    public Transport(string fn)
    {
        try
        {
            bool ok = true;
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

            sldVolume.Value = _settings.Volume;
            var pos = _settings.FormGeometry;
            Location = new(pos.X, pos.Y);

            // Init logging.
            LogManager.MinLevelFile = _settings.FileLogLevel;
            LogManager.MinLevelNotif = _settings.NotifLogLevel;
            LogManager.LogMessage += LogManager_LogMessage;
            LogManager.Run(Path.Join(appDir, "log.txt"), 100000);

            _logger.Info("Transport started");

            // Cosmetics.
            toolStrip.Renderer = new ToolStripCheckBoxRenderer() { SelectedColor = _settings.SelectedColor };
            progress.DrawColor = _settings.DrawColor;
            sldVolume.DrawColor = _settings.DrawColor;

            // Hook up UI handlers.
            btnPlay.CheckedChanged += (_, __) => { UpdateState(btnPlay.Checked ? SmEvent.Play : SmEvent.Stop); };
            btnRewind.Click += (_, __) => { UpdateState(SmEvent.Rewind); };
            sldVolume.ValueChanged += (_, __) => { _player?.Volume = sldVolume.Value; };
            btnSettings.Click += Settings_Click;
            progress.MouseDown += Progress_MouseDown;
            progress.MouseMove += Progress_MouseMove;

            // Drum channel selection.
            for (int i = 0; i < MidiDefs.MAX_CHANNEL; i++)
            {
                cmbDrumChannel.Items.Add($"{i + 1}");
            }
            cmbDrumChannel.SelectedIndex = MidiDefs.DEFAULT_DRUM_CHANNEL - 1;
            cmbDrumChannel.SelectedIndexChanged += (_, __) => { _midiPlayer?.DrumChannel = cmbDrumChannel.SelectedIndex + 1; };

            // Init the playback devices.
            _player = _nullPlayer;

            try
            {
                _midiPlayer = new(_settings);
                _midiPlayer.PlayerEvent += (_, e) => this.InvokeIfRequired(_ => { UpdateState(e.Event, e.Text); });
            }
            catch (Exception)
            {
                MessageBox.Show($"Invalid midi output device: {_settings.MidiOutDevice}");
                ok = false;
            }

            try
            {
                _audioPlayer = new(_settings);
                _audioPlayer.PlayerEvent += (_, e) => this.InvokeIfRequired(_ => { UpdateState(e.Event, e.Text); });
            }
            catch (Exception)
            {
                MessageBox.Show($"Invalid audio output device: {_settings.WavOutDevice}");
                ok = false;
            }

            if (!ok)
            {
                Settings_Click(null, new());
                Environment.Exit(1);
            }

            // Go-go-go.
            timer.Interval = 50;
            timer.Tick += (sender, args) =>
            {
                int prog = 0;
                if (_player is not null)
                {
                    prog = (int)(_player.Current.TotalMilliseconds * progress.Maximum /
                                 _player.Length.TotalMilliseconds);
                }
                // TODO?? file reader is ahead of the UI but prog exceeds 100%.
                if (prog <= 100) { progress.Value = prog; }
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
        // Go!
        if (OpenFile())
        {
            // Start listening for new app instances. TODO1 retest
            _server.Receive += Server_IpcReceive;
            _server.Start();
        }
        else
        {
            // Bail out.
            Environment.ExitCode = 1;
            Close();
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

    #region State
    /// <summary>
    /// General state machine.
    /// </summary>
    /// <param name="event"></param>
    /// <param name="text"></param>
    void UpdateState(SmEvent @event, string? text = null)
    {
        // Note that btnPlay.Checked tracks whether this is running or not.
        // Prevent reentrance.
        btnPlay.Enabled = false;

        switch (@event)
        {
            case SmEvent.Stop:
                _player.Stop();
                btnPlay.Checked = false;
                break;

            case SmEvent.Play:
                btnPlay.Checked = true;
                _player.Play();
                break;

            case SmEvent.Rewind:
                _player.Rewind();
                break;

            case SmEvent.Complete:
                if (_settings.AutoClose)
                {
                    Environment.Exit(Environment.ExitCode);
                }
                _player.Rewind();
                if (btnLoop.Checked)
                {
                    btnPlay.Checked = true;
                    _player.Play();
                }
                else
                {
                    _player.Stop();
                    btnPlay.Checked = false;
                }
                break;

            case SmEvent.Error:
                _logger.Error($"Player error: {text}");
                _player.Stop();
                _player.Rewind();
                btnPlay.Checked = false;
                break;

            // _:
            //     _logger.Error("Well, that shouldn't happen!");
            //     break;
        }

        btnPlay.Enabled = true;
    }
    #endregion

    #region Play file
    /// <summary>
    /// Open the file to play. Caller has already set _fn to requested file name.
    /// </summary>
    /// <returns></returns>
    bool OpenFile()
    {
 //       bool ok = true;
        UpdateState(SmEvent.Stop);
        cmbDrumChannel.SelectedIndex = MidiDefs.DEFAULT_DRUM_CHANNEL - 1; // reset

        try
        {
            if (_fn is not null)
            {
                switch (Path.GetExtension(_fn).ToLower())
                {
                    case ".mid":
                        if (_midiPlayer is null)
                        {
                            _logger.Error("Invalid midi output device");
                            MessageBox.Show("Invalid midi output device");
                            _fn = null;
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
                            _fn = null;
                        }
                        else
                        {
                            _player = _audioPlayer;
                        }
                        break;

                    default:
                        MessageBox.Show($"Invalid file: {_fn}");
                        _player = _nullPlayer;
                        _fn = null;
                        break;
                }
            }
            if (_fn is not null)
            {
                if (_player.OpenFile(_fn))
                {
                    Text = $"{Path.GetFileName(_fn)} {_player.GetInfo()}";
                    _logger.Info($"Open file:{_fn}");
                    _player.Volume = sldVolume.Value;
                    UpdateState(SmEvent.Rewind);
                    UpdateState(SmEvent.Play);
                }
                else
                {
                    MessageBox.Show("Couldn't open file");
                    _fn = null;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open file: {ex.Message}");
            _fn = null;
        }

        if (_fn is not null)
        {
            _logger.Info($"File to play:{_fn}");
        }

        return _fn is not null;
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
                UpdateState(SmEvent.Rewind);
                UpdateState(SmEvent.Play);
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
                case "MidiOutDevice":
                case "Latency":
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
            progress.ToolTipTextEx = ts.ToString(AudioLibConfig.TimestampFormat);
            _lastXPos = e.X;
        }
    }

    /// <summary>
    /// Convert x pos to TimeSpan.
    /// </summary>
    /// <param name="x"></param>
    TimeSpan GetTimeFromMouse(int x)
    {
        int msec = x * (int)_player.Length.TotalMilliseconds / progress.Width;
        msec = MathUtils.Constrain(msec, 0, (int)_player.Length.TotalMilliseconds);
        return new TimeSpan(0, 0, 0, 0, msec);
    }
    #endregion
}
