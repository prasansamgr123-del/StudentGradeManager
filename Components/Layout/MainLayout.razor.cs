using Microsoft.AspNetCore.Components;
using StudentGradeManager.Data;

namespace StudentGradeManager.Components.Layout
{
    public partial class MainLayout
    {
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private bool isLoggedIn;
        private bool isLocked;

        private void ShowApp()
        {
            isLoggedIn = true;
            isLocked = false;
        }

        //Lock stays on the same page, whereas logout goes back to the login screen
        private void Lock() => isLocked = true;

        private void Logout()
        {
            isLoggedIn = false;
            isLocked = false;
            Navigation.NavigateTo("");
        }

        private void ToggleTheme() => AppData.IsDark = !AppData.IsDark;
    }
}