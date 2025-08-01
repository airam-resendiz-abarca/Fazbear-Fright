using System.Drawing;

namespace Minigames;

public partial class Memorama : ContentPage
{
	List<Carta> cartaList;
	private int no_cards;
	List<string> names;

	Carta? Last_select;
	public Memorama()
	{
		InitializeComponent();
		
		Carta card;
		Last_select = null;
		cartaList = new List<Carta>();
		names= new List<string> { 
			"moondrop.jpg",
			"sundrop.jpg",
			"poster.jpg",
			"chica.jpg",
			"roxane.jpg",
			"monty.jpg",
			"gfreddy.jpg"
		};
        no_cards = 2*names.Count;

		

        for (int i = 0; i<no_cards ; i++)
		{
            card = new Carta();
            card.Margin = new Thickness(10, 20);
			card.OnsomebuttonClicked += check_pairs;
			cartaList.Add(card);
			if(i < (no_cards / 2))
			{
				Tablero.ColumnDefinitions.Add(new ColumnDefinition());

            }else if(i == (no_cards / 2))
			{
				Tablero.RowDefinitions.Add(new RowDefinition());
				Tablero.RowDefinitions.Add(new RowDefinition());
			}
			
        }	


		Random random = new Random();
		int index = 0;
		List<int> colocados = new List<int>();
		for(int i = 0;i<no_cards ; i++)
		{
			int j;
			do
			{
                j = random.Next(0, no_cards);
            }while( colocados.Contains(j) );
			colocados.Add(j);
			cartaList[j].Source = names[index];

            index++;
            if (index == (no_cards / 2))
			{
				index = 0;
			}
			
		}

		int k = 0, m = 0;
		foreach(Carta carta in cartaList) { 
			
			Tablero.Add(carta, k, m);

            k++;
            if (k == (cartaList.Count / 2))
            {
                k = 0;
                m = 1;
            }
            


        }

		flip_board();

		this.Dispatcher.StartTimer(new TimeSpan(0, 0, 2), () => { flip_board(); return false; });
	}

	private void flip_board()
	{
		foreach(Carta carta in cartaList)
		{
			carta.voltear_carta();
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

    private void check_pairs(object sender)
	{
		if(Last_select == null)
		{
			Last_select = (Carta)sender;
		}
		else
		{
			Carta actu = (Carta)sender;
			if(Last_select.Source == actu.Source)
			{
				Last_select.BackgroundColor = actu.BackgroundColor = Colors.Green;
                actu.OnsomebuttonClicked -= check_pairs;
                Last_select.OnsomebuttonClicked -= check_pairs;
            }
			else
			{
				Carta actu_2 = Last_select;
				this.Dispatcher.StartTimer(TimeSpan.FromMilliseconds(500),()=>{ 
					
					actu.voltear_carta();
                    actu_2.voltear_carta();
					return false; });
				
                
            }
            Last_select = null;
			winner_condition();
        }
	}

	private async void winner_condition()
	{
		foreach(Carta carta in cartaList)
		{
			if(carta.BackgroundColor != Colors.Green)
			{
				return;
			}
		}
		await DisplayAlert("Falicidades", "Ganaste el juego", "OK");
		Endo_M1MiC.FazBear_situation sit = (Endo_M1MiC.FazBear_situation)this.BindingContext;
		sit.Fazcoins += 20;
		Shell.Current.GoToAsync("//Minigames");
		//await Navigation.PopAsync();
	}
    private async void show_Help(object sender, EventArgs e)
    {
        await DisplayAlert("Memorama", "Presiona las cartas para voltearlas y  formar parejas\nObjetivo: Encontrar todas las parejas", "Gracias");
    }
}