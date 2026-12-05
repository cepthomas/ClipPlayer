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


// TODO1 WasapiPlayer implements IWavePosition. GetPosition() returns the number of bytes the device
// has actually rendered (driven by the audio clock), which is not the same as the read position
// of your source stream.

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

        #region Properties
        /// <inheritdoc />
        public RunState State { get; set; } = RunState.Stopped;

        /// <inheritdoc />
        public TimeSpan Length { get; private set; } = TimeSpan.Zero;

        /// <inheritdoc />
        public TimeSpan Current
        {
            get { return _afr is null ? new() : _afr.CurrentTime; }
            set { _afr?.CurrentTime = value < Length ? value : Length; }
        }

        ///// <inheritdoc />
        //public bool Valid { get { return _player is not null && _afr is not null; } }

        /// <inheritdoc />
        public double Volume
        {
            get { return _volume; }
            set { _volume = MathUtils.Constrain(value, 0.0, 1.0); _player.Volume = (float)_volume; }
        }
        #endregion

        #region Events
        /// <inheritdoc />
        public event EventHandler<ProgressChangeEventArgs>? ProgressChange;

        ///// <summary>Wave playing done.</summary>
        //public event EventHandler<StoppedEventArgs>? PlaybackStopped;
        #endregion

        #region Lifecycle
        /// <summary>
        /// Constructor.
        /// </summary>
        public AudioClipPlayer(UserSettings settings)
        {
            _settings = settings;

            // Housecleaning.
            if (_settings.TempPath != "")
            {
                Directory.EnumerateFiles(_settings.TempPath, "_resampled_*.*").ForEach(f => File.Delete(f));
            }

            // Create output device.
            bool unplugged = false;
            foreach (var dev in new MMDeviceEnumerator().
                EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active | DeviceState.Unplugged).
                Where(dev => dev.FriendlyName == _settings.WavOutDevice))
            {
                if (dev.State == DeviceState.Active) { _dev = dev; }
                else if (dev.State == DeviceState.Unplugged) { unplugged = true; }
                break;
            }

            if (unplugged)
            {
                throw new AudioLibException($"Device not plugged in: {_settings.WavOutDevice}");
            }
            else if (_dev is null)
            {
                throw new AudioLibException($"Invalid device: {_settings.WavOutDevice}");
            }

            // Good to go. Init wasapi. https://naudio.github.io/NAudio/docs/WasapiPlayer.html
            _player = new WasapiPlayerBuilder()
                .WithDevice(_dev)               // default: system default render device
                //.WithExclusiveMode()          // default: shared mode
                //.WithEventSync()              // default: event sync (vs WithPollingSync)
                .WithLatency(_settings.Latency)  // default: 200ms
                //.WithLowLatency()             // try IAudioClient3 shared-mode low latency
                .WithRawMode()                  // bypass system audio enhancements
                //.WithMmcssThreadPriority("Pro Audio")
                //.WithCategory(AudioStreamCategory.Media)
                .Build();

            _player.PlaybackStopped += Player_PlaybackStopped;
            _player.Volume = (float)_settings.Volume;
        }

        /// <summary>
        /// Shutdown.
        /// </summary>
        public void Dispose()
        {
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
            var afr = new AudioFileReader(fn);


            //using var afr = new AudioFileReader(fn);
            //// If sample rate doesn't match, create a resampled temp file.
            //if (afr.WaveFormat.SampleRate != AudioLibConfig.SampleRate)
            //{
            //    var sprov = new WdlResamplingSampleProvider(afr, AudioLibConfig.SampleRate);

            //    string tfn = $"_resampled_{Path.GetFileName(fn)}";
            //    string tpath = _settings.TempPath != "" ? _settings.TempPath : Path.GetDirectoryName(fn)!;

            //    WaveFileWriter.CreateWaveFile16(Path.Join(tpath, tfn), sprov);
            //    _afr = new AudioFileReader(Path.Join(tpath, tfn));
            //}
            //else
            //{
            //    _afr = afr;
            //}

            _afr = afr;

            Length = _afr.TotalTime;


            // Run >>>>>>>>>>>>>>>
            // Usage mirrors any other IWavePlayer: call Init with your source, Play to start, Stop to stop,
            // and subscribe to PlaybackStopped to know when playback ends. If a SynchronizationContext
            // is present when the player is constructed (e.g. on a UI thread), PlaybackStopped is raised
            // on that context.
            // using var audioFile = new AudioFileReader(fn);
            // player.Init(audioFile);
            // player.Play();
            // while (player.PlaybackState == PlaybackState.Playing)
            // {
            //     System.Threading.Thread.Sleep(500);
            // }

            _player.Init(_afr);
            _afr.Position = 0; // rewind

            //var schan = new SampleChannel(_afr, true);
            //schan.PreVolumeMeter += SampleChannel_PreVolumeMeter;
            //_provSwap.SetInput(schan);

            //// orig
            //// Create reader.
            //var sampleChannel = new SampleChannel(_afr, false);
            //sampleChannel.PreVolumeMeter += SampleChannel_PreVolumeMeter;
            //var postVolumeMeter = new MeteringSampleProvider(sampleChannel);
            ////postVolumeMeter.StreamVolume += PostVolumeMeter_StreamVolume;
            //_waveOutSwapper.SetInput(postVolumeMeter);

            return ok;
        }

        /// <inheritdoc />
        public string GetInfo()
        {
            return Length.ToString(@"mm\:ss\.fff");
        }

        /// <inheritdoc />
        public RunState Play()
        {
            if (_afr is not null)//  Valid)
            {
                _player.Play();
                if (_player.PlaybackState == PlaybackState.Stopped || _player.PlaybackState == PlaybackState.Paused)
                {
                    State = RunState.Playing;
                }
            }
            return State;
        }

        /// <inheritdoc />
        public RunState Stop()
        {
            if (_afr is not null)//  Valid)
            {
                _player.Stop();
                State = RunState.Stopped;
            }
            return State;
        }

        /// <inheritdoc />
        public void Rewind()
        {
            Current = TimeSpan.Zero;
        }

        /// <inheritdoc />
        public void UpdateSettings()
        {
            // nada
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Usually end of file but could be error.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Player_PlaybackStopped(object? sender, StoppedEventArgs e)
        {
            var evt = new ProgressChangeEventArgs() { Progress = 100 };
            State = RunState.Complete;

            if (e.Exception is not null)
            {
                evt.Error = e.Exception.Message;
                evt.Progress = 0;
            }

            ProgressChange?.Invoke(this, evt);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void SampleChannel_PreVolumeMeter(object? sender, StreamVolumeEventArgs e)
        {
            int prog = 100 * (int)Current.TotalMilliseconds / (int)Length.TotalMilliseconds;
            ProgressChange?.Invoke(this, new ProgressChangeEventArgs()
            {
                Progress = prog
            });
        }
        #endregion
    }
}
