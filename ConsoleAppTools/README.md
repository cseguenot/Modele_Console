# ConsoleAppTools

Fournit des outils pour applications console. Ces outils sont utilisés dans le projet Modèle_Console, qui donne des exemples de mise en œuvre de la plupart des fonctionnalités.

## MenuPage

Gère l'affichage d'une page de menu et l'exécution des actions associées aux menus

## Input et Output

Classes statiques qui offrent des méthodes pour faciliter la validation de la saisie utilisateur et l’affichage avec des couleurs et chaînes de formats.

La saisie de chaîne n'est obligatoire que si on spécifie une longueur min > 0
La saisie de tous les autres types de valeurs (nombres, booléens...) est obligatoire (l'utilisateur doit saisir une valeur valide).
La saisie de chemin de fichier ou dossier est également obligatoire.

Pour rendre une saisie optionnelle, il faut donc demander avant à l'utilisateur s'il veut saisir une valeur.

On peut spécifier une valeur par défaut à afficher après l'invite. L'utilisateur peut la confirmer en appuyant sur Entrée ou saisir une autre valeur.

## ConsoleCard

Affiche des données sous forme de fiche comportant des paires libellé – valeur

La méthode statique générique `From` crée une fiche à partir d'un objet passé en paramètre. Chaque ligne de la fiche est composée du libellé et de la valeur d'une propriété de l'objet. Le libellé correspond à la valeur de l'attribut `Display` s’il est renseigné, ou au nom de la propriété sinon.  
La méthode retourne la fiche créée (objet de type `ConsoleCard`)

La méthode `Display` affiche la fiche avec ou sans les libellés. On peut également préciser un titre à afficher au-dessus de la fiche.

## ConsoleTable

Affiche les données d’une collection sous forme tabulaire.

Il y a deux façons de créer un tableau :

-   En utilisant le constructeur auquel on passe la liste des colonnes du tableau. Il faut ensuite ajouter les lignes une par une en appelant la méthode `AddRow`.

-   En appelant la méthode `From`

La méthode `AddRow` permet d’ajouter une ligne à l’instance de tableau courante. Les colonnes du tableau doivent au préalable être définies.  
Les valeurs de la ligne sont passées sous forme d’un tableau d’objets dont le nombre d’éléments doit correspondre au nombre de colonnes du tableau.

La méthode statique générique `From` crée un tableau à partir d'une liste d'items. Si les items sont de type valeur ou string, le libellé de la colonne doit être spécifié. Sinon, les libellés sont déduits des propriétés du type de l'item (en reprenant leur attribut `Display` ou leur nom).  
La méthode retourne le tableau créé (objet de type `ConsoleTable`)

La méthode `Display` affiche le tableau selon le format spécifié. On peut afficher au-dessus, un libellé avec le nombre d’items.
