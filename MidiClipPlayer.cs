using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using NAudio.Midi;
using Ephemera.NBagOfTricks;
using Ephemera.MidiLib;
using System.Linq;


namespace ClipPlayer;

/// <summary>
/// A "good enough" midi player.
/// There are some limitations: Windows multimedia timer has 1 msec resolution at best. This causes a trade-off between
/// ppq resolution and accuracy. The timer is also inherently wobbly.
/// </summary>
sealed class MidiClipPlayer : IPlayer
{
    #region Fields
    /// <summary>All about me.</summary>
    UserSettings _settings;

    /// <summary>Midi boss.</summary>
    readonly MidiManager MM = new();

    /// <summary>Midi outputs by channel number.</summary>
    readonly Dictionary<int, MidiOutput> _mouts = [];

    /// <summary>The fast timer.</summary>
    readonly MmTimerEx _mmTimer = new();

    /// <summary>Are we?</summary>
    bool _playing = false;

    /// <summary>Period.</summary>
    double _msecPerSubbeat = 0;

    ///<summary>The internal collection of events. The key is the tick/time to send the list.</summary>
    readonly Dictionary<int, List<MidiEvent>> _playEvents = [];

    /// <summary>Total length in ticks.</summary>
    int _length;

    /// <summary>Current position in ticks.</summary>
    int _currentPosition;

    /// <summary>Current tempo. Initialize to default in case the file doesn't supply one.</summary>
    int _tempo = 100;
    #endregion
    
    #region Properties - interface implementation
    /// <inheritdoc />
    public TimeSpan Length { get { return new TimeSpan(0, 0, 0, 0, (int)(_length * _msecPerSubbeat)); } }

    /// <inheritdoc />
    public double Volume { get; set; }

    /// <inheritdoc />
    public TimeSpan Current
    {
        get { return new TimeSpan(0, 0, 0, 0, (int)(_currentPosition * _msecPerSubbeat)); }
        set { _currentPosition = (int)(value.TotalMilliseconds / _msecPerSubbeat); _currentPosition = MathUtils.Constrain(_currentPosition, 0, _length); }
    }
    #endregion

    #region Properties - other
    /// <summary>Some midi files have drums on a different channel so allow the user to re-map.</summary>
    public int DrumChannel { get; set; } = MidiDefs.DEFAULT_DRUM_CHANNEL;
    #endregion

