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
using System.Windows.Shapes;

namespace Quark.Windows
{
    public partial class loadingWindow : Window
    {

        private bool hasUpgrade; // Flag to indicate if an upgrade is available
        private float currentVersion = 0.1f; // Current version of the application
        private float latestVersion; // Latest version will be fetched from the server
        private string upgradeDetails = "Upgrade details will be shown here."; // Placeholder for upgrade details
        private int percentgeComplete; // Percentage of loading complete
        public bool hasAccount = false; // Flag to indicate if the user has an account

        public loadingWindow()
        {
            InitializeComponent();

            Topmost = true; // Set the window to be always on top for showing page when the app is open

            if (currentVersion == latestVersion) // Check if current version is equal to latest version
            {
                hasUpgrade = false; // No upgrade available
            }else if (currentVersion < latestVersion) // Check if current version is less than latest version
            {
                hasUpgrade = true; // Upgrade available
            }
            else // Check if current version is greater than latest version
            {
                hasUpgrade = false; // Current version is greater than latest version, no upgrade available
            }

            if (hasUpgrade) // If an upgrade is available
            {
                lbInfo.Content = $"Upgrading to {latestVersion}v"; //Display upgrade version
                lbUpgradeContent.Content = upgradeDetails; // Display upgrade details
                usersStackPanel.Margin = new Thickness(248, 12, 245, 12); // Adjust margin to save space for upgrade details
            }
        }

        private async void wLoaded(object sender, RoutedEventArgs e)
        {
            percentgeComplete = 0; // Reset percentage complete on load
            prgBarLoading.Value = 0; // Reset progress bar value

            Topmost = false; // Set the window to not always be on top for loading

            //Simulate loading process

            for (int i = 0; i <= 20; i++) // Loop to simulate loading process
            {
                percentgeComplete += 5; // Increment percentage complete
                prgBarLoading.Value = percentgeComplete; // Update progress bar value
                if (percentgeComplete >= 100) // Check if loading is complete
                {
                    percentgeComplete = 100; // Ensure percentage is capped at 100

                    if (hasUpgrade == true) // Check is it upgrade or loading
                    {
                        lbInfo.Content = "Upgrade complete!"; // Display upgrade complete message
                        hasUpgrade = false; //Set value "false" for next start
                    }
                    else // Check if it is loading
                    {
                        lbInfo.Content = "Loading complete!"; // Display loading complete message
                    }

                    break; // Exit the loop when loading is complete

                }
                await Task.Delay(150); // Simulate loading delay
            }
            if (prgBarLoading.Value == 100) // Check if loading is complete
            {
                await Task.Delay(1000); // Wait for 1 second before closing
                percentgeComplete = 0; //Set value for next start

                if (!hasAccount) // Check if the user has an account
                {
                    var accountWindow = new accountWindow(); // Open account window
                    accountWindow.Show(); // Show the account window
                }

                this.Close(); // Close the loading window

            }
        }

        //Top Bar Events

        private void wMouseLeftBtnDown(object sender, MouseButtonEventArgs e)
        {
            if(e.ChangedButton == MouseButton.Left) // Check if the left mouse button is pressed
            {
                this.DragMove(); // Allow the window to be moved by dragging
            }
        }

        private void btnMinimizeClicked(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized; // Minimize the window
        }

        private void btnCloseClicked(object sender, RoutedEventArgs e)
        {
            this.Close(); // Close the window
        }

    }
}
