namespace Minigames;

public partial class Carta : ContentView
{
	private Frame atras, adelante;
	private bool boca_arriba;
	public Frame Reverso
	{
		get { return atras; }
		set { atras = value; }
	}

	public Frame Anverso
	{
		get { return adelante;}
		set { adelante = value; }
	}

	public string Source
	{
		get { return poster.Source.ToString(); }
		set { poster.Source = value; }
	}

	public delegate void ButtonClicked(object sender);
	public ButtonClicked OnsomebuttonClicked { get; set; }

	public Carta()
	{
		InitializeComponent();
		atras = reverso;
		adelante = anverso;

		boca_arriba = false;
	}

	public void flip_button(object sender, EventArgs e)
	{
		voltear_carta();
		if (OnsomebuttonClicked != null)
		{
			OnsomebuttonClicked(this);
		}

	}

    public void voltear_carta()
    {
        Animation flip;
        if (boca_arriba)
        {
            flip = new Animation {
            {0,0.5,new Animation( (v)=>anverso.RotateYTo(v),360,270,Easing.CubicOut, null ) },
            {0.5,1,new Animation( (v) => reverso.RotateYTo(v),90,0,Easing.CubicOut,()=>{reverso.IsVisible = true; anverso.IsVisible = false; }) }
            };
            boca_arriba = false;
        }
        else
        {
            flip = new Animation {
            {0,0.5,new Animation( (v)=>reverso.RotateYTo(v),0,90,Easing.CubicOut,null) },
            {0.5,1,new Animation( (v) => anverso.RotateYTo(v),270,360,Easing.CubicOut,()=>{reverso.IsVisible = false; anverso.IsVisible = true; } ) }
            };
            boca_arriba = true;
        }
        flip.Commit(this, "Carta", 24, 200, null, null, null);

    }
}