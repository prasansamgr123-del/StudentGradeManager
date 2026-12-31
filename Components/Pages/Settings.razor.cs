using StudentGradeManager.Data;

namespace StudentGradeManager.Components.Pages
{
    public partial class Settings
    {
        private string currentPin = "";
        private string newPin = "";
        private string confirmPin = "";
        private string message = "";

        private void ChangePin()
        {
            if (currentPin != AppData.Pin)
            {
                message = "Current PIN is incorrect.";
            }
            else if (newPin.Length < 4)
            {
                message = "New PIN must be at least 4 characters.";
            }
            else if (newPin != confirmPin)
            {
                message = "New PINs do not match.";
            }
            else
            {
                AppData.Pin = newPin;
                message = "PIN changed.";
                currentPin = "";
                newPin = "";
                confirmPin = "";
            }
        }
    }
}