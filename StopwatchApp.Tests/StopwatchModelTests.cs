using System;
using Xunit;
using StopwatchApp;

namespace StopwatchApp.Tests
{
    public class StopwatchModelTests
    {
        [Fact]
        public void InitialState_ValuesAreZeroAndNotRunning()
        {
            var model = new StopwatchModel();

            Assert.Equal(0, model.Hours);
            Assert.Equal(0, model.Minutes);
            Assert.Equal(0, model.Seconds);
            Assert.False(model.IsRunning);
            Assert.False(model.IsStopped);
        }

        [Fact]
        public void Start_ResetsValuesAndStartsRunning()
        {
            var model = new StopwatchModel();
            model.Start();

            Assert.True(model.IsRunning);
            Assert.False(model.IsStopped);
        }

        [Fact]
        public void Pause_StopsRunningButKeepsValues()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Tick(); // 1 second
            
            model.Pause();

            Assert.False(model.IsRunning);
            Assert.False(model.IsStopped);
            Assert.Equal(1, model.Seconds);
        }

        [Fact]
        public void Resume_StartsRunningFromPausedState()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Pause();
            model.Resume();

            Assert.True(model.IsRunning);
            Assert.False(model.IsStopped);
        }

        [Fact]
        public void Reset_ClearsValuesAndStopsRunning()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Tick();
            
            model.Reset();

            Assert.Equal(0, model.Hours);
            Assert.Equal(0, model.Minutes);
            Assert.Equal(0, model.Seconds);
            Assert.False(model.IsRunning);
            Assert.False(model.IsStopped);
        }

        [Fact]
        public void Stop_StopsRunningAndMarksAsStopped()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Tick();

            model.Stop();

            Assert.False(model.IsRunning);
            Assert.True(model.IsStopped);
        }

        [Fact]
        public void Resume_WhenStopped_DoesNotResume()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Stop();

            model.Resume();

            Assert.False(model.IsRunning);
            Assert.True(model.IsStopped);
        }

        [Fact]
        public void Tick_WhenRunning_IncrementsSeconds()
        {
            var model = new StopwatchModel();
            model.Start();
            model.Tick();

            Assert.Equal(1, model.Seconds);
            Assert.Equal(0, model.Minutes);
        }

        [Fact]
        public void Tick_60Seconds_IncrementsMinutes()
        {
            var model = new StopwatchModel();
            model.Start();

            for (int i = 0; i < 60; i++)
            {
                model.Tick();
            }

            Assert.Equal(0, model.Seconds);
            Assert.Equal(1, model.Minutes);
            Assert.Equal(0, model.Hours);
        }

        [Fact]
        public void Tick_60Minutes_IncrementsHours()
        {
            var model = new StopwatchModel();
            model.Start();

            for (int i = 0; i < 3600; i++)
            {
                model.Tick();
            }

            Assert.Equal(0, model.Seconds);
            Assert.Equal(0, model.Minutes);
            Assert.Equal(1, model.Hours);
        }

        [Fact]
        public void Tick_WhenNotRunning_DoesNothing()
        {
            var model = new StopwatchModel();
            model.Tick();

            Assert.Equal(0, model.Seconds);
            
            model.Start();
            model.Pause();
            model.Tick();

            Assert.Equal(0, model.Seconds);
        }
    }
}
