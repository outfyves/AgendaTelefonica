namespace AgendaTelefonica
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage()) { BarBackgroundColor = Color.FromArgb("#8E24AA"), BarTextColor = Colors.White };
        }
    }
}
