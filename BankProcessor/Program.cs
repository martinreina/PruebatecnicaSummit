using System.Diagnostics;

namespace BankProcessor
{
   internal class Program
   {
      static void Main(string[] args)
      {
         if (args.Length == 0)
         {
            Console.WriteLine("No se proporcionó una ruta de archivos.");
            return;
         }
			var stopwatch = Stopwatch.StartNew();
			Console.WriteLine("Implementar carga y procesamiento de archivos");
         //0. Inicializar componentes e implementaciones
         CsvTransactionParser csvParser = new CsvTransactionParser();
         JsonTransactionParser jsonParser = new JsonTransactionParser();
         TransactionLoader Loader = new TransactionLoader(args[0]);
         TransactionProcessor Processor = new TransactionProcessor();

         Loader.setAllowedExtensions(new String[] { "csv", "json" });
         Loader.setAllowedBanks(new String[] { "Bancolombia", "Nu", "Iris", "BancoAgrario", "Colpatria", "Santander" });
         Loader.setFilesParser(new ITransactionParser[] { csvParser, jsonParser });

         //1. Cargar archivos
         Loader.loadTransactions();

         //2. Procesar transacciones
         Banks.Data = Processor.Process(Loader.Transactions);
			stopwatch.Stop();
			Console.WriteLine($"Procesado en: {stopwatch.ElapsedMilliseconds} ms");
			Console.WriteLine("\n-----------------REPORTS------------------");
         //3. Generar reporte
         Banks.showReport();
      }
   }
}
