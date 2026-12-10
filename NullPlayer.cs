using System;


namespace ClipPlayer
{
    /// <summary>Default player that doesn't do anything.</summary>
    public class NullPlayer : IPlayer
    {
        SmState _state = SmState.Stopped;

        public TimeSpan Length { get; } = new TimeSpan();

        public double Volume { get; set; }

        public TimeSpan Current { get; set; } = new TimeSpan();

        public event EventHandler<PlayerEventArgs>? PlayerEvent;

        public bool OpenFile(string fn) { return true; }

        public string GetInfo() { return "Big dummy"; }

        public NullPlayer() { PlayerEvent?.Invoke(this, new()); }

        public void Play() { _state = SmState.Playing; }

        public void Stop() { _state = SmState.Stopped; }

        public void Pause() { _state = SmState.Paused; }

        public void Rewind() { }

        public void UpdateSettings() { }

        public void Dispose() { }
    }
}
