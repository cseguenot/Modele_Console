using ConsoleAppTools.TConsole;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace TestConsole
{
	public class PageTestAccueil : MenuPage
	{
		public PageTestAccueil(ConsoleApplication app, string title, bool addDefaultOptions = true) : base(app, title, addDefaultOptions)
		{
			Menu.AddOption("0", "Quitter l'application", () => Environment.Exit(0));
			Menu.AddOption("1", "Test menus", () => TestApp.App.NavigateTo(typeof(PageTestMenus)));
			Menu.AddOption("2", "Test tableaux", () => TestApp.App.NavigateTo(typeof(PageTestTableaux)));
			Menu.AddOption("3", "Test saisies", () => TestApp.App.NavigateTo(typeof(PageTestSaisies)));
		}
	}

	public class PageTestMenus : MenuPage
	{
		public PageTestMenus(ConsoleApplication app, string title, bool addDefaultOptions = true) : base(app, title, addDefaultOptions)
		{
			Menu.AddOption("1", "Liste des produits",
					() => Console.WriteLine("Affichage de la liste des produits...\n"));
			Menu.AddOption("2", "Nouveau produit",
					() => Console.WriteLine("Saisie d'un nouveau produit...\n"));
			Menu.AddOption("3", "Supprimer un produit",
					() => Console.WriteLine("Choix du produit à supprimer...\n"));
		}
	}

	public class PageTestTableaux : Page
	{
		public PageTestTableaux(ConsoleApplication app, string title) : base(app, title)
		{
		}

		public override void Run()
		{
			var table = new ConsoleTable("Col1", "Col2", "Col3");
			table.AddRow(1, 2, 3)
				  .AddRow("this line should be longer", "yes it is", "oh");

			Console.WriteLine("Format par défaut (Markdown):\n");
			table.Display();

			Console.WriteLine("Format alternatif:\n");
			table.Display(format: Formats.Alternative);
			Console.WriteLine();

			Console.WriteLine("Format minimal + compteur d'items:\n");
			table.Display("trucs", Formats.Minimal);
			Console.WriteLine();

			// Création d'un tableau à partir d'une liste d'objets
			var rows = new List<Something>();
			for (int i = 0; i < 10; i++)
			{
				rows.Add(new Something());
			}
			ConsoleTable.From(rows).Display();

			// Création d'un tableau d'éléments de type simple
			string[] tabArbres = { "Chêne", "Etre", "Peuplier", "Platane", "Saule" };
			ConsoleTable.From(tabArbres, "Arbres").Display();

			decimal[] tabPrix = { 9.99m, 12.80m, 15.20m, 19.50m, 25.25m };
			ConsoleTable.From(tabPrix, "Prix (€)").Display();

			base.Run();
		}
	}

	public class PageTestSaisies : Page
	{
		public PageTestSaisies(ConsoleApplication app, string title) : base(app, title)
		{
		}

		public override void Run()
		{
			bool male = Input.ReadBool("Etes-vous un homme (O/N) ?");
			string name = Input.ReadString("Saisissez votre prénom", 2, 50, "Pirilic");

			Output.WriteLine(ConsoleColor.DarkGreen, "Bonjour " + (male ? "Mr " : "Mme ") + name);
			Console.WriteLine();

			DateTime birthDate = Input.ReadDate("Saisissez votre date de naissance (format jj/mm/aaaa)", new DateTime(1900,1,1), DateTime.Today, new DateTime(1976, 12, 6));
			Output.WriteLine(ConsoleColor.DarkGreen, $"Vous avez donc {DateTime.Today.Year - birthDate.Year} ans");

			long num = Input.ReadInteger("Combien avez-vous de doigts ?", 0,10,10);

			decimal price = Input.ReadDecimal("Quel est votre salaire ?", 0m, 100000m);

			string resp = Input.ReadExistingPath("Saisissez un chemin de dossier", true, @"D:\csegu\Dropbox\Dev\Langages\CSharp\site-C#\cours");
			resp = Input.ReadExistingPath("Saisissez un chemin de fichier", false, @"D:\csegu\Dropbox\Dev\Langages\CSharp\site-C#\cours\home.md");

			// Choix multiples parmi une liste
			Console.WriteLine();
			string[] boissons = { "Sirop", "Café", "Chocolat", "Thé" };		
			List<int> choix = Input.ReadChoices("Boissons disponibles :", Enumerable.Range(1, 4), boissons);
			
			Console.Write("Vous avez choisi : ");
			for (int i = 0; i < choix.Count; i++) Console.Write(boissons[choix[i]-1] + ", ");
			Console.WriteLine();

			// Choix simple parmi un dictionnaire
			Console.WriteLine();
			Dictionary<char, string> boissons2 = new() { { 'a', "Sirop" }, { 'b', "Café" },{ 'c', "Chocolat" },{ 'd', "Thé" } };
			char choixLettre = Input.ReadChoice("Boissons disponibles :", boissons2.Keys, boissons2.Values);
			Console.Write($"Vous avez choisi du {boissons2[choixLettre]}");
			Console.WriteLine();

			// Choix simple parmi une énumération
			// NB/ On est obligé de transtyper les valeurs d'enum en int car le type utilisé doit implémenter IComparable
			Console.WriteLine();
			ImageTypes choice = (ImageTypes)Input.ReadChoice("Quel type d'images voulez-vous afficher ?",
						(int[])Enum.GetValues(typeof(ImageTypes)), Enum.GetNames(typeof(ImageTypes)));
			Console.Write($"Vous avez choisi les images de type {choice}");
			Console.WriteLine();

			base.Run();
		}
	}

	public enum ImageTypes { Jpeg, Png, Tiff, WebP }

	public class Something
	{
		private static int cnt;

		public Something()
		{
			Id = Guid.NewGuid().ToString("N");
			Name = "Elément " + (++cnt).ToString();
		}

		public string Id { get; set; }
		[DisplayName("Nom")]
		public string Name { get; set; }
	}
}
