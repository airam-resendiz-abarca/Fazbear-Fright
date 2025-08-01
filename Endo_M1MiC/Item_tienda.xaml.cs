using System.ComponentModel;

namespace Endo_M1MiC;

public class Item_data : INotifyPropertyChanged
{
    private string elemento;
    private string titulo;
    private int fazcoins;

    

    public string Elemento
    {
        get { return elemento; }
        set {
            if(elemento != value)
            {
                elemento = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Elemento)));
            }
        }
    }

    public string Titulo
    {
        get => titulo;
        set {
            if (titulo != value)
            {
                titulo = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Titulo)));
            }
        }
    }

    public int Fazcoins
    {
        get => fazcoins;
        set {
            if (fazcoins != value)
            {
                fazcoins = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Fazcoins)));
            }
        }

    }

    public event PropertyChangedEventHandler PropertyChanged;
}

public partial class Item : ContentView
{

    public Item_data datos;
    public bool disponible;
	
	public Item()
	{
		InitializeComponent();
        datos = new Item_data();
		BindingContext = datos;
        disponible = true;
	}

	public Item(string elemento,string titulo,int fazcoins)
	{
		InitializeComponent ();

        datos = new Item_data();
        BindingContext = datos;

        this.datos.Elemento = elemento;
		this.datos.Titulo = titulo;
		this.datos.Fazcoins = fazcoins;
        disponible = true;
    }

    public delegate void Item_selected(Item sender);
    public Item_selected On_Item_Selected { get; set; }

    public void disable()
    {
        panel.BackgroundColor = new Color(128, 120, 119, 100);
        panel.Text = "Vendido";
        
        disponible = false;
    }



    public void enable()
    {
        panel.BackgroundColor = Colors.Transparent ;
        panel.Text = "";
        disponible = true;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        
        if(On_Item_Selected != null)
        {
            On_Item_Selected(this);
        }
    }
}