using System;
using System.Drawing;

namespace Minigames;

public partial class Medidores_estables : ContentPage
{
    private const double MaxTankLevelVariation = 0.1;
    private const int TankUpdateInterval = 400; // Intervalo de actualización en milisegundos

    private IDispatcherTimer timer;

    private double[] maxTankLevels = new double[4];
    private double[] tankLevels = new double[4];
    private bool[] tankFilling = new bool[4];

    public Medidores_estables()
	{
		InitializeComponent();
        InitializeTanks();
        StartTankUpdates();
    }

    private void InitializeTanks()
    {
        Random random = new Random();
        for (int i = 0; i < 4; i++)
        {
            maxTankLevels[i] = ( (double)random.Next(10, 90) )/100.0;
            tankLevels[i] = 0;
            tankFilling[i] = true;
        }
    }

    private void StartTankUpdates()
    {
        if (this.timer != null)
        {
            return;
        }
        this.timer =  this.Dispatcher.CreateTimer();
        this.timer.Interval = TimeSpan.FromMilliseconds(TankUpdateInterval);
        this.timer.Tick += UpdateTanksAsync;
        
        this.timer.Start();
    }

    private void UpdateTanksAsync(object sender,EventArgs e)
    {
        
        for (int i = 0; i < 4; i++)
        {
            if (tankFilling[i])
            {
                tankLevels[i] += 0.01; // Ajusta la velocidad de llenado
            }
            else
            {
                tankLevels[i] -= 0.005; // Ajusta la velocidad de vaciado
            }

            if (tankLevels[i] >= 1)
            {
                tankLevels[i] = 1;
                
            }
            else if (tankLevels[i] <= 0)
            {
                tankLevels[i] = 0;
                
            }

            UpdateProgressBar(i);
            
        }
        CheckWinCondition();
    }

    private void UpdateProgressBar(int tankNumber)
    {
        var progressBar = (Microsoft.Maui.Controls.Shapes.Rectangle)FindByName($"Tank{tankNumber + 1}ProgressBar");
        progressBar.ScaleXTo(tankLevels[tankNumber]);
    }

    private async void CheckWinCondition()
    {

        bool allTanksFull = true;

        for (int i = 0; i < 4; i++)
        {
            var progressBar = (Microsoft.Maui.Controls.Shapes.Rectangle)FindByName($"Tank{i+1}ProgressBar");
            
            if (tankLevels[i] < (maxTankLevels[i] - MaxTankLevelVariation) || tankLevels[i] > maxTankLevels[i] + MaxTankLevelVariation)
            {
                allTanksFull = false;
                progressBar.Fill = Colors.Red;
                continue;

            }
            else
            {
                progressBar.Fill = Colors.Green;
            }


        }

        if (allTanksFull)
        {
            this.timer.Stop();    
            await DisplayAlert("Felicidades", "Ganaste, bien hecho", "OK");
            Endo_M1MiC.FazBear_situation sit = (Endo_M1MiC.FazBear_situation)this.BindingContext;
            sit.Fazcoins += 30;
            Navigation.PopAsync();
        }
        
        
    }

    private void OnButtonClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        int tankNumber = int.Parse( (string)button.CommandParameter );
        tankFilling[tankNumber - 1] = !tankFilling[tankNumber - 1];
        if(tankFilling[tankNumber - 1])
        {
            button.Text = "Llenando";
        }
        else
        {
            button.Text = "Vaciando";
        }
        
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        var situation = this.Handler.MauiContext.Services.GetService(typeof(Endo_M1MiC.FazBear_situation));
        if (situation != null)
        {
            this.BindingContext = situation;

        }


    }
    private async void show_Help(object sender, EventArgs e)
    {
        await DisplayAlert("Medidores Estables", "Los tanques se iran llenando o vaciando con el tiempo, tu puedes decidir que hacen pulsando el boton\nObjetivo: Colocar todos los tanques de color verde dejandolos en un rango determinado", "Gracias");
    }
}