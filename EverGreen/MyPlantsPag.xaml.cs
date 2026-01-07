namespace EverGreen;

public partial class MyPlantsPag : Microsoft.Maui.Controls.ContentPage
{
    public MyPlantsPag()
    {
        InitializeComponent();
    }

    
    private void OnAddClicked(object sender, EventArgs e)
    {
        PlantPickerPanel.IsVisible = true;
    }

    
    private async void OnPlantAdded(object sender, EventArgs e)
    {
        
        var button = (Button)sender;
        string plantName = button.Text;

        
        PlantPickerPanel.IsVisible = false;

        
        var plantFrame = new Frame
        {
            BackgroundColor = Colors.White,
            Padding = 15,
            Content = new Label { Text =  plantName, FontSize = 18, FontAttributes = FontAttributes.Bold }
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += async (s, args) =>
        {
            
            await Navigation.PushAsync(new PlantDetailPage(plantName));
        };
        plantFrame.GestureRecognizers.Add(tap);

        
        PlantsContainer.Children.Add(plantFrame);
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        PlantPickerPanel.IsVisible = false;
    }
}