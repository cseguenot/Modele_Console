using ConsoleAppTools.TConsole;
using System.ComponentModel;

namespace TestConsole
{
	// Page d'accueil avec menu principal
	public class PageTestAccueil
	{
		public static void Run()
		{
			List<(string lib, Action action)> mainMenu = new()
			{
				("Quitter l'application", () => Environment.Exit(0)),
				("Test menus", PageTestMenus.Run),
				("Test tableaux", PageTestTableaux.Run),
				("Test saisies", PageTestSaisies.Run)
			};

			MenuPage page = new(mainMenu);
			page.Run();
		}
	}

	// Page de sous-menu avec retour possible au menu principal
	public class PageTestMenus
	{
		public static void Run()
		{
			List<(string lib, Action action)> menu = new()
			{
				("Revenir au menu principal", PageTestAccueil.Run),
				("Liste des produits", () => Console.WriteLine("Affichage de la liste des produits...\n")),
				("Nouveau produit", () => Console.WriteLine("Saisie d'un nouveau produit...\n")),
				("Supprimer un produit", () => Console.WriteLine("Choix du produit à supprimer...\n"))
			};

			new MenuPage(menu).Run();
		}
	}

	public class PageTestTableaux
	{
		public static void Run()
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
		}
	}

	public class PageTestSaisies
	{
		public static void Run()
		{
			bool male = Input.ReadBool("Etes-vous un homme (O/N) ?");
			string name = Input.ReadString("Saisissez votre prénom", 2, 50, "Pirilic");

			Output.WriteLine(ConsoleColor.DarkGreen, "Bonjour " + (male ? "Mr " : "Mme ") + name);
			Console.WriteLine();

			DateTime birthDate = Input.ReadDate("Saisissez votre date de naissance (format jj/mm/aaaa)", new DateTime(1900, 1, 1), DateTime.Today, new DateTime(1976, 12, 6));
			Output.WriteLine(ConsoleColor.DarkGreen, $"Vous avez donc {DateTime.Today.Year - birthDate.Year} ans");

			long num = Input.ReadInteger("Combien avez-vous de doigts ?", 0, 10, 10);

			decimal price = Input.ReadDecimal("Quel est votre salaire ?", 0m, 100000m);

			string resp = Input.ReadExistingPath("Saisissez un chemin de dossier", true, @"D:\csegu\Dropbox\Dev\Langages\CSharp\site-C#\cours");
			resp = Input.ReadExistingPath("Saisissez un chemin de fichier", false, @"D:\csegu\Dropbox\Dev\Langages\CSharp\site-C#\cours\home.md");

			// Choix multiples parmi une liste
			Console.WriteLine();
			string[] boissons = { "Sirop", "Café", "Chocolat", "Thé" };
			List<int> choix = Input.ReadChoices("Boissons disponibles :", Enumerable.Range(1, 4), boissons);

			Console.Write("Vous avez choisi : ");
			for (int i = 0; i < choix.Count; i++) Console.Write(boissons[choix[i] - 1] + ", ");
			Console.WriteLine();

			// Choix simple parmi un dictionnaire
			Console.WriteLine();
			Dictionary<char, string> boissons2 = new() { { 'a', "Sirop" }, { 'b', "Café" }, { 'c', "Chocolat" }, { 'd', "Thé" } };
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
