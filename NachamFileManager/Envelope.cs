using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "envelope")]
	public class Envelope
	{
		[XmlElement(ElementName = "version")]
		public string Version { get; set; }
		[XmlElement(ElementName = "identifier")]
		public string Identifier { get; set; }
		[XmlElement(ElementName = "timestamp")]
		public string Timestamp { get; set; }
		[XmlElement(ElementName = "recipientInfo")]
		public RecipientInfo RecipientInfo { get; set; }
		[XmlElement(ElementName = "encryptedContentInfo")]
		public EncryptedContentInfo EncryptedContentInfo { get; set; }
	}


}
