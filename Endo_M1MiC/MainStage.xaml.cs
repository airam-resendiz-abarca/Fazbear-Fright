namespace Endo_M1MiC;

public partial class MainStage : ContentPage
{

    private FazBear_situation situacion;
    private Endo Lider;
	
	public MainStage()
	{
        
        InitializeComponent();
		
		
		Shell.SetFlyoutBehavior(this,FlyoutBehavior.Flyout);	
	}

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        
		var situation =  this.Handler.MauiContext.Services.GetService(typeof(FazBear_situation));
		if(situation != null)
		{
			this.BindingContext = situation;

            this.situacion = (FazBear_situation)this.BindingContext;
            
            this.situacion.On_Times_Up += times_up;
            this.situacion.Running = true;
            
        }

		
    }

    private async void times_up()
    {
        if (this.situacion.Endos_Listos.Count >= 4)
        {
            int valor = 0;
            int valor_Gpo = 0;

            foreach (Endo integrante in this.situacion.Endos_Listos)
            {
                if(integrante.Valor > valor)
                {
                    valor = integrante.Valor;
                    
                    Lider = integrante;
                }
                valor_Gpo += integrante.Valor;
            }

            await DisplayAlert("Banda Completa", $"Ya cuentas con suficientes endoesqueletos para tu grupo\nEl lider del grupo sera: {Lider.Nombre}", "Ok");

            if (Lider.Lugar.Tipo_Rol == "Disfuncional")
            {
                await DisplayAlert("Autocratico", $"Este grupo tiende a tener muchos problemas, sus piZzerias son de las menos visitadas y parece que asustan a los niños\nValor del grupo: {valor_Gpo} Fazcoins", "Habra que desconectarlos");
            }else if (Lider.Lugar.Tipo_Rol == "Individual")
            {
                if(valor_Gpo < 80)
                {
                    await DisplayAlert("Formal", $"Parece que Fazbear Entertainment elijio al lider y aunque no ha salido del todo mal, puede que no haya sido la mejor opcion\nValor del grupo: {valor_Gpo} Fazcoins", "Ok...");
                }else if (valor_Gpo == 80)
                {
                    await DisplayAlert("Liberal", $"Es interesante el show de este grupo, cada quien eligio sus instrumentos y su look, parecen una buena adquisicion\nValor del grupo: {valor_Gpo} Fazcoins", "Genial");
                }
                else
                {
                    await DisplayAlert("Natural", $"Este grupo tiene un lider nato, sus presentaciones son fantasticas aunque aun hay gran margen de mejora\nValor del grupo: {valor_Gpo} Fazcoins", "Lo sabia...");

                }

            }else if(Lider.Lugar.Tipo_Rol == "Tarea")
            {
                if (valor_Gpo <= 100)
                {
                    await DisplayAlert("Estrategico", $"Tienen sus altibajos, pero en el escenario siempre logran mostrar cosas nuevas, aunque podrian mejorar, estan bien\nValor del grupo: {valor_Gpo} Fazcoins", "Esta bien...");
                }
                else if (valor_Gpo == 120)
                {
                    await DisplayAlert("Transaccional", $"Mira, no habiamos pensado que motivar a la gente para cumplir las metas con cosas podria resultar, pero el lider de este grupo parece entenderlo bien\nValor del grupo: {valor_Gpo} Fazcoins", "¿Y mi bono?");
                }
                else if (valor_Gpo == 140)
                {
                    await DisplayAlert("Participativo", $"Buen trabajo con este grupo, eso de hacer juntas los fines de semana para lluvia de ideas es excelente\nValor del grupo: {valor_Gpo} Fazcoins", "Excelentes ideas ¿verdad?");
                }
                else
                {
                    await DisplayAlert("Transformacional", $"Estupendo trabajo, no se como lo hiciste pero este grupo siempre anda de buen humor y a los niños les encanta\nValor del grupo: {valor_Gpo} Fazcoins", "Excelente");

                }
            }
            else
            {
                if (valor_Gpo <= 170)
                {
                    await DisplayAlert("Lateral", $"Muchas gracias por el grupo, estos ayudan mucho en la pizzeria, cada area tiene uno de tus animatronicos como cabecilla\nValor del grupo: {valor_Gpo} Fazcoins", "Me alegro de oirlo");
                }
                else if (valor_Gpo <= 210)
                {
                    await DisplayAlert("Paternalista", $"Este grupo es fantastico, todos se llevan muy bien, parecen una gran familia bajo la tutela del lider de la banda\nValor del grupo: {valor_Gpo} Fazcoins", "Que tierno");
                }
                else if (valor_Gpo == 260)
                {
                    await DisplayAlert("Carismatico", $"Vaya mena de oro nos encontramos, este grupo tiene tanta carisma y sobre todo el lider, wow nunca habia visto una animatronico asi\nValor del grupo: {valor_Gpo} Fazcoins", "Excelentes ideas ¿verdad?");
                }
                else
                {
                    await DisplayAlert("Servicio", $"Esta banda es de lo mejor que tenemos, los roles que desempañan cada uno son excelentes y todos destacan un monton, noche tras noche se llena la pizzeria\nValor del grupo: {valor_Gpo} Fazcoins", "Excelentes noticias");

                }
            }

            this.situacion.Fazcoins += valor_Gpo;
            this.situacion.Endos_Listos.Clear();
        }

        string result = await DisplayPromptAsync("Tiempo Terminado", "Colocale un nombre a tu endoesqueleto");
        this.situacion.Current_Endo.Nombre = result;

        this.situacion.Set_Current_Endo();
        this.situacion.Running = true;
    }

    private void add_Fazcoins(object sender, EventArgs e)
    {
        this.situacion.Fazcoins += 10;
    }

    private async void show_Help(object sender, EventArgs e)
    {
        await DisplayAlert("Main Stage", "Aqui podras ver tus endos y su informacion, para ir a otra sala presiona las tres barras", "Gracias");
    }

    
    
    
}