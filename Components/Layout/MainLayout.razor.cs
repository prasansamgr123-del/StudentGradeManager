using Microsoft.AspNetCore.Components;
using StudentGradeManager.Data;

namespace StudentGradeManager.Components.Layout
{
    public partial class MainLayout
    {
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private bool isLoggedIn;

        private void ShowApp() => isLoggedIn = true;

        // Lock will stay on the screen until the user logs in again, while Logout will return to the login screen.
        private void Lock() => isLoggedIn = false;

        private void Logout()
        {
            isLoggedIn = false;
            Navigation.NavigateTo("");
        }

        // Toggle between light and dark themes.
        private void ToggleTheme() => AppData.IsDark = !AppData.IsDark;
    }
}