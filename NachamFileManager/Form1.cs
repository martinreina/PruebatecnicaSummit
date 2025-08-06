using CryptoACHFile;
using DANN.ACH.Common;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace NachamFileManager
{
	public partial class Form1 : Form
	{
		Byte[] fileNacham;

		public Form1()
		{
			InitializeComponent();
		}


		/// <summary>
		/// Permite cargar un archivo para ser cifrado o descifrado
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void uploadBtn_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				String fileName = openFileDialog.FileName;
				txtPath.Text = fileName;
				fileNacham = File.ReadAllBytes(fileName);

			}
		}

		/// <summary>
		/// Permite cifrar un archivo de texto
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void encryptBtn_Click(object sender, EventArgs e)
		{
			AchCryptoService.Log = new StringBuilder();
			txtLog.Text = "";
			///Obtener contenido de los certificados
			String dannPublicEncodedKey = txtpublic.Text;
			String dannPrivateEncodedKey = txtPrivate.Text;
			String achPublicEncodedKey = txtAchPublic.Text;
			try
			{
				if (fileNacham != null)
				{
					if (!String.IsNullOrEmpty(txtFileName.Text))
					{
						Encoding encoding = Encoding.GetEncoding("ISO-8859-1");
						//Comprimir el archivo
						String fileText = encoding.GetString(fileNacham);
						fileNacham = Helpers.Zip(fileText, txtFileName.Text);
						//Cifrar el contenido del archivo
						String encryptedFile = AchCryptoService.Encrypt(fileNacham,
							achPublicEncodedKey, dannPublicEncodedKey, dannPrivateEncodedKey);
						if (!String.IsNullOrEmpty(encryptedFile))
						{
							using (var sfd = new SaveFileDialog())
							{
								sfd.FileName = txtFileName.Text + ".env";
								sfd.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
								sfd.FilterIndex = 2;

								if (sfd.ShowDialog() == DialogResult.OK)
								{
									File.WriteAllText(sfd.FileName, encryptedFile);
								}
							}
						}
					}
					else
					{
						AchCryptoService.Log.AppendLine("No se ha ingresado un nombre para el archivo");
					}
				}
				else
				{
					AchCryptoService.Log.AppendLine("No se ha seleccionado un archivo para descifrar");
				}
				txtLog.Text = AchCryptoService.Log.ToString();
			}
			catch (Exception ex)
			{
				AchCryptoService.Log.AppendLine(ex.ToString());
				txtLog.Text = AchCryptoService.Log.ToString();
				//textBox4.Text = ex.Message + "\r\n" + ex.StackTrace;
			}
		}

		private void decryptBtn_Click(object sender, EventArgs e)
		{
			AchCryptoService.Log = new StringBuilder();
			txtLog.Text = "";
			if (fileNacham != null)
			{
				FileInfo fi = new FileInfo(txtPath.Text);
				if (fi.Extension == ".env")
				{
					//this.File.CopyTo(ms);
					//Byte[] encryptedBuffer = ms.ToArray();
					String dannPrivateEncodedKey = txtPrivate.Text;
					try
					{
						String zipBase64DecryptedFile = AchCryptoService.Decrypt(fileNacham, dannPrivateEncodedKey);
						if (!String.IsNullOrEmpty(zipBase64DecryptedFile))
						{
							Byte[] zipDecryptedFile = Convert.FromBase64String(zipBase64DecryptedFile);

							String decryptedFileText = Helpers.Unzip(zipDecryptedFile);
							if (!String.IsNullOrEmpty(decryptedFileText))
							{
								using (var sfd = new SaveFileDialog())
								{

									sfd.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
									sfd.FilterIndex = 2;

									if (sfd.ShowDialog() == DialogResult.OK)
									{
										File.WriteAllText(sfd.FileName, decryptedFileText);
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						AchCryptoService.Log.AppendLine(ex.ToString());

						//textBox4.Text = ex.Message + "\r\n" + ex.StackTrace;
					}
				}
				else
				{
					AchCryptoService.Log.AppendLine("El archivo no contiene una extensión *.env");
				}
			}
			else
			{
				AchCryptoService.Log.AppendLine("No se ha seleccionado un archivo para cifrar");
			}
			txtLog.Text = AchCryptoService.Log.ToString();
		}

		private void validateBtn_Click(object sender, EventArgs e)
		{
			AchCryptoService.Log = new StringBuilder();
			txtLog.Text = "";
			ValidateCertificates();
		}

		private Boolean ValidateCertificates()
		{
			Boolean isValid = true;
			String dannPublicEncodedKey = txtpublic.Text;
			String dannPrivateEncodedKey = txtPrivate.Text;
			String achPublicEncodedKey = txtAchPublic.Text;

			try
			{
				byte[] privateKeyRaw = Convert.FromBase64String(dannPrivateEncodedKey);
				RSACryptoServiceProvider providerPrivate = new RSACryptoServiceProvider();
				providerPrivate.ImportPkcs8PrivateKey(new ReadOnlySpan<byte>(privateKeyRaw), out _);
			}
			catch (Exception)
			{
				AchCryptoService.Log.AppendLine("No se logró cargar el contenido de la llave privada del banco, valide que sea el correcto");
			}
			X509Certificate2 achCert = null;
			X509Certificate2 dannCert = null;
			try
			{
				achCert = new X509Certificate2(Convert.FromBase64String(achPublicEncodedKey));
				if (!AchCryptoService.ValidateCertificate(achCert))
				{
					AchCryptoService.Log.AppendLine("El certificado público de ACH se encuentra vencido");
				}
			}
			catch (Exception)
			{
				AchCryptoService.Log.AppendLine("No se logró cargar el contenido del certificado público de ACH, valide que sea el correcto");
			}

			try
			{
				dannCert = new X509Certificate2(Convert.FromBase64String(dannPublicEncodedKey));
				if (!AchCryptoService.ValidateCertificate(dannCert))
				{
					AchCryptoService.Log.AppendLine("El certificado público del banco se encuentra vencido");
				}
			}
			catch (Exception)
			{
				AchCryptoService.Log.AppendLine("No se logró cargar el contenido del certificado público del banco, valide que sea el correcto");
			}



			//X509Certificate2 ca = new X509Certificate2(dannPrivateEncodedKey);
			txtLog.Text = AchCryptoService.Log.ToString();
			return isValid;
		}
	}
}
