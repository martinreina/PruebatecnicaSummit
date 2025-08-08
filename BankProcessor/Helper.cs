using System.Text;

namespace BankProcessor
{
	/// <summary>
	/// Clase de ayuda
	/// </summary>
	public static class Helper
	{
		/// <summary>
		/// Permite convertir un Stream a String
		/// </summary>
		/// <param name="stream"></param>
		/// <returns></returns>
		public static String StreamToString(Stream stream)
		{
			stream.Position = 0;

			using (StreamReader reader = new(stream, Encoding.UTF8))
			{
				return reader.ReadToEnd();
			}
		}
	}
}
