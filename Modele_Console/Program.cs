using ConsoleAppTools.TConsole;
using TestConsole;

TestApp.App.Title = "Appli de test";

// Ajout des pages
Page accueil = new PageTestAccueil();
TestApp.App.AddPage(accueil);
TestApp.App.AddPage(new PageTestMenus());
TestApp.App.AddPage(new PageTestTableaux());

// Affichage de la page d'accueil
TestApp.App.NavigateTo(accueil);
TestApp.App.Run();
