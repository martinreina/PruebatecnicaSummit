using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
	public class TransactionLoader
	{
		//Agregar lógica para cargar archivos usando la interface ITransactionParser
		public Stream LoadStreamFile(String rutaArchivo)
		{
			FileStream fileStream = new FileStream(rutaArchivo, FileMode.Open);
			return fileStream;
		}
	}
}
