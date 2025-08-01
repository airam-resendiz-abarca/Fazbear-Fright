namespace Minigames;

public partial class MainMenu : ContentPage
{
	public MainMenu()
	{
		InitializeComponent();
        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Flyout);
    }

	public async void Memorama(object sender , EventArgs e)
	{
		await Navigation.PushAsync(new Memorama());
	}

    public async void Tanques(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Medidores_estables());
    }
}