namespace EverGreen;

public partial class PlantDetailPage : ContentPage
{
    public PlantDetailPage(string plantName)
    {
        InitializeComponent();
        PlantNameLabel.Text = plantName;
        SetupPlantDetails(plantName);
    }

    private void SetupPlantDetails(string name)
    {
        
        if (name == "Aloe Vera")
        {
            WaterInfoLabel.Text = "15 günde bir.";
            LightInfoLabel.Text = "Bol güneþ.";
            TempInfoLabel.Text = "20°C - 30°C";
            SoilInfoLabel.Text = "Kaktüs topraðý.";
            DescriptionLabel.Text = "Aloe Vera yapraklarýndaki jel ile bilinir. Çok az sulama gerektirir ve güneþli pencereleri çok sever.";
        }
        else if (name == "Kaktüs")
        {
            WaterInfoLabel.Text = "Ayda bir.";
            LightInfoLabel.Text = "Direkt güneþ.";
            TempInfoLabel.Text = "15°C - 35°C";
            SoilInfoLabel.Text = "Kumlu toprak.";
            DescriptionLabel.Text = "Kaktüsler su saklama konusunda ustadýr. Onlarý öldürmenin en kolay yolu fazla sulamaktýr!";
        }
        else if (name == "Paþa Kýlýcý")
        {
            WaterInfoLabel.Text = "2-3 haftada bir.";
            LightInfoLabel.Text = "Her türlü ýþýk.";
            TempInfoLabel.Text = "15°C - 27°C";
            SoilInfoLabel.Text = "Standart saksý.";
            DescriptionLabel.Text = "Gece oksijen üreten nadir bitkilerdendir. Bakýmý en kolay bitki olarak bilinir.";
        }
        else
        {
            
            DescriptionLabel.Text = "Bu harika bitki bahçenize renk katacak. Topraðý kurudukça sulamayý unutmayýn.";
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}