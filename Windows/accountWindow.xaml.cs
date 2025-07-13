using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;

namespace Quark.Windows
{
    public partial class accountWindow : Window
    {

        private string txtDecor = "Quark"; // Text decoration for the window right side
        private string urlNeedHelp = "https://github.com/KaanGokkaya"; // URL for the "You need help?" button
        private string urlCreateAcc = "https://github.com/KaanGokkaya"; // URL for the "Create an Account" button

        public accountWindow()
        {
            InitializeComponent();

            Topmost = true; // Set the window to be always on top for showing page when the app is open

            for (int i = 0; i <= 10000; i++) //Loop to add the text decoration to the window right side
            {
                decorTxt.Text += txtDecor; // Add the text decoration to the window right side
            }

        }

        private void wLoaded(object sender, RoutedEventArgs e)
        {
            Topmost = false; // Set the window to not be always on top. This is done to allow the window to be moved and resized normally after it has been loaded.
        }

        //TextBox Events

        private void txtBoxEmailGotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txtBoxEmailLostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txtBoxPasswordGotFocus(object sender, RoutedEventArgs e)
        {
        }

        private void txtBoxPasswordLostFocus(object sender, RoutedEventArgs e)
        {
        }

        //Help Events

        private void btnNeedHelpClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlNeedHelp) { UseShellExecute = true });    
        }

        private void btnCreateAccClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlCreateAcc) { UseShellExecute = true });
        }

        //Top Bar Events

        private void wStateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized) // If the window state changed to maximized, change the maximize button to the active state
            {
                maximizeSvg.Source = new Uri("/Assets/topBar/btnMaximizeAct.svg", UriKind.Relative); // Change the maximize button to the active state
            }
            else if (this.WindowState == WindowState.Normal) // If the window state changed to normal size, change the maximize button to the normal state
            {
                maximizeSvg.Source = new Uri("/Assets/topBar/btnMaximize.svg", UriKind.Relative); // Change the maximize button to the normal state
            }
        }

        private void topBarMouseLeftBtnDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) // Double-click event to toggle maximize/normal state
            {
                if (this.WindowState == WindowState.Maximized) // If the window is maximized, change it to normal size
                {
                    this.WindowState = WindowState.Normal; // Change it to normal size
                }
                else // If the window is in normal size, change it to maximized
                {
                    this.WindowState = WindowState.Maximized; // Change it to maximized
                }
            }
            else if (e.ChangedButton == MouseButton.Left) // If the left mouse button is pressed, allow the window to be dragged
            {
                this.DragMove(); // Allow the window to be dragged
            }
        }

        private void btnMinimizeClicked(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized; // Change the window state to minimized
        }

        private void btnMaximizeClicked(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized) // If the window is maximized, change it to normal size
            {
                this.WindowState = WindowState.Normal; // Change it to normal size
            }
            else if (this.WindowState == WindowState.Normal) // If the window is in normal size, change it to maximized
            {
                this.WindowState = WindowState.Maximized; // Change it to maximized
            }
        }

        private void btnCloseClicked(object sender, RoutedEventArgs e)
        {
            this.Close(); // Close the window
        }

    }
}
