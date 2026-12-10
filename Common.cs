using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Ephemera.NBagOfTricks;


namespace ClipPlayer
{
    public class Common
    {
        /// <summary>Client/server comm id.</summary>
        public static string PipeName { get { return "5826C396-B847-4F86-87A0-52475EDC0082"; } }

        /// <summary>Shared log file.</summary>
        public static string LogFileName { get { return MiscUtils.GetAppDataDir("ClipPlayer", "Ephemera") + @"\mplog.txt"; } }
    }

    #region Types
    /// <summary>State machine state.</summary>
    public enum SmState { Stopped, Playing, Paused, Complete, Error }

    /// <summary>State machine input.</summary>
    public enum SmEvent { Stop, Play, Rewind, Complete, Error }

    /// <summary>Player has something to say or show.</summary>
    public class PlayerEventArgs : EventArgs
    {
        /// <summary>What we be.</summary>
        public SmEvent Event { get; set; } = SmEvent.Stop;

        /// <summary>Optional info/error.</summary>
        public string? Text { get; set; } = null;
    }
    #endregion

    interface IPlayer : IDisposable
    {
        // /// <summary>What are we doing right now.</summary>
        // RunState State { get; }

        /// <summary>Total length.</summary>
        TimeSpan Length { get; }

        /// <summary>Current time.</summary>
        TimeSpan Current { get; set; }

        /// <summary>Current volume.</summary>
        double Volume { get; set; }

        /// <summary>Something changed event.</summary>
        event EventHandler<PlayerEventArgs>? PlayerEvent;

        /// <summary>Open playback file in player.</summary>
        bool OpenFile(string fn);

        /// <summary>User friendly stuff.</summary>
        string GetInfo();

        /// <summary>Start playback.</summary>
        void Play();

        /// <summary>Stop playback.</summary>
        void Stop();

        /// <summary>Pause playback.</summary>
        void Pause();

        /// <summary>Return to beginning.</summary>
        void Rewind();
    }
}
