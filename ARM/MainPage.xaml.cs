using ARM.Pages;

namespace ARM
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            // Already on home page, maybe refresh or show a message
            await DisplayAlert("Home", "You are already on the Home page!", "OK");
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
            try
            {
                // Navigate to Profile page (which will have logout)
                await Shell.Current.GoToAsync("//ProfilePage");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
            }
        }
        
        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            // You could customize the user label here if needed
            // For example, if you had user session management
        }
    }
}
