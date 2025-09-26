using Microsoft.Maui.Controls;

namespace ARM.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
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
        try
        {
            // Navigate to Calendar page
            await Shell.Current.GoToAsync("//CalendarPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        // Already on profile page
        await DisplayAlert("Profile", "You are already on the Profile page!", "OK");
    }
    
    private async void OnAccountSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Account Settings", "Account settings functionality coming soon!", "OK");
    }
    
    private async void OnNotificationsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notifications", "Notifications settings functionality coming soon!", "OK");
    }
    
    private async void OnPrivacyClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Privacy & Security", "Privacy settings functionality coming soon!", "OK");
    }
    
    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Help & Support", "Help & Support functionality coming soon!", "OK");
    }
    
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Show confirmation dialog
        bool confirmed = await DisplayAlert(
            "Logout Confirmation", 
            "Are you sure you want to logout?", 
            "Yes", 
            "No");

        if (confirmed)
        {
            try
            {
                // Navigate back to login page using modern approach
                if (Application.Current?.Windows.Count > 0)
                {
                    Application.Current.Windows[0].Page = new LoginModule();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Logout failed: {ex.Message}", "OK");
            }
        }
    }
}
