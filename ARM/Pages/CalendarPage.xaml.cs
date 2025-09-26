using Microsoft.Maui.Controls;

namespace ARM.Pages;

public partial class CalendarPage : ContentPage
{
    public CalendarPage()
    {
        InitializeComponent();
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        try
        {
            // Navigate to Home page
            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
    }

    private async void OnCalendarClicked(object sender, EventArgs e)
    {
        // Already on calendar page
        await DisplayAlert("Calendar", "You are already on the Calendar page!", "OK");
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        try
        {
            // Navigate to Profile page
            await Shell.Current.GoToAsync("//ProfilePage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
    }
}
