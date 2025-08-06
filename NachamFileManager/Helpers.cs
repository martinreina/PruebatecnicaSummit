using Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace DANN.ACH.Common
{
	public static class Helpers
	{

		public static Int32 GetCheckDigit(Int32 code)
		{
			Int32[] control = { 7, 3, 1, 7, 3, 1, 7, 3 };
			Char[] digits = code.ToString().ToCharArray();
			Int32 addition = 0;
			Int32 index = 0;
			for (Int32 i = digits.Length - 1; i >= 0; i--)
			{
				Int32 multiplication = Int32.Parse(digits[i].ToString()) * control[index];
				addition += multiplication;
				index++;
			}

			Int32 module = addition % 10;

			if (module != 0)
			{
				return 10 - module;
			}
			return module;
		}

		public static Char GetIdentifier(Int16 identifier)
		{
			if (identifier <= 26)
			{
				identifier = (Int16)(identifier + 64);
			}
			else
			{
				identifier = (Int16)(identifier + 21);
			}

			return (Char)identifier;
		}

		/// <summary>
		/// Zips a string into a zipped byte array.
		/// </summary>
		/// <param name="textToZip">The text to be zipped.</param>
		/// <returns>byte[] representing a zipped stream</returns>
		public static Byte[] Zip(String textToZip, String entryName)
		{
			Encoding encoding = Encoding.GetEncoding(Constants.EncodingISO88591);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
				{
					ZipArchiveEntry demoFile = zipArchive.CreateEntry(entryName);

					using (Stream entryStream = demoFile.Open())
					{
						using (StreamWriter streamWriter = new StreamWriter(entryStream, encoding))
						{
							streamWriter.Write(textToZip);
						}
					}
				}

				return memoryStream.ToArray();
			}
		}

		/// <summary>
		/// Unzip a zipped byte array into a string.
		/// </summary>
		/// <param name="zippedBuffer">The byte array to be unzipped</param>
		/// <returns>string representing the original stream</returns>
		public static String Unzip(Byte[] zippedBuffer)
		{
			using (MemoryStream zippedStream = new MemoryStream(zippedBuffer))
			{
				using (ZipArchive archive = new ZipArchive(zippedStream))
				{
					ZipArchiveEntry entry = archive.Entries.FirstOrDefault();

					if (entry != null)
					{
						using (Stream unzippedEntryStream = entry.Open())
						{
							using (MemoryStream ms = new MemoryStream())
							{
								unzippedEntryStream.CopyTo(ms);
								Byte[] unzippedArray = ms.ToArray();
								System.Text.Encoding encoding = System.Text.Encoding.GetEncoding(Constants.EncodingISO88591);
								return encoding.GetString(unzippedArray);
							}
						}
					}

					return null;
				}
			}
		}

		/// <summary>
		/// Método encargado de obtener el código de verificación 
		/// de un número de identificación dado
		/// </summary>
		/// <param name="documentNumber">Número de identificación / NIT</param>
		/// <returns>Retorna el código de verificación</returns>
		public static Int32 GetVerificationCode(String documentNumber)
		{
			Int32 charactersNumber = documentNumber.Length;
			Int32[] arrNumbers = new int[16];
			Int32 divider = 0;
			Int32 x = 0;
			Int32 y = 0;

			arrNumbers[1] = 3;
			arrNumbers[2] = 7;
			arrNumbers[3] = 13;
			arrNumbers[4] = 17;
			arrNumbers[5] = 19;
			arrNumbers[6] = 23;
			arrNumbers[7] = 29;
			arrNumbers[8] = 37;
			arrNumbers[9] = 41;
			arrNumbers[10] = 43;
			arrNumbers[11] = 47;
			arrNumbers[12] = 53;
			arrNumbers[13] = 59;
			arrNumbers[14] = 67;
			arrNumbers[15] = 71;
			for (var i = 0; i < charactersNumber; i++)
			{
				y = Int32.Parse(documentNumber.Substring(i, 1));

				x += y * arrNumbers[charactersNumber - i];
			}
			y = x % 11;
			if (y > 1)
			{
				divider = 11 - y;
			}
			else
			{
				divider = y;
			}
			return divider;
		}

		/// <summary>
		/// Método encargado de validar y eliminar los caracteres no validos 
		/// para la generación del archivo NACHAM.
		/// </summary>
		/// <param name="textReplace">Texto a validar</param>
		/// <returns>Texto validado</returns>
		public static String ValidateCharactersNACHAM(String textReplace)
		{
			String[] vowels = { "a", "e", "i", "o", "u" };
			String[] accents = { "á", "é", "í", "ó", "ú" };

			//Quitar Acentos
			for (Int32 pos = 0; pos < accents.Length; pos++)
			{
				textReplace = textReplace.Replace(accents[pos], vowels[pos]); //Minúscula
				textReplace = textReplace.Replace(accents[pos].ToUpper(), vowels[pos].ToUpper()); //Mayúscula
			}

			//Validar Caracteres
			for (Int32 k = 0; k < textReplace.Length; k++)
			{
				String character = textReplace.Substring(k, 1);
				if (!Constants.CharactersNACHAM.Contains(character.ToLower()))
				{
					textReplace = textReplace.Replace(character, ""); //Se elimina caracter no valido
				}
			}

			return textReplace;
		}
	}
}
