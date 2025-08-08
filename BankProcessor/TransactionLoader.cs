using BankProcessor.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BankProcessor
{
	public class TransactionLoader
	{
		IEnumerable<String> ListaArchivos;
		List<String> AllowedExtensions;
		public IEnumerable<Transaction> Transactions = new List<Transaction>();
		IEnumerable<ITransactionParser> TransactionParsers;

		/// <summary>
		/// Inicializa la ruta de cargado
		/// </summary>
		/// <param name="path">Ruta de archivos</param>
		public TransactionLoader(String path)
		{
			if (!Directory.Exists(path))
			{
				Console.WriteLine("El directorio no existe.");
			}
			else
			{
				this.ListaArchivos = Directory
					 .EnumerateFiles(path, "*.*", SearchOption.AllDirectories)
					 .Where(file => AllowedExtensions.Contains(Path.GetExtension(file).TrimStart('.').ToLowerInvariant()));
			}
		}

		/// <summary>
		/// Inicializa las extensiones permitidas
		/// </summary>
		/// <param name="extensions">Listado de extensiones</param>
		/// <exception cref="ArgumentNullException"></exception>

		public void setAllowedExtensions(String[] extensions)
		{
			if (extensions == null || extensions.Length < 1)
			{
				throw new ArgumentNullException("El valor en extensiones no puede ser nulo ni vacio");
			}
			this.AllowedExtensions = extensions.ToList();
		}

		/// <summary>
		/// Inicializa los bancos permitidos
		/// </summary>
		/// <param name="banks">Listado de bancos</param>
		/// <exception cref="ArgumentNullException"></exception>

		public void setAllowedBanks(String[] banks)
		{
			if (banks == null || banks.Length < 1)
			{
				throw new ArgumentNullException("El valor en bancos permitidos no puede ser nulo ni vacio");
			}
			Banks.List = banks.ToList();
		}

		/// <summary>
		/// Inicializa los conversores de archivos
		/// </summary>
		/// <param name="parsers">Listado de conversores</param>
		/// <exception cref="ArgumentNullException"></exception>

		public void setFilesParser(IEnumerable<ITransactionParser> parsers)
		{
			if (parsers == null || parsers.Count() < 1)
			{
				throw new ArgumentNullException("El valor no puede ser nulo ni vacio");
			}
			this.TransactionParsers = parsers;
		}

		/// <summary>
		/// Carga las transacciones de los archivo
		/// </summary>
		/// <exception cref="ArgumentNullException"></exception>
		/// <exception cref="Exception"></exception>

		public void loadTransactions()
		{
			if (AllowedExtensions == null || AllowedExtensions.Count < 1)
			{
				throw new ArgumentNullException("Debe agregar las extensiones permitidas");
			}
			if (TransactionParsers == null || TransactionParsers.Count() < 1)
			{
				throw new ArgumentNullException("Debe agregar el conversor del archivo");
			}
			if (AllowedExtensions.Count != TransactionParsers.Count())
			{
				throw new Exception("La cantidad de extensiones debe coincidir con la cantidad de conversores");
			}
			if (Banks.List.Count < 0)
			{
				throw new Exception("No se encontró lista de bancos permitidos");
			}
			if (!(ListaArchivos.Count() > 0))
			{
				Console.WriteLine("No se encontraron archivos a procesar en la ruta.");
				return;
			}

			Parallel.ForEach(ListaArchivos, filePath =>
			{
				String ext = filePath.Substring(filePath.LastIndexOf('.') + 1);
				ITransactionParser parser = TransactionParsers.ElementAt(AllowedExtensions.IndexOf(ext));
				using (StreamReader reader = new StreamReader(filePath))
				{
					List<Transaction> result = parser.Parse(reader.BaseStream).ToList();
					Console.WriteLine($"Total de transacciones {result.Count} en archivo {filePath}.");
					Transactions = Transactions.Concat(result);
				}
			});

			Console.WriteLine("Se leyeron todos los archivos.");
		}
	}
}
