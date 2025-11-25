using System;
using Microsoft.Maui.Controls;

namespace ProgressTest_App
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Handles the Read More / Read Less toggle
        private void OnReadMoreTapped(object sender, EventArgs e)
        {
            // If the full text is visible, collapse it
            if (FullText.IsVisible)
            {
                FullText.IsVisible = false;
                PreviewText.IsVisible = true;
                ReadMoreLabel.Text = "Read More";
            }
            else
            {
                // Otherwise, expand it
                FullText.IsVisible = true;
                PreviewText.IsVisible = false;
                ReadMoreLabel.Text = "Read Less";
            }
        }
    }
}

