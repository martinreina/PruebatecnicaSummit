using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "certificateInfo")]
	public class CertificateInfo
	{
		[XmlElement(ElementName = "issuer")]
		public string Issuer { get; set; }
		[XmlElement(ElementName = "serial")]
		public string Serial { get; set; }
	}


}
