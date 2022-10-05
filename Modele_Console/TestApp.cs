using ConsoleAppTools.TConsole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestConsole
{
	public class TestApp : ConsoleApplication
	{
		public static readonly TestApp App = new TestApp();

		// Constructeur
		public TestApp() : base("Appli de test")
		{
			// Définition des options de menu à ajouter dans tous les menus de pages
			MenuPage.DefaultOptions.Add(
				new Option("a", "Accueil", () => App.NavigateHome()));

			//MenuPage.DefaultOptions.Add(
			//	new Option("p", "Page précédente", () => _instance.NavigateBack()));
		}

	}
}
