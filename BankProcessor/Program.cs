using BankProcessor.Models;
using System.Diagnostics;

namespace BankProcessor
{
	internal class Program
	{
		protected static void Main(String[] args)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			String path = @"C:\Proyectos\Otros\TestSummitCreator\Files";
			Console.WriteLine("Implementar carga y procesamiento de archivos");
			//0. Inicializar componentes e implementaciones
			//1. Cargar archivos
			IEnumerable<Transaction> transactions = TransactionLoader.LoadFiles(path);
			//2. Procesar transacciones
			ITransactionValidator validator = new BasicTransactionValidator();
			TransactionProcessor transactionProcessor = new TransactionProcessor(validator);
			var (summary, rejected) = transactionProcessor.Process(transactions);
			stopwatch.Stop();
			//3. Generar reporte
			Console.WriteLine($"Procesado en: {stopwatch.ElapsedMilliseconds} ms");

			ISummaryTransactionExporter exporter = new ConsoleSummaryExporter();
			exporter.Export(summary, rejected);
		}
	}
}
