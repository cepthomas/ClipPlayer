using System;


namespace ClipPlayer
{
    /// <summary>Default player that doesn't do anything.</summary>
    public class NullPlayer : IPlayer
    {
        public RunState State { get; private set; } = RunState.Stopped;

        public TimeSpan Length { get; } = new TimeSpan();

        public double Volume { get; set; }

        public TimeSpan Current { get; set; } = new TimeSpan();

        public event EventHandler<StateChangeEventArgs>? StateChange;

        public bool OpenFile(string fn) { return true; }

        public string GetInfo() { return "Big dummy"; }

        public NullPlayer() { StateChange?.Invoke(this, new()); }

        public void Play() { State = RunState.Playing; }

        public void Stop() { State = RunState.Stopped; }

        public void Pause() { State = RunState.Paused; }

        public void Rewind() { }

        public void UpdateSettings() { }

        public void Dispose() { }
    }
}
