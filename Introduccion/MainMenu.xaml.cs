using Endo_M1MiC;
using Microsoft.Maui.Platform;

namespace Introduccion;

public partial class MainMenu : ContentPage
{
    FazBear_situation situacion;
	public MainMenu()
	{
		InitializeComponent();
	}

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        FazBear_situation? situation = (FazBear_situation)this.Handler.MauiContext.Services.GetService(typeof(FazBear_situation));
        if (situation != null)
        {
            this.BindingContext = situation;
            situacion = (FazBear_situation)this.BindingContext;
        }


    }

    private void Play(object sender, EventArgs e)
	{

        Shell.Current.CurrentItem = situacion.mainstage;
	}
}