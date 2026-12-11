using System;


namespace ClipPlayer
{
    /// <summary>Default player that doesn't do anything.</summary>
    public class NullPlayer : IPlayer
    {
        public TimeSpan Length { get; } = new TimeSpan();

        public double Volume { get; set; }

        public TimeSpan Current { get; set; } = new TimeSpan();

        public event EventHandler<PlayerEventArgs>? PlayerEvent;

        public bool OpenFile(string fn) { return true; }

        public string GetInfo() { return "Big dummy"; }

        public NullPlayer() { PlayerEvent?.Invoke(this, new()); }

        public void Play() { }

        public void Stop() { }

        public void Pause() { }

        public void Rewind() { }

        public void UpdateSettings() { }

        public void Dispose() { }
    }
}
