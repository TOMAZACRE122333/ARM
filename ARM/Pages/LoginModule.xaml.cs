using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace ARM.Pages;

public partial class LoginModule : ContentPage
{
    // Demo account credentials
    private const string DEMO_USERNAME = "pogeako";
    private const string DEMO_PASSWORD = "pogeako123";
    
    public LoginModule()
    {
        InitializeComponent();
    }
    
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Clear any previous error messages
        ErrorLabel.IsVisible = false;

        // Get input values
        string username = UsernameEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        
        // Basic validation
        if (string.IsNullOrEmpty(username))
        {
            ShowError("Please enter a username.");
            return;
        }
        
        if (string.IsNullOrEmpty(password))
        {
            ShowError("Please enter a password.");
            return;
        }
        
        // Show loading state
        SetLoadingState(true);
        
        try
        {
            // Simulate network delay
            await Task.Delay(1500);
            
            // Authenticate user (case-insensitive username)
            bool isAuthenticated = await AuthenticateUser(username, password);
            
            if (isAuthenticated)
            {
                // Show success message briefly
                ShowSuccess("Login successful! Welcome back.");
                
                // Wait a moment to show success message
                await Task.Delay(1000);
                
                // Navigate to main application
                await NavigateToMainApp();
            }
            else
            {
                ShowError("Invalid username or password. Please try again.");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Login failed: {ex.Message}");
        }
        finally
        {
            SetLoadingState(false);
        }
    }
    
    private async Task<bool> AuthenticateUser(string username, string password)
    {
        // Simulate async authentication
        await Task.Delay(500);
        
        // Check credentials (case-insensitive username)
        return string.Equals(username, DEMO_USERNAME, StringComparison.OrdinalIgnoreCase) 
               && password == DEMO_PASSWORD;
    }
    
    private async Task NavigateToMainApp()
    {
        try
        {
            // Navigate to the main application using modern approach
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new AppShell();
                await Shell.Current.GoToAsync("//MainPage");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Navigation failed: {ex.Message}");
        }
    }
    
    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.TextColor = Colors.Red;
        ErrorLabel.IsVisible = true;
    }
    
    private void ShowSuccess(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.TextColor = Colors.Green;
        ErrorLabel.IsVisible = true;
    }
    
    private void SetLoadingState(bool isLoading)
    {
        LoadingIndicator.IsVisible = isLoading;
        LoadingIndicator.IsRunning = isLoading;
        LoginButton.IsEnabled = !isLoading;
        UsernameEntry.IsEnabled = !isLoading;
        PasswordEntry.IsEnabled = !isLoading;
        
        if (isLoading)
        {
            LoginButton.Text = "Logging in...";
        }
        else
        {
            LoginButton.Text = "Log-In";
        }
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        // Clear fields when page appears
        UsernameEntry.Text = "";
        PasswordEntry.Text = "";
        ErrorLabel.IsVisible = false;
        SetLoadingState(false);
        
        // Focus on username field
        UsernameEntry.Focus();
    }
}
