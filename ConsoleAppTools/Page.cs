using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppTools.TConsole
{
	/// <summary>
	/// Modélise une page d'application console
	/// </summary>
	public abstract class Page
	{
		/// <summary>
		/// Titre de la page
		/// </summary>
		public string Title { get; }

		protected ConsoleApplication AppInstance { get; }

		/// <summary>
		/// Crée une nouvelle page avec un titre et reliée à l'application
		/// </summary>
		/// <param name="title">Titre de la page affiché automatiquement</param>
		/// <param name="app">Application à laquelle la page appartient</param>
		public Page(ConsoleApplication app, string title)
		{
			AppInstance = app;
			Title = title;
		}

		/// <summary>
		/// Affiche la page et attend un appui sur Echap pour revenir au menu
		/// </summary>
		public virtual void Run()
		{
			while (Input.ReadKey("Appuyer sur Echap pour revenir au menu").Key != ConsoleKey.Escape) ;
			AppInstance.NavigateBack();
		}
	}

	/// <summary>
	/// Modélise une page avec menu intégré
	/// </summary>
	public abstract class MenuPage : Page
	{
		/// <summary>
		/// Obtient la liste des options de menu à ajouter sur toutes les pages
		/// </summary>
		public static List<Option> DefaultOptions { get; }

		/// <summary>
		/// Optient le menu associé à la page
		/// </summary>
		public Menu Menu { get; }

		static MenuPage()
		{
			DefaultOptions = new List<Option>();
		}

		/// <summary>
		/// Créer une page avec un menu
		/// </summary>
		/// <param name="title">Titre de la page</param>
		/// <param name="addDefaultOptions">Indique si les entrées de menu par défaut
		/// définies par la propriété DefaultOptions doivent être ajoutées</param>
		public MenuPage(ConsoleApplication app, string title, bool addDefaultOptions = true) : base(app, title)
		{
			Menu = new Menu();
			if (addDefaultOptions)
			{
				foreach (var opt in DefaultOptions)
					Menu.AddOption(opt);
			}
		}

		/// <summary>
		/// Affiche la page
		/// </summary>
		public override void Run()
		{
			// Affichage du menu
			Menu.Prompt();
		}
	}
}
