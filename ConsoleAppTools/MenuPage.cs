using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppTools.TConsole
{
	/// <summary>
	/// Gère l'affichage d'une page de menu et l'exécution des actions associées aux menus
	/// </summary>
	public class MenuPage
	{
		public MenuPage(List<(string lib, Action action)> menu)
		{
			Menu = menu;
		}

		/// <summary>
		/// Entrées de menu et leurs actions associées
		/// </summary>
		public List<(string lib, Action action)> Menu { get; }

		// Excécute la page en boucle
		public void Run()
		{
			while (true)
			{
				// Récupère les libellés du menu
				var libs = Menu.Select(m => m.lib);

				// Affiche le menu, récupère le choix et vide l'écran
				int choix = Display(libs);
				Console.Clear();

				// Ecécute l'action correspondant au menu choisi
				Menu[choix].action();

				// Attend l'appui sur Echap pour vider l'écran et continuer la boucle
				Console.WriteLine("\nAppuyez sur Echap pour revenir au menu...");
				while (Console.ReadKey(true).Key != ConsoleKey.Escape) ;
				Console.Clear();
			}
		}

		// Affiche le menu et demande de faire un choix
		private int Display(IEnumerable<string> libMenus)
		{
			int cpt = 0;
			foreach (string lib in libMenus)
			{
				Console.WriteLine($"{cpt++} : {lib}");
			}

			// Récupère et contrôle le choix
			Console.WriteLine("\nVotre choix ?");
			int choix = 0;
			bool choixOK = false;
			while (!choixOK)
			{
				string? rep = Console.ReadLine();
				choixOK = int.TryParse(rep, out choix) && choix >= 0 & choix < cpt;
			}

			return choix;
		}
	}
}
