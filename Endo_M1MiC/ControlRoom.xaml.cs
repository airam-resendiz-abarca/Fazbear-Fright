namespace Endo_M1MiC;

public partial class ControlRoom : ContentPage
{
    
    private FazBear_situation situacion;
    public ControlRoom()
    {
        InitializeComponent();

        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Flyout);
        
        Item create = new Endo_M1MiC.Item("software.png", "Autoestima", 50);
        create.On_Item_Selected += sell_Item;
        Tienda.Children.Add(create);
        create = new Endo_M1MiC.Item("memory.png", "Autoaceptacion", 50);
        create.On_Item_Selected += sell_Item;
        Tienda.Children.Add(create);
        create = new Endo_M1MiC.Item("memory_self.png", "Memoria", 50);
        create.On_Item_Selected += sell_Item;
        Tienda.Children.Add(create);
        create = new Endo_M1MiC.Item("endoeye.png", "Autoobservacion", 50);
        create.On_Item_Selected += sell_Item;
        Tienda.Children.Add(create);
        create = new Endo_M1MiC.Item("endo_nervios.png", "Autopercepcion", 50);
        create.On_Item_Selected += sell_Item;
        Tienda.Children.Add(create);

        

    }

    public async void sell_Item(Item sender)
    {   
        
        if (!sender.disponible)
        {
            return;
        }

        if(sender.datos.Fazcoins <= situacion.Fazcoins)
        {

            if (sender.datos.Titulo == "Autoestima")
            {
                situacion.Current_Endo.Lugar.Autoconocimiento.Autoestima = true;

            }
            else if (sender.datos.Titulo == "Autoaceptacion")
            {
                situacion.Current_Endo.Lugar.Autoconocimiento.Autoaceptacion = true;

            }
            else if (sender.datos.Titulo == "Memoria")
            {
                situacion.Current_Endo.Lugar.Autoconocimiento.Memoria = true;

            }
            else if (sender.datos.Titulo == "Autoobservacion")
            {
                situacion.Current_Endo.Lugar.Autoconocimiento.Autoobservacion = true;

            }
            else if (sender.datos.Titulo == "Autopercepcion")
            {
                situacion.Current_Endo.Lugar.Autoconocimiento.Autoopercepcion = true;

            }


            situacion.Fazcoins = situacion.Fazcoins - sender.datos.Fazcoins;
            sender.disable();
        }
        else
        {
            await DisplayAlert("Saldo insuficiente", "Parece que necesitas mas Fazcoins\nIntenta jugar mas minijuuegos para conseguirlos", "Ok");
            return;
        }

        

    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        FazBear_situation? situation = (FazBear_situation)this.Handler.MauiContext.Services.GetService(typeof(FazBear_situation));
        if (situation != null)
        {
            this.BindingContext = situation;
            this.situacion = (FazBear_situation)this.BindingContext;

            this.situacion.On_Times_Up += Enable_ALL;
            monitor.Situacion = this.situacion;
            
        }
        }

    private void Enable_ALL()
    {
        foreach (Item item in Tienda.Children)
        {
            item.enable();
        }
    }

    private void Aparecer(object sender, EventArgs e)
    {
        monitor.change_Visibility();
    }
    private async void show_Help(object sender, EventArgs e)
    {
        await DisplayAlert("Cuarto de control", "Aqui podras comprar piezas para tus endos, para programar las demas habilidades presiona el boton en la parte inferior", "Gracias");
    }

}

    
