using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace Complex_Fourie_Transform
{
    public partial class SetupView : UserControl
    {
        private readonly SignalModel signalModel;

        public SetupView(SignalModel model)
        {
            InitializeComponent();
            signalModel = model;

            // Bind DataGrid
            SignalGrid.ItemsSource = signalModel.Components;

            // Initial plot
            DrawSignal();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(AmplitudeBox.Text, out double amp) &&
                double.TryParse(PhaseBox.Text, out double phase) &&
                double.TryParse(FrequencyBox.Text, out double freq))
            {
                signalModel.Components.Add(new SignalComponent
                {
                    Amplitude = amp,
                    Phase = phase,
                    Frequency = freq
                });

                DrawSignal();
            }
            else
            {
                MessageBox.Show("Please enter valid numbers for Amplitude, Phase, and Frequency.");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SignalGrid.SelectedItem is SignalComponent selected)
            {
                signalModel.Components.Remove(selected);
                DrawSignal();
            }
        }

        private void DrawSignal()
        {
            var model = new PlotModel { Title = "Signal Overview" };

            // Axes
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Time [s]" });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Amplitude", MinimumPadding = 0.1, MaximumPadding = 0.1 });

            var series = new LineSeries { Color = OxyColors.Lime };

            if (!signalModel.Components.Any())
            {
                SignalPlot.Model = model;
                return;
            }

            // Compute total time: 2x slowest period, handle DC (freq=0)
            double slowestFreq = signalModel.Components.Where(c => c.Frequency > 0).DefaultIfEmpty(new SignalComponent { Frequency = 1 }).Min(c => c.Frequency);
            double totalTime = 2.0 / slowestFreq;

            int samples = 500;

            for (int i = 0; i < samples; i++)
            {
                double t = i * totalTime / samples;
                double y = signalModel.Components.Sum(c =>
                {
                    if (c.Frequency == 0)
                        return c.Amplitude;   // DC component
                    return c.Amplitude * Math.Sin(2 * Math.PI * c.Frequency * t + c.Phase * Math.PI / 180.0);
                });

                series.Points.Add(new DataPoint(t, y));
            }

            model.Series.Add(series);

            // Auto-scale Y-axis with 10% headroom
            double maxY = series.Points.Max(p => p.Y);
            double minY = series.Points.Min(p => p.Y);

            if (Math.Abs(maxY - minY) < 1e-6)
            {
                // Handle flat line: expand range slightly
                maxY += 0.5;
                minY -= 0.5;
            }
            else
            {
                double range = maxY - minY;
                maxY += 0.05 * range;
                minY -= 0.05 * range;
            }

            model.Axes[1].Minimum = minY;
            model.Axes[1].Maximum = maxY;

            SignalPlot.Model = model;
        }

        private void DeleteAll_Click(object sender, RoutedEventArgs e)
        {
            signalModel.Components.Clear();  // Clear all components
            DrawSignal();                    // Redraw plot
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            var rnd = new Random();

            signalModel.Components.Clear(); // Start fresh

            int count = rnd.Next(1, 11);   // 1..10 components

            for (int i = 0; i < count; i++)
            {
                var component = new SignalComponent
                {
                    Amplitude = Math.Round(rnd.NextDouble() * 5 + 0.5, 0),     // 0.5 .. 5.5
                    Phase = Math.Round(rnd.NextDouble() * 360 - 180, 0),       // -180..180 degrees
                    Frequency = Math.Round(rnd.NextDouble() * 100, 0)           // 0 .. 10 Hz
                };

                signalModel.Components.Add(component);
            }

            DrawSignal(); // Update plot and DataGrid
        }


    }



    // Signal component class
    public class SignalComponent
    {
        public double Amplitude { get; set; }
        public double Phase { get; set; }
        public double Frequency { get; set; }
    }
}
