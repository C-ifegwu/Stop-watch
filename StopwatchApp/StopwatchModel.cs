using System;

namespace StopwatchApp
{
    public class StopwatchModel
    {
        public int Hours { get; private set; }
        public int Minutes { get; private set; }
        public int Seconds { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsStopped { get; private set; }

        public StopwatchModel()
        {
            Reset();
        }

        public void Start()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
            IsRunning = true;
            IsStopped = false;
        }

        public void Pause()
        {
            IsRunning = false;
        }

        public void Resume()
        {
            if (!IsStopped)
            {
                IsRunning = true;
            }
        }

        public void Reset()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
            IsRunning = false;
            IsStopped = false;
        }

        public void Stop()
        {
            IsRunning = false;
            IsStopped = true;
        }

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
