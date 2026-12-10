using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Linq;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using Ephemera.NBagOfTricks;
using Ephemera.AudioLib;


namespace ClipPlayer
{
    sealed class AudioClipPlayer : IPlayer
    {
        #region Fields
        /// <summary>My config.</summary>
        readonly UserSettings _settings;

        /// <summary>Wave output play device.</summary>
        readonly MMDevice? _dev = null;

        /// <summary>Wave output device.</summary>
        readonly WasapiPlayer _player;

        /// <summary>Input device for audio player.</summary>
        readonly SwappableSampleProvider _provSwap = new(2);

        /// <summary>Wave input.</summary>
        AudioFileReader? _afr = null;

        /// <summary>Current volume.</summary>
        double _volume = 0.5;
        #endregion

        #region Properties - interface implementation
        // /// <inheritdoc />
        // public RunState State { get; private set; } = RunState.Stopped;

        /// <inheritdoc />
        public TimeSpan Length { get; private set; } = TimeSpan.Zero;

        /// <inheritdoc />
        /// <remarks>
        /// Note that this is somewhat inaccurate (esp for small values) but is
        /// good enough for UI progress. Sample accurate progress requires fussing with
        /// player.GetPosition() and player.OutputWaveFormat.AverageBytesPerSecond.
        /// https://markheath.net/post/2011/5/19/naudio-and-playbackstopped-problem
        /// </remarks>
        public TimeSpan Current
        {
            get { return _afr is null ? new() : _afr.CurrentTime; }
            set { _afr?.CurrentTime = value < Length ? value : Length; }
        }

        /// <inheritdoc />
        public double Volume
        {
            get { return _volume; }
            set { _volume = MathUtils.Constrain(value, 0.0, 1.0); _player.Volume = (float)_volume; }
        }
        #endregion

        #region Events - interface implementation
        /// <inheritdoc />
        public event EventHandler<PlayerEventArgs>? PlayerEvent;
        #endregion

        #region Lifecycle
        /// <summary>
        /// Constructor.
        /// </summary>
        public AudioClipPlayer(UserSettings settings)
        {
            _settings = settings;

            // Create output device.
            _dev = AudioUtils.OpenDevice(_settings.WavOutDevice);

            // Good to go. Init wasapi. https://naudio.github.io/NAudio/docs/WasapiPlayer.html
            _player = new WasapiPlayerBuilder()
                .WithDevice(_dev)               // default: system default render device
                .WithLatency(_settings.Latency) // default: 200ms
                .WithRawMode()                  // bypass system audio enhancements
                .Build();

            //.WithExclusiveMode()          // default: shared mode
            //.WithEventSync()              // default: event sync (vs WithPollingSync)
            //.WithLowLatency()             // try IAudioClient3 shared-mode low latency
            //.WithMmcssThreadPriority("Pro Audio")
            //.WithCategory(AudioStreamCategory.Media)

            _player.Volume = (float)_settings.Volume;
            _player.PlaybackStopped += Player_PlaybackStopped;
        }

        /// <summary>
        /// Shutdown.
        /// </summary>
        public void Dispose()
        {
            _player.Stop();
            _player.Dispose();
            _afr?.Dispose();
        }
        #endregion

        #region Public Functions
        /// <inheritdoc />
        public bool OpenFile(string fn)
        {
            bool ok = true;

            // Clean up first.
            _afr?.Dispose();

            // Create input.
            _afr = new AudioFileReader(fn);

            Length = _afr.TotalTime;

            _player.Init(_afr);

            return ok;
        }

        /// <inheritdoc />
        public void Play()
        {
            _player.Play();
            //State = RunState.Playing;
        }

        /// <inheritdoc />
        public void Stop()
        {
            // Set state first so callback knows reason.
            //State = RunState.Stopped;
            _player.Stop();
            Rewind();
        }

        /// <inheritdoc />
        public void Pause()
        {
            // Set state first so callback knows reason.
            //State = RunState.Paused;
            _player.Pause();
        }

        /// <inheritdoc />
        public void Rewind()
        {
            Current = TimeSpan.Zero;
        }

        /// <inheritdoc />
        public string GetInfo()
        {
            return Length.ToString(@"mm\:ss\.fff");
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Happens at:
        ///   - end of file
        ///   - pause() or stop()
        ///   - playback error
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Player_PlaybackStopped(object? sender, StoppedEventArgs e)
        {
            var evt = new PlayerEventArgs();

            if (e.Exception is not null)
            {
                evt.Event = SmEvent.Error;
                evt.Text = e.Exception.Message;
                PlayerEvent?.Invoke(this, evt);
            }
            else if (_afr.Position >= _afr.Length - 1)
            {
                // _afr.Position = 0;
                // Done, notify
                evt.Event = SmEvent.Complete;
                PlayerEvent?.Invoke(this, evt);
            }
            else
            {
                // Paused, don't notify.
            }

            //switch (State, e.Exception)
            //{
            //    case (_, not null):
            //        evt.Event = SmEvent.Error;
            //        evt.Text = e.Exception.Message;
            //        PlayerEvent?.Invoke(this, evt);
            //        break;

            //    case (RunState.Paused, null):
            //        // don't notify
            //        break;

            //    case (_, null):
            //        // _afr.Position = 0;
            //        // notify
            //        State = RunState.Complete;
            //        PlayerEvent?.Invoke(this, evt);
            //        break;
            //}

            // if (e.Exception is null) // normal
            // {
            //     // Debug.WriteLine($"Player_PlaybackStopped:{_player.GetPosition()}");

            //     if (State == RunState.Paused)
            //     {
            //         // don't notify
            //     }
            //     else
            //     {
            //         // _afr.Position = 0;
            //         // notify
            //         State = RunState.Complete;
            //         StateChange?.Invoke(this, evt);
            //     }
            // }
            // else // error
            // {
            //     State = RunState.Error;
            //     evt.Text = e.Exception.Message;
            //     StateChange?.Invoke(this, evt);
            // }
        }
        #endregion
    }
}
