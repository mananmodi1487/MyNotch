using System;
using System.Windows;
using System.Windows.Animation;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace MyNotch
{
    public partial class MainWindow : System.Windows.Window
    {
        private readonly DispatcherTimer _collapseTimer;

        public MainWindow()
        {
            InitializeComponent();
            _collapseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
            _collapseTimer.Tick += (s, e) => { _collapseTimer.Stop(); Collapse(); };
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;
            SourceInitialized += OnSourceInitialized;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            PositionTopCentre();
        }

        private void PositionTopCentre()
        {
            Left = (SystemParameters.PrimaryScreenWidth - ActualWidth) / 2;
            Top = 0;
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Left = (SystemParameters.PrimaryScreenWidth - ActualWidth) / 2;
        }

        private void OnMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            _collapseTimer.Stop();
            Expand();
        }

        private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            _collapseTimer.Stop();
            _collapseTimer.Start();
        }

        private void Expand()
        {
            Animate(520, 180);
        }

        private void Collapse()
        {
            Animate(220, 32);
        }

        private void Animate(double w, double h)
        {
            var wa = new DoubleAnimation(w, TimeSpan.FromMilliseconds(150));
            var ha = new DoubleAnimation(h, TimeSpan.FromMilliseconds(150));
            BeginAnimation(WidthProperty, wa);
            BeginAnimation(HeightProperty, ha);
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            var helper = new WindowInteropHelper(this);
            int exStyle = NativeMethods.GetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE);
            exStyle |= NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW;
            NativeMethods.SetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE, exStyle);
        }
    }
}
