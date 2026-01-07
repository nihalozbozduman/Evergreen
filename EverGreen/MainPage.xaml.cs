namespace EverGreen;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnMyPlantsClicked(object sender, EventArgs e)
    {
        
        await Navigation.PushAsync(new MyPlantsPag());
    }
}