using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AdventiKalendarium
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
		private List<string> ajandekok = new List<string>(){
	   "egy csoki 🍫", "egy forró tea ☕", "egy mosoly 😊", "egy hópihe ❄️",
	   "egy ölelés 🤗", "egy karácsonyi zene 🎶", "egy meleg pulcsi 🧶",
	   "egy gyertyafény 🕯️", "egy finom süti 🍪", "egy séta a hóban 🚶‍♀️",
	   "egy csillagfény ✨", "egy bögre forralt bor 🍷", "egy boldog emlék 💭",
	   "egy karácsonyi mese 📖", "egy szaloncukor 🍬", "egy kis pihenés 😌",
	   "egy új remény 💫", "egy meglepetés 🎁", "egy baráti üzenet 💌",
	   "egy tábla csoki 🍫", "egy nevetés 😂", "egy dal 🎵", "egy ölelés 💖",
	   "egy karácsonyi csoda 🌟"
		};

		private int kovetkezoNap = 1;

		public MainWindow()
        {
            InitializeComponent();
			KeszitsKalendariumot();
        }

		private void KeszitsKalendariumot()
		{
			int sorokSzama = 6;
			int oszlopokSzama = 4;

			for (int i = 0; i < sorokSzama; i++)
			{
				mainGrid.RowDefinitions.Add(new RowDefinition());
			}

			for (int i = 0; i < oszlopokSzama; i++)
			{
				mainGrid.ColumnDefinitions.Add(new ColumnDefinition());
			}

			List<int>napok = Enumerable.Range(1,24).ToList();
			Random r = new Random();
			napok = napok.OrderBy(i => r.Next()).ToList();

			Brush[] szinek = new Brush[]
			{
				Brushes.LightCoral, Brushes.LightBlue, Brushes.LightGreen,
				Brushes.LightPink, Brushes.LightSalmon, Brushes.LightSeaGreen,
				Brushes.LightSkyBlue, Brushes.LightSteelBlue, Brushes.LightYellow,
				Brushes.PaleGreen, Brushes.Plum, Brushes.PeachPuff,
				Brushes.Khaki, Brushes.MistyRose, Brushes.PowderBlue,
				Brushes.Thistle, Brushes.Honeydew, Brushes.AliceBlue,
				Brushes.Lavender, Brushes.Wheat, Brushes.Moccasin,
				Brushes.PaleTurquoise, Brushes.Bisque, Brushes.PaleVioletRed
			};

			int index = 0;

			for (int i = 0; i < sorokSzama; i++)
			{
				for (int j = 0; j < oszlopokSzama; j++)
				{
					Button btn = new Button();
					btn.Content = napok[index];
					btn.Margin = new Thickness(5);
					btn.Background = szinek[index % szinek.Length];
					btn.Click += Button_Click;

					Grid.SetRow(btn, i);
					Grid.SetColumn(btn, j);
					mainGrid.Children.Add(btn);
					index++;
				}
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			Button b = sender as Button;
			int nap = int.Parse(b.Content.ToString());

			if (nap != kovetkezoNap)
			{
				tb_info.Text = $"Még nem nyitottad ki a(z) {kovetkezoNap}. ablakot!";
				return;
			}

			//MessageBox.Show($"A mai napi ajándékod: {nap}", "Adventi ajándék", MessageBoxButton.OK, MessageBoxImage.Information);
			tb_info.Text = $"A mai napi ajándékod: {ajandekok[nap-1]}";
			b.IsEnabled = false;
			b.Background = Brushes.LightGray;

			kovetkezoNap++;
		}
	}
}