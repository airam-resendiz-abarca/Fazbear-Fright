using Microsoft.Maui.Devices;
using System.Threading;

namespace Endo_M1MiC;

public partial class softwareroom : ContentView
{
	private FazBear_situation situacion;

	private bool Isbusy;

	public FazBear_situation Situacion
	{
		set { 
			situacion = value;
            situacion.On_Times_Up += reset;
		}

	}
	public softwareroom()
	{
		InitializeComponent();
		Isbusy = false;
	}

	public void change_Visibility()
	{
        if (this.IsVisible)
        {
            controles.IsVisible = false;
            
			var animacion = new Animation((v) =>
			{
				fondo.RotationX = v;
			}, 0, 90, Easing.CubicInOut, null);

			animacion.Commit(this, "hola", 16, 500, null, null, () =>
			{
                this.IsVisible = false;
				return false;
            });
			
			
        }
        else
        {
            this.IsVisible = true;
            var animacion = new Animation((v) =>
            {
                fondo.RotationX = v;
            }, 90, 0, Easing.CubicInOut,null );

            animacion.Commit(this, "hola", 16, 500, null, null, () =>
            {
                controles.IsVisible = true;
				return false;
            });

        }
    }

    private void reset()
    {
        this.AbortAnimation("Barra");
        Autoregulacion.Progress = Autoconciencia.Progress = Motivacion.Progress = Empatia.Progress = HabilidadesSociales.Progress = HabilidadesCognitivas.Progress = 0;
    }

	public void stark(object sender,EventArgs e)
	{
        if (Isbusy)
        {
            return;
        }
        Button boton = (Button)sender;
		

		if(int.Parse((string) boton.CommandParameter) == 1)
		{
			Isbusy = true;
			var animacion = new Animation((v) =>
			{
				Autoconciencia.Progress = v;
			}, 0, 1, null, null);

			animacion.Commit(this, "Barra", 16, 15000, null, (v,t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Autoconciencia = true;
                Isbusy = false;
            }, null);


		}else if (int.Parse((string)boton.CommandParameter) == 2)
        {
            Isbusy = true;
            var animacion = new Animation((v) =>
            {
                Autoregulacion.Progress = v;
            }, 0, 1, null, null);

            animacion.Commit(this, "Barra", 16, 15000, null, (v,t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Autoregulacion = true;
                Isbusy = false;
            }, null);


        }else if (int.Parse((string)boton.CommandParameter) == 3)
        {
            Isbusy = true;
            var animacion = new Animation((v) =>
            {
                Motivacion.Progress = v;
            }, 0, 1, null, null);

            animacion.Commit(this, "Barra", 16, 15000, null, (v, t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Motivacion = true;
                Isbusy = false;
            }, null);


        }else if (int.Parse((string)boton.CommandParameter) == 4)
        {
            Isbusy = true;
            var animacion = new Animation((v) =>
            {
                Empatia.Progress = v;
            }, 0, 1, null, null);

            animacion.Commit(this, "Barra", 16, 15000, null, (v, t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Empatia = true;
                Isbusy = false;
            }, null);


        }else if (int.Parse((string)boton.CommandParameter) == 5)
        {
            Isbusy = true;
            var animacion = new Animation((v) =>
            {
                HabilidadesSociales.Progress = v;
            }, 0, 1, null, null);

            animacion.Commit(this, "Barra", 16, 15000, null, (v, t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Socializacion = true;
                Isbusy = false;
            }, null);


        }
        else if (int.Parse((string)boton.CommandParameter) == 6)
        {
            Isbusy = true;
            var animacion = new Animation((v) =>
            {
                HabilidadesCognitivas.Progress = v;
            }, 0, 1, null, null);

            animacion.Commit(this, "Barra", 16, 15000, null, (v, t) => {
                this.situacion.Current_Endo.Lugar.Habilidades_Emocionales.Cognicion = true;
                Isbusy = false;
            }, null);


        }
        





    }

	
}