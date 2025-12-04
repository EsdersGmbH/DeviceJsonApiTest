namespace DeviceJsonApiTest
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            this.BindingContext = new MainPageViewModel();

            this.TitleLabel.Text = $"DeviceJsonApiTest {VersionTracking.CurrentVersion}";
        }
    }
}
