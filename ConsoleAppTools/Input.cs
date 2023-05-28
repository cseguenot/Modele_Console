using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace ConsoleAppTools.TConsole
{
	/// <summary>
	/// Classe offrant des méthodes de saisie en mode console
	/// </summary>
	public static class Input
	{
		private static readonly string CONFIRM_DEFAULT = "Appuyez [Entrée] pour confirmer cette valeur, [Echap] pour saisir une autre valeur.";

		/// <summary>
		///  Demande l'appui sur une touche
		/// </summary>
		public static ConsoleKeyInfo ReadKey(string prompt)
		{
			Output.WriteLine(prompt);
			return Console.ReadKey(true);
		}

		/// <summary>
		/// Demande la saisie d'une chaîne dont la longueur est comprise dans un intervalle
		/// </summary>
		public static string ReadString(string prompt, int minLength, int maxLength, string? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (!string.IsNullOrEmpty(defaultValue))
			{
				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter)
				{
					if (defaultValue.Length >= minLength && defaultValue.Length <= maxLength)
						return defaultValue;
					else
						Output.WriteLine(ConsoleColor.Red, $"La valeur par défaut {defaultValue} n'a pas une longeur comprise entre {minLength} et {maxLength}...");
				}
			}

			bool correct = false;
			string? value;
			do
			{
				Console.Write(prompt + " : ");
				value = Console.ReadLine()?.Trim();
				if (value?.Length < minLength)
					Output.WriteLine(ConsoleColor.Red, $"La valeur doit faire au moins {minLength} caractères");
				else if (value?.Length > maxLength)
					Output.WriteLine(ConsoleColor.Red, $"La valeur ne doit pas excéder {maxLength} caractères");
				else
					correct = true;

			} while (!correct);

			return value ?? string.Empty;
		}

		/// <summary>
		/// Demande la saisie d'un nombre entier compris dans un intervalle
		/// </summary>
		public static int ReadInteger(string prompt, int min = int.MinValue, int max = int.MaxValue, int? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter)
				{
					if (defaultValue.Value >= min && defaultValue.Value <= max)
						return defaultValue.Value;
					else
						Output.WriteLine(ConsoleColor.Red, $"La valeur par défaut {defaultValue} n'est pas comprise entre {min} et {max}...");
				}
			}

			int value;
			bool correct = false;
			do
			{
				Console.Write(prompt + " : ");
				string? resp = Console.ReadLine();
				if (int.TryParse(resp, out value))
					correct = TestValue(value, min, max);

			} while (!correct);

			return value;
		}

		/// <summary>
		/// Demande la saisie d'un nombre décimal compris dans un intervalle
		/// </summary>
		public static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue, decimal max = decimal.MaxValue, decimal? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter)
				{
					if (defaultValue.Value >= min && defaultValue.Value <= max)
						return defaultValue.Value;
					else
						Output.WriteLine(ConsoleColor.Red, $"La valeur par défaut {defaultValue} n'est pas comprise entre {min} et {max}...");
				}
			}

			decimal value;
			bool correct = false;
			do
			{
				Console.Write(prompt + " : ");
				string? resp = Console.ReadLine();
				if (decimal.TryParse(resp, out value))
					correct = TestValue(value, min, max);

			} while (!correct);

			return value;
		}

		// Teste si une valeur est dans un intervalle donné et affiche un message adéquat si ce n'est pas le cas
		// Renvoie un booléen indiquant le résultat du test
		private static bool TestValue(IComparable value, IComparable min, IComparable max)
		{
			if (value.CompareTo(min) < 0)
			{
				Output.WriteLine(ConsoleColor.Red, $"Vous devez saisir un nombre >= {min}");
				return false;
			}

			if (value.CompareTo(max) > 0)
			{
				Output.WriteLine(ConsoleColor.Red, $"Vous devez saisir un nombre <= {max}");
				return false;
			}

			return true;
		}

		/// <summary>
		/// Demande la saisie d'une valeur booléenne (O/N ou 0/1)
		/// </summary>
		public static bool ReadBool(string prompt)
		{
			bool correct = false;
			bool value = true;
			do
			{
				Console.Write(prompt + " : ");
				string? input = Console.ReadLine();
				if (input == "0" || input?.ToUpper() == "N")
				{
					value = false;
					correct = true;
				}
				else if (input == "1" || input?.ToUpper() == "O")
				{
					value = true;
					correct = true;
				}
			} while (!correct);

			return value;
		}

		/// <summary>
		/// Demande la saisie d'une date
		/// </summary>
		public static DateTime ReadDate(string prompt, DateTime? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				Console.WriteLine($"{prompt} : {defaultValue:d}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue.Value;
			}

			bool correct;
			DateTime value;
			do
			{
				Console.Write(prompt + " : ");
				string? resp = Console.ReadLine();
				correct = DateTime.TryParse(resp, out value);
			} while (!correct);

			return value;
		}

		/// <summary>
		/// Demande la saisie d'une date comprise dans un intervalle
		/// </summary>
		public static DateTime ReadDate(string prompt, DateTime min, DateTime max, DateTime? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				Console.WriteLine($"{prompt} : {defaultValue:d}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter)
				{
					if (defaultValue.Value >= min && defaultValue.Value <= max)
						return defaultValue.Value;
					else
						Output.WriteLine(ConsoleColor.Red, $"La valeur par défaut {defaultValue} n'est pas comprise entre {min} et {max}...");
				}
			}

			bool correct = false;
			DateTime value;
			do
			{
				value = ReadDate(prompt);
				if (value.CompareTo(min) < 0)
					Output.WriteLine(ConsoleColor.Red, $"Vous devez saisir une date >= {min:d}");
				else if (value.CompareTo(max) > 0)
					Output.WriteLine(ConsoleColor.Red, $"Vous devez saisir une date <= {max:d}");
				else
					correct = true;
			} while (!correct);

			return value;
		}

		/// <summary>
		/// Demande la saisie d'un chemin de fichier ou de dossier et vérifie son existence
		/// </summary>
		/// <param name="prompt">Message d'invite</param>
		/// <param name="isFolder">true pour demander la saisie d'un chemin de dossier, false pour un chemin de fichier</param>
		/// <returns>Chemin du fichier ou dossier</returns>
		public static string ReadExistingPath(string prompt, bool isFolder = false, string? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (!string.IsNullOrEmpty(defaultValue))
			{
				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter)
				{
					if (!isFolder && File.Exists(defaultValue) || isFolder && Directory.Exists(defaultValue))
						return defaultValue;
					else
						Output.WriteLine(ConsoleColor.Red, $"Le chemin par défaut ({defaultValue}) ne correspond à aucun fichier ou dossier existant...");
				}
			}

			string? path = string.Empty;
			bool pathOK = false;
			while (!pathOK)
			{
				Console.Write(prompt + " : ");
				path = Console.ReadLine();

				if (string.IsNullOrWhiteSpace(path))
					pathOK = false;
				else if (!isFolder && !File.Exists(path))
					Output.WriteLine(ConsoleColor.Red, "Ce fichier n'existe pas");
				else if (isFolder && !Directory.Exists(path))
					Output.WriteLine(ConsoleColor.Red, "Ce dossier n'existe pas");
				else pathOK = true;
			}

			return path ?? string.Empty;
		}

		/// <summary>
		/// Demande la saisie d'un Guid
		/// <param name="prompt">Message d'invite</param>
		/// <param name="defaultValue"></param>
		/// </summary>
		public static Guid ReadGuid(string prompt, Guid? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue.Value;
			}

			bool correct;
			Guid value;
			do
			{
				Console.Write(prompt + " : ");
				string? resp = Console.ReadLine();
				correct = Guid.TryParse(resp, out value);
			} while (!correct);

			return value;
		}


		/// <summary>
		/// Demande le choix d'une valeur parmi une liste
		/// </summary>
		/// <typeparam name="T">Type des éléments constituant la liste</typeparam>
		/// <param name="prompt">Message d'invite</param>
		/// <param name="options">Liste des choix possibles</param>
		/// <param name="objects">Liste des objets associés aux options. Chaque objet est affiché en appelant sa méthode ToString</param>/// 
		/// <returns>Valeur choisie</returns>
		public static T? ReadChoice<T>(string prompt, IEnumerable<T> options, IEnumerable<object> objects) where T : IComparable<T>
		{
			return ReadChoices(prompt, options, objects, false).FirstOrDefault();
		}

		/// <summary>
		/// Demande le choix d'une ou plusieurs valeurs parmi une liste
		/// </summary>
		/// <typeparam name="T">Type des éléments constituant la liste</typeparam>
		/// <param name="prompt">Message d'invite</param>
		/// <param name="options">Liste des options possibles</param>
		/// <param name="objects">Liste des objets associés aux options. Chaque objet est affiché en appelant sa méthode ToString</param>
		/// <param name="multiple">Autoriser ou non un choix multiple (valeurs séparées par des virgules)</param>
		/// <returns>Liste des valeurs choisies sans doublons</returns>
		public static List<T> ReadChoices<T>(string prompt, IEnumerable<T> options, IEnumerable<object> objects, bool multiple = true) where T : IComparable<T>
		{
			// Affichage du message d'invite
			Console.WriteLine(prompt);
			Console.WriteLine();

			// Affichage de la liste des valeurs possibles avec leurs libellés
			List<string?> labels = objects.Select(o => o.ToString()).ToList();
			int i = 0;
			foreach (T opt in options) Console.WriteLine($"{opt} : {labels[i++]}");
			Console.WriteLine();

			// Récupération du ou des choix
			string[] sChoices;
			List<T> tChoices = new List<T>();
			bool correct;
			do
			{
				correct = true;
				Console.Write(multiple ? "Vos choix séparés par des virgules : " : "Votre choix : ");			
				string resp = Console.ReadLine()!.Replace(" ", "").Replace("\t", "");

				sChoices = multiple ? resp.Split(',', StringSplitOptions.RemoveEmptyEntries) : new string[] { resp };

				if (!sChoices.Any())
				{
					correct = false;
					Output.WriteLine(ConsoleColor.Red, "Vous devez saisir au moins une valeur");
				}

				foreach (string s in sChoices)
				{
					try
					{
						// On convertit le choix dans le bon type...
						T choice = (T)Convert.ChangeType(s, typeof(T));

						//... et on vérifie qu'il est dans la liste
						if (!options.Contains<T>(choice))
						{
							correct = false;
							Output.WriteLine(ConsoleColor.Red, $"Le choix {s} ne fait pas partie de la liste");
						}
						else
						{
							// Si tout est OK, on ajoute ce choix à la liste typée
							tChoices.Add(choice);
						}
					}
					catch (FormatException)
					{
						correct = false;
						Output.WriteLine(ConsoleColor.Red, $"Le choix {s} n'est pas valide");
					}
				}
			} while (!correct);

			return tChoices.Distinct().ToList();
		}
	}
}