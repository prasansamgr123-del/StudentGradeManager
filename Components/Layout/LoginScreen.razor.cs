using Microsoft.AspNetCore.Components;
using StudentGradeManager.Data;

namespace StudentGradeManager.Components.Layout
{
    public partial class LoginScreen
    {
        // Event callback to notify the parent component when login or PIN creation is successful.
        [Parameter] public EventCallback OnSuccess { get; set; }
        [Parameter] public bool IsLocked { get; set; }

        private string pin = "";
        private string answer = "";
        private string message = "";
        private bool isForgot;

        // Create a new PIN and security answer.
        private async Task CreatePin()
        {
            if (pin.Length < 4 || answer.Trim() == "")
            {
                message = "Enter a PIN of at least 4 characters and an answer.";
                return;
            }
            AppData.Pin = pin;
            AppData.SecurityAnswer = answer.Trim().ToLower();
            await OnSuccess.InvokeAsync();
        }

        // Attempt to log in with the provided PIN.
        private async Task Login()
        {
            if (pin != AppData.Pin)
            {
                message = "Incorrect PIN.";
                return;
            }
            await OnSuccess.InvokeAsync();
        }


        // Reset the PIN if the security answer is correct and the new PIN is valid.
        private void ResetPin()
        {
            /* Check if the provided security answer matches the stored answer
             * and if the new PIN is at least 4 characters long.*/
            if (answer.Trim().ToLower() != AppData.SecurityAnswer || pin.Length < 4)
            {
                message = "Wrong answer, or PIN is shorter than 4 characters.";
                return;
            }
            AppData.Pin = pin;
            ToggleForgot();
            message = "PIN reset. Please log in.";
        }

        // Toggle the forgot PIN screen and reset input fields.
        private void ToggleForgot()
        {
            isForgot = !isForgot;
            pin = "";
            answer = "";
            message = "";
        }
    }
}
