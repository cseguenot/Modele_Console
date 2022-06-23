using System;
using System.IO;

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
		/// Demande la saisie d'une chaîne de longeur comprise dans un intervalle
		/// </summary>
		public static string ReadString(string prompt, int minLength, int maxLength, string? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (!string.IsNullOrEmpty(defaultValue))
			{
				if (defaultValue.Length < minLength || defaultValue.Length > maxLength)
					throw new ArgumentOutOfRangeException("La valeur par défaut ne respecte pas les longueurs min et max spécifiées");

				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue;
			}

			bool correct = false;
			string value;
			do
			{
				Console.Write(prompt + " : ");
				value = Console.ReadLine().Trim();
				if (value.Length < minLength)
					Output.WriteLine(ConsoleColor.Red, $"La valeur doit faire au moins {minLength} caractères");
				else if (value.Length > maxLength)
					Output.WriteLine(ConsoleColor.Red, $"La valeur ne doit pas excéder {maxLength} caractères");
				else
					correct = true;

			} while (!correct);

			return value;
		}

		/// <summary>
		/// Demande la saisie d'un nombre entier compris dans un intervalle
		/// </summary>
		public static int ReadInteger(string prompt, int min = int.MinValue, int max = int.MaxValue, int? defaultValue = null)
		{
			// Si une VPD est renseignée
			if (defaultValue.HasValue)
			{
				if (defaultValue.Value < min || defaultValue.Value > max)
					throw new ArgumentOutOfRangeException("La valeur par défaut ne respecte pas les valeurs min et max spécifiées");

				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue.Value;
			}

			int value;
			bool correct = false;
			do
			{
				Console.Write(prompt + " : ");
				string resp = Console.ReadLine();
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
				if (defaultValue.Value < min || defaultValue.Value > max)
					throw new ArgumentOutOfRangeException("La valeur par défaut ne respecte pas les valeurs min et max spécifiées");

				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue.Value;
			}

			decimal value;
			bool correct = false;
			do
			{
				Console.Write(prompt + " : ");
				string resp = Console.ReadLine();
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
				string input = Console.ReadLine();
				if (input == "0" || input.ToUpper() == "N")
				{
					value = false;
					correct = true;
				}
				else if (input == "1" || input.ToUpper() == "O")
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
				string resp = Console.ReadLine();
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
				if (defaultValue.Value < min || defaultValue.Value > max)
					throw new ArgumentOutOfRangeException("La valeur par défaut ne respecte pas les valeurs min et max spécifiées");

				Console.WriteLine($"{prompt} : {defaultValue:d}");
				Console.WriteLine("Appuyez [Entrée] pour confirmer cette valeur, [Echap] pour sasir une autre valeur.");
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue.Value;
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
				if ((!isFolder && !File.Exists(defaultValue)) || (isFolder && !Directory.Exists(defaultValue)))
					throw new ArgumentOutOfRangeException("La chemin par défaut ne correspond pas à un fichier ou dossier existant");

				Console.WriteLine($"{prompt} : {defaultValue}");
				Console.WriteLine(CONFIRM_DEFAULT);
				if (Console.ReadKey(true).Key == ConsoleKey.Enter) return defaultValue;
			}

			string path = string.Empty;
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

			return path;
		}

		/// <summary>
		/// Demande la saisie d'un Guid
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
				string resp = Console.ReadLine();
				correct = Guid.TryParse(resp, out value);
			} while (!correct);

			return value;
		}
	}
}