    #region Events - interface implementation
    /// <inheritdoc />
    public event EventHandler<PlayerEventArgs>? PlayerEvent;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Normal constructor.
    /// </summary>
    public MidiClipPlayer(UserSettings settings)
    {
        _settings = settings;

        // Actual channel numbers are unknown so make a default pass-through set.
        for (int i = MidiDefs.MIN_CHANNEL; i <= MidiDefs.MAX_CHANNEL; i++)
        {
            _mouts.Add(i, MM.OpenMidiOutput(_settings.MidiOutDevice, i, $"Ch{i}"));
        }
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    public void Dispose()
    {
        // Stop and destroy mmtimer.
        MM.Dispose();
        _mmTimer.Stop();
        _mmTimer.Dispose();

        // Wait a bit in case there are some lingering events.
        System.Threading.Thread.Sleep(100);
    }
    #endregion

    #region Public Functions - interface implementation
    /// <inheritdoc />
    public bool OpenFile(string fn)
    {
        _mmTimer.Stop();

        _currentPosition = 0;
        _length = 0;
        _playEvents.Clear();

        // Get events.
        var mfile = new MidiFile(fn, true);
        var sourceEvents = mfile.Events;

        // Store local.
        for (int trackNum = 0; trackNum < sourceEvents.Tracks; trackNum++)
        {
            foreach (var te in sourceEvents.GetTrackEvents(trackNum))
            {
                // Scale to internal.
                int subbeat = (int)te.AbsoluteTime * MusicTime.SubbeatsPerBeat / sourceEvents.DeltaTicksPerQuarterNote;

                // Other ops of interest.
                switch (te)
                {
                    case TempoEvent evt:
                        _tempo = (int)evt.Tempo;
                        break;
                }

                // Add to our collection.
                _playEvents.AddLazy(subbeat, te);
                _length = Math.Max(_length, subbeat);
            }
        }

        // Calculate the actual period.
        _msecPerSubbeat = 1000 * (60.0 / _tempo) / MusicTime.SubbeatsPerBeat;

        // Round total up to next beat.
        MusicTime bt = new();
        bt.Set(_length, SnapType.Beat, true);
        _length = Math.Max(_length, bt.Tick);

        // Create periodic timer.
        _mmTimer.SetTimer(_msecPerSubbeat > 1.0 ? (int)Math.Round(_msecPerSubbeat) : 1, MmTimerCallback);
        _mmTimer.Start();

        return true;
    }

    /// <inheritdoc />
    public string GetInfo()
    {
        MusicTime bt = new(_length);
        var (bar, beat, tick) = bt.Parts;
        string s = $"{_tempo} bpm {Length:mm\\:ss\\.fff} ({bar}:{beat}:{tick:00})";
        return s;
    }

    /// <inheritdoc />
    public void Play()
    {
        _playing = true;
    }

    /// <inheritdoc />
    public void Stop()
    {
        _playing = false;
        MM.KillAll();
    }

    /// <inheritdoc />
    public void Rewind()
    {
        _currentPosition = 0;
    }
    #endregion

    #region Private Functions
    /// <summary>
    /// Multimedia timer callback. Synchronously outputs the next midi events.
    /// </summary>
    void MmTimerCallback(double totalElapsed, double periodElapsed)
    {
        if (_playing)
        {
            if (_playEvents.TryGetValue(_currentPosition, out List<MidiEvent>? value))
            {
                // Process any sequence steps.
                foreach (var mevt in value)
                {
                    // Maybe fix channel for drums.
                    var ch = (mevt.Channel == DrumChannel) ? MidiDefs.DEFAULT_DRUM_CHANNEL : mevt.Channel;

                    switch (mevt)
                    {
                        case NoteOnEvent evt:
                            if (evt.Channel == DrumChannel && evt.Velocity == 0)
                            {
                                // Skip drum noteoffs as windows GM doesn't like them.
                            }
                            else
                            {
                                // Adjust volume and maybe channel. Also NAudio NoteLength bug.
                                NoteOn non = new(ch, evt.NoteNumber, (int)(evt.Velocity * Volume), new(evt.AbsoluteTime));
                                SendMidi(non);
                            }
                            break;

                        case NoteEvent evt:
                            if (evt.Channel == DrumChannel)
                            {
                                // Skip drum noteoffs as windows GM doesn't like them.
                            }
                            else
                            {
                                NoteOff noff = new(ch, evt.NoteNumber, new(evt.AbsoluteTime));
                                SendMidi(noff);
                            }
                            break;

                        case PatchChangeEvent evt:
                            Patch pt = new(ch, evt.Patch, new(evt.AbsoluteTime));
                            SendMidi(pt);
                            break;

                        case ControlChangeEvent evt:
                            Controller ctrl = new(ch, evt.Controller, evt.ControllerValue, new(evt.AbsoluteTime));
                            SendMidi(ctrl);
                            break;

                        // All others ignore.
                        default:
                            //var smmmm = mevt.GetAsShortMessage();
                            //Other other = new(mevt.Channel, mevt.GetAsShortMessage(), new(mevt.AbsoluteTime));
                            //SendMidi(other);
                            break;
                    }
                }
            }

            // Bump time. Check for end of play. Client will take care of transport control.
            _currentPosition += 1;
            if (_currentPosition >= _length)
            {
                _playing = false;
                PlayerEvent?.Invoke(this, new() { Event = SmEvent.Complete });
            }
        }
    }

    /// <summary>
    /// Send it.
    /// </summary>
    /// <param name="evt"></param>
    void SendMidi(BaseEvent evt)
    {
        _mouts[evt.MidiChannel].Send(evt);
    }
    #endregion
}
