using Microsoft.Maui.Controls;

namespace Introduccion;

public partial class Historia : ContentPage
{
	private List<ContentView> pages;
	int index = 0;
	public Historia()
	{
		InitializeComponent();
		pages = new List<ContentView>();
		index = 0;
		pages.Add(new Portada());
		pages.Add(new Logo());
		pages.Add(new Page_1());
        pages.Add(new PAge_2());
        pages.Add(new Page_3());
        Histo.Children.Add(pages[index]);
        index++;


    }

	private async void hist(object sender, EventArgs e)
	{
		Button text = (Button)sender;
		if(index >= pages.Count || text.Text == "Menu")
        {
			await Navigation.PushAsync(new MainMenu(), true);
			
		}else
        {
			
			await pages[index-1].FadeTo(0, 500, Easing.Linear);
            Histo.Children.Clear();
            Histo.Children.Add(pages[index]); 
			
			index++;
			
		}
	}
}