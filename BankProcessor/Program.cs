using BankProcessor.Models;
using System.Diagnostics;
using System.Linq;

namespace BankProcessor
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Implementar carga y procesamiento de archivos");
			//0. Inicializar componentes e implementaciones
			TransactionLoader loader = new TransactionLoader();
			CsvTransactionParser cvsParser = new CsvTransactionParser();
			JsonTransactionParser jsonParser = new JsonTransactionParser();
			TransactionProcessor processor = new TransactionProcessor();
			Console.WriteLine("Ingrese la ruta del archivo");
			String path = Console.ReadLine();
			try
			{
				var stopwatch = Stopwatch.StartNew();
				//Se valida que la ruta sí exista
				if (Path.Exists(path))
				{
					//Se obtienen todos los archivos de la ruta
					var dirs = Directory.EnumerateFiles(path, "*.*", SearchOption.TopDirectoryOnly);

					IEnumerable<Transaction> transactions = null;
					List<Transaction> totalTransactions = new List<Transaction>();
					List<Transaction> rejectedTransactions = null;

					Parallel.ForEach(dirs, fileName =>
					{
						//1. Cargar archivos
						Stream streamFile = loader.LoadStreamFile(fileName);
						String ext = Path.GetExtension(fileName);
						switch (ext)
						{
							case ".csv":
								transactions = cvsParser.Parse(streamFile);
								break;
							case ".json":
								transactions = jsonParser.Parse(streamFile);
								break;
							default:
								break;
						}
						totalTransactions.AddRange(transactions);
					});

					if (totalTransactions.Any())
					{
						//2. Procesar transacciones
						IDictionary<string, BankTransactionSummary> finalList = processor.Process(totalTransactions, ref rejectedTransactions);
						stopwatch.Stop();
						Console.WriteLine($"Procesado en: {stopwatch.ElapsedMilliseconds} ms");
						foreach (var finalTransaction in finalList)
						{
							//3. Generar reporte
							Console.WriteLine(finalTransaction.Key);
							if (finalTransaction.Value.DepositCount > 0)
							{
								Console.WriteLine("Depósitos: " + finalTransaction.Value.DepositCount + ", Total: " + finalTransaction.Value.DepositTotal);
							}
							if (finalTransaction.Value.WithdrawalCount > 0)
							{
								Console.WriteLine("Retiros: " + finalTransaction.Value.WithdrawalCount + ", Total: " + finalTransaction.Value.WithdrawalTotal);
							}
							Console.WriteLine("-------");
						}
						Console.WriteLine("Total transacciones rechazadas: " + rejectedTransactions.Count);
					}
					else
					{
						Console.WriteLine("No existen transacciones.");
					}
					Console.ReadLine();
				}
				else
				{
					Console.WriteLine("La ruta no existe.");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}

		}
	}
}
