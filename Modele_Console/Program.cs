using ConsoleAppTools.TConsole;
using System.Text;
using TestConsole;

/* Utilisation standard des outils :
 * Dans Program, créer les différentes pages et les ajouter à l'appli
 * Les pages de menus sont des pages spéciales permettant d'accéder à d'autres pages
 * Dans chaque page finale, placer la logique métier dans la métode Display
 * A la fin de cette méthode, appeler NavigateBack pour revenir au menu précédent
 * Utiliser les méthodes de la classe Input pour faire saisir des infos à l'utilisateur en contrôlant
 * leurs formats et valeurs et en affichant certains messages d'erreurs.
 * 
 */

TestApp.App.Title = "Appli de test";

// Ajout des pages
Page pageAccueil = new PageTestAccueil("Accueil");
TestApp.App.AddPage(pageAccueil);
TestApp.App.AddPage(new PageTestMenus("Test des menus"));
TestApp.App.AddPage(new PageTestTableaux("Test des tableaux"));
TestApp.App.AddPage(new PageTestSaisies("Test des saisies"));

// Affichage de la page d'accueil
TestApp.App.NavigateTo(pageAccueil);
TestApp.App.Run();

