// See https://aka.ms/new-console-template for more information
using Outils.TConsole;

TestApp app = TestApp.Instance;
app.Title = "Appli de test";

// Ajout des pages
Page accueil = new PageTestAccueil();
app.AddPage(accueil);
app.AddPage(new PageTestMenus());
app.AddPage(new PageTestTableaux());

// Affichage de la page d'accueil
app.NavigateTo(accueil);
app.Run();
