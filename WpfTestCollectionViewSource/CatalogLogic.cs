using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Xml.Serialization;
using WpfTestCollectionViewSource.Properties;

namespace WpfTestCollectionViewSource
{
    public class CatalogLogic
    {
        public Catalog DownloadGatalog()
        {
            var request = (HttpWebRequest)WebRequest.Create(
                Settings.Default.CatalogUrl +
                Settings.Default.CatalogFile);
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var stream = response.GetResponseStream())
            {
                var serializer = new XmlSerializer(typeof(Catalog));
                var catalog = (Catalog)serializer.Deserialize(stream);
                return catalog;
            }
        }

        private static Catalog AppendChecksum(Catalog catalog)
        {
            catalog.Checksum = Settings.Default.DefChecksum;
            using (var ms = new MemoryStream())
            {
                var serialize = new XmlSerializer(typeof(Catalog));
                serialize.Serialize(ms, catalog);
                ms.Seek(0, 0);
                var checksum = CalcChecksum(ms);
                catalog.Checksum = checksum;
            }
            return catalog;
        }

        private static Stream SerializeCatalog(Catalog catalog)
        {
            var ms = new MemoryStream();
            var serialize = new XmlSerializer(typeof(Catalog));
            serialize.Serialize(ms, catalog);
            ms.Seek(0, 0);
            return ms;
        }

        private static void PutStreamToFtp(Stream stream)
        {
            var request = (FtpWebRequest)WebRequest.Create($"{Settings.Default.FtpHost}/{Settings.Default.CatalogFile}");
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(Settings.Default.FtpUser, Settings.Default.FtpPassword);

            request.UseBinary = true;

            var requestStream = request.GetRequestStream();
            stream.CopyTo(requestStream);
            requestStream.Close();

            var response = (FtpWebResponse)request.GetResponse();
            response.Close();
        }

        public void UploadCatalog(Catalog catalog)
        {
            var catalogWithChecksum = AppendChecksum(catalog);
            var ms = SerializeCatalog(catalogWithChecksum);
            PutStreamToFtp(ms);
        }

        private static string CalcChecksum(MemoryStream stream)
        {
            var md5 = MD5.Create();
            var inputBytes = stream.ToArray();
            var hash = md5.ComputeHash(inputBytes);
            return string.Join("", hash.Select(r => r.ToString("X2")));
        }
    }
}
