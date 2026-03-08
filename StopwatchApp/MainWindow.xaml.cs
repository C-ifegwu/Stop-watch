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

        public MainWindow()
        {
            InitializeComponent();
            
            _stopwatch = new StopwatchModel();
            
            _timer = new System.Windows.Threading.DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            UpdateUI();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _stopwatch.Tick();
            UpdateUI();
        }

        private void UpdateUI()
        {
            TimerLabel.Text = $"{_stopwatch.Hours:D2}:{_stopwatch.Minutes:D2}:{_stopwatch.Seconds:D2}";
            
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

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Start();
            _timer.Start();
            UpdateUI();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Pause();
            _timer.Stop();
            UpdateUI();
        }

        private void ResumeButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Resume();
            if (_stopwatch.IsRunning)
            {
                _timer.Start();
            }
            UpdateUI();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Reset();
            _timer.Stop();
            UpdateUI();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _stopwatch.Stop();
            _timer.Stop();
            UpdateUI();
        }
    }
}
