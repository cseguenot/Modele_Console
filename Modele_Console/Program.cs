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

// Modif des couleurs de fond et de police par défaut
Console.BackgroundColor = ConsoleColor.White;
Console.ForegroundColor = ConsoleColor.Black;

ConsoleApplication app = TestApp.App;

// Ajout des pages
Page pageAccueil = new PageTestAccueil(app, "Accueil");
app.AddPage(pageAccueil);
app.AddPage(new PageTestMenus(app, "Test des menus"));
app.AddPage(new PageTestTableaux(app, "Test des tableaux"));
app.AddPage(new PageTestSaisies(app, "Test des saisies"));

// Affichage de la page d'accueil
app.NavigateTo(pageAccueil);
app.Run();
