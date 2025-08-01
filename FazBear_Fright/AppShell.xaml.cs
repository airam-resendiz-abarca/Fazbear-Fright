namespace FazBear_Fright;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(Endo_M1MiC.MainStage), typeof(Endo_M1MiC.MainStage));
	}
    private async void Minijuegos(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Minigames.MainMenu());
	}

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        Endo_M1MiC.FazBear_situation? situation = (Endo_M1MiC.FazBear_situation)this.Handler.MauiContext.Services.GetService(typeof(Endo_M1MiC.FazBear_situation));
        if (situation != null)
        {
            this.BindingContext = situation;
            situation.mainstage = MainStage;
        }


    }


}




