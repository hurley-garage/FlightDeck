using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;


using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Dashboard.ViewModels;


namespace Dashboard.Views;

public partial class MainWindow : Window
{
    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    private Random _rand = new Random();
    private List<Particle> _particles = new List<Particle>();
    private bool _isAnimationRunning = false;
    private double _creditsY = 0;
    private Point? _lastMouseTrailPos = null;
    private const double MouseTrailSpawnDistance = 30; // px the mouse must travel before another trail firework spawns
    private DateTime _lastMouseTrailSpawnTime = DateTime.MinValue;
    private static readonly TimeSpan MouseTrailMinInterval = TimeSpan.FromMilliseconds(120); // caps trail fireworks to ~8/sec so a long drag doesn't pile up particles and lag

    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += OnSourceInitialized;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle != IntPtr.Zero)
        {
            int useDarkMode = 1;
            DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
        }
    }



        // Trigger: Checks for a triple-click on your hidden element
        private void EasterEgg_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) 
            {
                StartEasterEgg();
            }
        }

        private void StartEasterEgg()
        {
            ResetCreditsToBottom();
            EasterEggOverlay.Visibility = Visibility.Visible;
            _particles.Clear();
            FireworksCanvas.Children.Clear();
            _lastMouseTrailPos = null;
            _lastMouseTrailSpawnTime = DateTime.MinValue;

            // Center the credits text horizontally and position it below the screen edge
            Canvas.SetLeft(CreditsStack, (this.ActualWidth - CreditsStack.Width) / 2);
            _creditsY = this.ActualHeight;
            Canvas.SetTop(CreditsStack, _creditsY);

            if (!_isAnimationRunning)
            {
                // Hook into the WPF composition rendering loop (Game Loop)
                CompositionTarget.Rendering += UpdateLoop;
                _isAnimationRunning = true;
            }
        }

        private void UpdateLoop(object sender, EventArgs e)
        {
            // 1. Spawning Fireworks randomly
            if (_rand.Next(0, 100) < 4) // 4% chance per frame to shoot a firework
            {
                SpawnFirework(_rand.Next(100, (int)this.ActualWidth - 100), _rand.Next(100, (int)this.ActualHeight - 200));
            }

            // 2. Update Fireworks Particles
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.Age++;

                if (p.Age >= p.MaxAge)
                {
                    FireworksCanvas.Children.Remove(p.Shape);
                    _particles.RemoveAt(i);
                }
                else
                {
                    // Apply physics
                    p.X += p.Vx;
                    p.Y += p.Vy;
                    p.Vy += 0.08; // Gravity
                    p.Vx *= 0.98; // Air resistance
                    p.Vy *= 0.98;

                    // Update UI Position
                    Canvas.SetLeft(p.Shape, p.X);
                    Canvas.SetTop(p.Shape, p.Y);

                    // Fade out
                    p.Shape.Opacity = 1.0 - ((double)p.Age / p.MaxAge);
                }
            }

            // 3. Update Rolling Credits
            _creditsY -= 1.2; // Speed of scrolling text
            Canvas.SetTop(CreditsStack, _creditsY);

            // Loop credits back to bottom if they go completely off screen
            if (_creditsY < -CreditsStack.ActualHeight)
            {
                _creditsY = this.ActualHeight;
            }
        }

        private void SpawnFirework(double x, double y)
        {
            int particleCount = _rand.Next(60, 100);
            Color fireworkColor = Color.FromRgb((byte)_rand.Next(100, 256), (byte)_rand.Next(100, 256), (byte)_rand.Next(100, 256));

            for (int i = 0; i < particleCount; i++)
            {
                double angle = _rand.NextDouble() * Math.PI * 2;
                double speed = _rand.NextDouble() * 5 + 2;

                Ellipse ellipse = new Ellipse
                {
                    Width = _rand.Next(3, 7),
                    Height = _rand.Next(3, 7),
                    Fill = new SolidColorBrush(fireworkColor)
                };

                FireworksCanvas.Children.Add(ellipse);

                _particles.Add(new Particle
                {
                    Shape = ellipse,
                    X = x,
                    Y = y,
                    Vx = Math.Cos(angle) * speed,
                    Vy = Math.Sin(angle) * speed,
                    Age = 0,
                    MaxAge = _rand.Next(40, 80)
                });
            }
        }

        // Trailing fireworks off the mouse cursor while the show is running - reuses
        // SpawnFirework/Particle exactly as-is, just gated on distance moved so a fast
        // mouse trails more fireworks and a still mouse spawns none.
        private void EasterEggOverlay_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isAnimationRunning) return;

            var now = DateTime.UtcNow;
            if (now - _lastMouseTrailSpawnTime < MouseTrailMinInterval)
                return; // rate cap - a long/fast drag can't spawn faster than this regardless of distance covered

            Point pos = e.GetPosition(FireworksCanvas);

            if (_lastMouseTrailPos.HasValue)
            {
                double dx = pos.X - _lastMouseTrailPos.Value.X;
                double dy = pos.Y - _lastMouseTrailPos.Value.Y;
                if ((dx * dx + dy * dy) < MouseTrailSpawnDistance * MouseTrailSpawnDistance)
                    return;
            }

            _lastMouseTrailPos = pos;
            _lastMouseTrailSpawnTime = now;
            SpawnFirework(pos.X, pos.Y);
        }

        private void CloseEasterEgg_Click(object sender, RoutedEventArgs e)
        {
            EasterEggOverlay.Visibility = Visibility.Collapsed;
            if (_isAnimationRunning)
            {
                CompositionTarget.Rendering -= UpdateLoop;
                _isAnimationRunning = false;
            }
        }

        private void BtnAddWorkspace_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not MainWindowViewModel vm) return;

            var existingNames = MainWindowViewModel.GetAvailableWorkspaceConfigNames();
            var dialog = new AddWorkspaceDialog(existingNames) { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                vm.AddWorkspace(dialog.WorkspaceName, dialog.CopyFromName);
            }
        }

        private void BtnDeleteWorkspace_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not MainWindowViewModel vm) return;

            var workspace = vm.SelectedWorkspace;
            if (workspace == null) return;

            var result = MessageBox.Show(
                this,
                $"Delete workspace \"{workspace.WorkspaceTitle}\"?\n\nThis removes it from the tab bar and from appsettings.json, but its saved WorkspaceConfigs\\{workspace.WorkspaceTitle}.json file is kept on disk in case you want it back later.",
                "Delete Workspace",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                vm.RemoveWorkspace(workspace);
            }
        }

        private void CreditsCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CenterCreditsHorizontal();
        }

        private void CenterCreditsHorizontal()
        {
            if (CreditsCanvas.ActualWidth <= 0) return;

            double width = CreditsStack.ActualWidth > 0 ? CreditsStack.ActualWidth : CreditsStack.Width;
            double left = Math.Max(0, (CreditsCanvas.ActualWidth - width) / 2.0);
            Canvas.SetLeft(CreditsStack, left);
        }

        private void ResetCreditsToBottom()
        {
            CenterCreditsHorizontal();
            double startTop = CreditsCanvas.ActualHeight > 0 ? CreditsCanvas.ActualHeight : 600;
            Canvas.SetTop(CreditsStack, startTop);
        }
 //   }

    public class Particle
    {
        public Ellipse Shape { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Vx { get; set; }
        public double Vy { get; set; }
        public int Age { get; set; }
        public int MaxAge { get; set; }
    }




}