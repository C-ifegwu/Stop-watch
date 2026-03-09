using System;

namespace StopwatchApp
{
    /// <summary>
    /// Represents the data and core logic for the Stopwatch application.
    /// Handles ticking and maintaining time state (Hours, Minutes, Seconds).
    /// </summary>
    public class StopwatchModel
    {
        /// <summary>
        /// Gets the elapsed hours.
        /// </summary>
        public int Hours { get; private set; }

        /// <summary>
        /// Gets the elapsed minutes.
        /// </summary>
        public int Minutes { get; private set; }

        /// <summary>
        /// Gets the elapsed seconds.
        /// </summary>
        public int Seconds { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the stopwatch is currently running.
        /// </summary>
        public bool IsRunning { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the stopwatch is completely stopped.
        /// </summary>
        public bool IsStopped { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="StopwatchModel"/> class and resets the timer.
        /// </summary>
        public StopwatchModel()
        {
            Reset();
        }

        /// <summary>
        /// Starts the stopwatch from 00:00:00.
        /// </summary>
        public void Start()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
            IsRunning = true;
            IsStopped = false;
        }

        /// <summary>
        /// Pauses the stopwatch at the current time.
        /// </summary>
        public void Pause()
        {
            IsRunning = false;
        }

        /// <summary>
        /// Resumes the stopwatch from the last paused time.
        /// </summary>
        public void Resume()
        {
            if (!IsStopped)
            {
                IsRunning = true;
            }
        }

        /// <summary>
        /// Resets the stopwatch back to 00:00:00.
        /// </summary>
        public void Reset()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
            IsRunning = false;
            IsStopped = false;
        }

        /// <summary>
        /// Stops the stopwatch completely without clearing the last recorded time.
        /// </summary>
        public void Stop()
        {
            IsRunning = false;
            IsStopped = true;
        }

        /// <summary>
        /// Increments the time by one second and updates minutes and hours if necessary.
        /// </summary>
        public void Tick()
        {
            if (IsRunning)
            {
                Seconds++;
                if (Seconds >= 60)
                {
                    Seconds = 0;
                    Minutes++;
                    if (Minutes >= 60)
                    {
                        Minutes = 0;
                        Hours++;
                    }
                }
            }
        }
    }
}
