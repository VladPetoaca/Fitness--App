namespace Fitness_App.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            // TODO: Implement login logic
        }

        private void OnRegisterClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("register");
        }
    }
}
