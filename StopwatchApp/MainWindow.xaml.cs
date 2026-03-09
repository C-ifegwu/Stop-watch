using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StopwatchApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private StopwatchModel _stopwatch;
        private System.Windows.Threading.DispatcherTimer _timer;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// Sets up the timer and UI state.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            
            _stopwatch = new StopwatchModel();
            
            _timer = new System.Windows.Threading.DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            UpdateUI();
        }

        /// <summary>
        /// Handles the tick event of the DispatcherTimer and increments the stopwatch model.
        /// </summary>
        private void Timer_Tick(object? sender, EventArgs e)
        {
            _stopwatch.Tick();
            UpdateUI();
        }

        /// <summary>
        /// Updates the UI elements based on the current state of the StopwatchModel.
        /// Displays the time in the required format: 00:00:00 (hh:mm:ss).
        /// </summary>
        private void UpdateUI()
        {
            TimerLabel.Text = $"{_stopwatch.Hours:D2}:{_stopwatch.Minutes:D2}:{_stopwatch.Seconds:D2} (hh:mm:ss)";
            
            if (_stopwatch.IsStopped)
            {
                StatusLabel.Text = "Stopped";
            }
            else if (_stopwatch.IsRunning)
            {
                StatusLabel.Text = "Running";
            }
            else if (_stopwatch.Hours == 0 && _stopwatch.Minutes == 0 && _stopwatch.Seconds == 0)
            {
                StatusLabel.Text = "Ready";
            }
            else
            {
                StatusLabel.Text = "Paused";
            }
        }

        /// <summary>
        /// Starts the stopwatch and the UI timer.
        /// </summary>
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Start();
            _timer.Start();
            UpdateUI();
        }

        /// <summary>
        /// Pauses the stopwatch.
        /// </summary>
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Pause();
            _timer.Stop();
            UpdateUI();
        }

        /// <summary>
        /// Resumes the stopwatch from its paused state.
        /// </summary>
        private void ResumeButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Resume();
            if (_stopwatch.IsRunning)
            {
                _timer.Start();
            }
            UpdateUI();
        }

        /// <summary>
        /// Resets the stopwatch back to zero.
        /// </summary>
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Reset();
            _timer.Stop();
            UpdateUI();
        }

        /// <summary>
        /// Stops the stopwatch completely, leaving the last time displayed.
        /// </summary>
        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Stop();
            _timer.Stop();
            UpdateUI();
        }
    }
}
