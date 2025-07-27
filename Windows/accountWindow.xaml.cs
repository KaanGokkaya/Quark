using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization.Formatters;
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
using static System.Net.WebRequestMethods;

namespace Quark.Windows
{
    public partial class accountWindow : Window
    {
        private int clickCount = 0; // Click count for the password visibility button
        private string txtDecor = "Quark"; // Text decoration for the window right side
        private string urlNeedHelp = "https://github.com/KaanGokkaya"; // URL for the "You need help?" button
        private string urlCreateAcc = "https://github.com/KaanGokkaya"; // URL for the "Create an Account" button
        private string urlForgotPassword = "https://github.com/KaanGokkaya"; // URL for the "Forgot Password" button
        private string urlGitHubAcc = "https://github.com/KaanGokkaya"; // URL for the GitHub account button
        private string urlGoogleAcc = "https://github.com/KaanGokkaya"; // URL for the Google account button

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

        //Button Events

        private async void btnSignInClicked(object sender, RoutedEventArgs e)
        {
            await Task.Delay(550);
            this.Close(); // Close the account window after a delay of 550 milliseconds when the "Sign In" button is clicked
        }

        private void btnLogInWithGoogleClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlGoogleAcc) { UseShellExecute = true }); // Open the URL for the Google account button in the default web browser
        }

        private void btnLogInWithGitHubClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlGitHubAcc) { UseShellExecute = true }); // Open the URL for the GitHub account button in the default web browser
        }

        private void btnPasswordVisibleClicked(object sender, RoutedEventArgs e)
        {

            clickCount++; // Increment the click count when the password visibility button is clicked

            //Change Buton Icon
            if (clickCount%2 == 0)
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordHiddenH.svg", UriKind.Relative); // Change the password visibility button to the active state
            }
            else
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordVisibleH.svg", UriKind.Relative); // Change the password visibility button to the normal state
            }
        }

        //Vsible Button Click & Hover Events

        private void btnPasswordVisibleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (clickCount % 2 == 0) // If the clickCount is odd, it means the password visibility button is in the active state
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordHiddenC.svg", UriKind.Relative); // Change the password visibility button to the active state
            }
            else
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordVisibleC.svg", UriKind.Relative); // Change the password visibility button to the normal state
            }
        }

        private void btnPasswordVisibleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (clickCount % 2 == 0)
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordHiddenH.svg", UriKind.Relative); // Change the password visibility button to the active state
            }
            else
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordVisibleH.svg", UriKind.Relative); // Change the password visibility button to the normal state
            }
        }

        private void btnPasswordVisibleMouseLeave(object sender, MouseEventArgs e)
        {
            if (clickCount % 2 == 0)
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordHidden.svg", UriKind.Relative); // Change the password visibility button to the active state
            }
            else
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordVisible.svg", UriKind.Relative); // Change the password visibility button to the normal state
            }
        }

        private void btnPasswordVisibleMouseEnter(object sender, MouseEventArgs e)
        {
            if (clickCount % 2 == 0)
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordHiddenH.svg", UriKind.Relative); // Change the password visibility button to the active state
            }
            else
            {
                svgPasswordVisible.Source = new Uri("/Assets/password/passwordVisibleH.svg", UriKind.Relative); // Change the password visibility button to the normal state
            }
        }

        //CheckBox Events

        private void btnCheckBoxClicked(object sender, RoutedEventArgs e)
        {
            if(borderCheckBox.Background == Brushes.Transparent) // If the checkbox is not checked, change the background color to a selected color
            {
                borderCheckBox.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240)); // Change the background color of the checkbox to a selected color
            }
            else
            {
                borderCheckBox.Background = Brushes.Transparent; // If the checkbox is checked, change the background color to transparent
            }
        }

        //TextBox Events

        private void txtBoxEmailGotFocus(object sender, RoutedEventArgs e)
        {
            if(txtBoxEmail.Text == "Email")
            {
                txtBoxEmail.Text = ""; // If the email textbox is focused and the text is "Email", clear the textbox
                txtBoxEmail.Foreground = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the text color to selected color when the textbox is focused
            }
        }

        private void txtBoxEmailLostFocus(object sender, RoutedEventArgs e)
        {
            if (txtBoxEmail.Text == "")
            {
                txtBoxEmail.Foreground = new SolidColorBrush(Color.FromRgb(73, 73, 73)); // Change the text color to selected color when the textbox is empty
                txtBoxEmail.Text = "Email"; // If the email textbox is empty, set the placeholder text to "Email"
            }
        }

        private void txtBoxPasswordGotFocus(object sender, RoutedEventArgs e)
        {
            if(txtBoxPassword.Text == "Password")
            {
                txtBoxPassword.Text = ""; // If the password textbox is focused and the text is "Password", clear the textbox
                txtBoxPassword.Foreground = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the text color to selected color when the textbox is focused
            }
        }

        private void txtBoxPasswordLostFocus(object sender, RoutedEventArgs e)
        {
            if(txtBoxPassword.Text == "")
            {
                txtBoxPassword.Foreground = new SolidColorBrush(Color.FromRgb(73, 73, 73)); // Change the text color to selected color when the textbox is empty
                txtBoxPassword.Text = "Password"; // If the password textbox is empty, set the placeholder text to "Password"
            }
        }

        //Help Events

        private void btnNeedHelpMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            borderNeedHelp.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240)); // Change the background color of the "You need help?" button to a lighter color when the mouse button is pressed
        }

        private void btnNeedHelpMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            borderNeedHelp.Background = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the background color of the "You need help?" button to a darker color when the mouse button is released
        }

        private void btnNeedHelpMouseLeave(object sender, MouseEventArgs e)
        {
            borderNeedHelp.Background = new SolidColorBrush(Color.FromRgb(200, 200, 200)); // Change the background color of the "You need help?" button to a darker color when the mouse leaves the button
        }

        private void btnNeedHelpMouseEnter(object sender, MouseEventArgs e)
        {
            borderNeedHelp.Background = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the background color of the "You need help?" button to a lighter color when the mouse enters the button
        }

        private void btnCreateAccMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            borderCreateAccount.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240)); // Change the background color of the "Create an Account" button to a lighter color when the mouse button is pressed
        }

        private void btnCreateAccMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            borderCreateAccount.Background = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the background color of the "Create an Account" button to a darker color when the mouse button is released
        }

        private void btnCreateAccMouseLeave(object sender, MouseEventArgs e)
        {
            borderCreateAccount.Background = new SolidColorBrush(Color.FromRgb(200, 200, 200)); // Change the background color of the "Create an Account" button to a darker color when the mouse leaves the button
        }

        private void btnCreateAccMouseEnter(object sender, MouseEventArgs e)
        {
            borderCreateAccount.Background = new SolidColorBrush(Color.FromRgb(220, 220, 220)); // Change the background color of the "Create an Account" button to a lighter color when the mouse enters the button
        }

        private void btnFrgtPasswordMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            borderForgotPassword.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120)); // Change the background color of the "Forgot Password" button to a lighter color when the mouse button is pressed
        }

        private void btnFrgtPasswordMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            borderForgotPassword.Background = new SolidColorBrush(Color.FromRgb(100, 100, 100)); // Change the background color of the "Forgot Password" button to a darker color when the mouse button is released
        }

        private void btnFrgtPasswordMouseLeave(object sender, MouseEventArgs e)
        {
            borderForgotPassword.Background = new SolidColorBrush(Color.FromRgb(80, 80, 80)); // Change the background color of the "Forgot Password" button to a darker color when the mouse leaves the button
        }

        private void btnFrgtPasswordMouseEnter(object sender, MouseEventArgs e)
        {
            borderForgotPassword.Background = new SolidColorBrush(Color.FromRgb(100, 100, 100)); // Change the background color of the "Forgot Password" button to a lighter color when the mouse enters the button
        }

        private void btnForgotPasswordClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlForgotPassword) { UseShellExecute = true }); // Open the URL for the "Forgot Password" button in the default web browser
        }

        private void btnNeedHelpClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlNeedHelp) { UseShellExecute = true }); // Open the URL for the "You need help?" button in the default web browser
        }

        private void btnCreateAccClicked(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(urlCreateAcc) { UseShellExecute = true }); // Open the URL for the "Create an Account" button in the default web browser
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

        //Private Functions
    }
}
