using Amazon.S3;
using Amazon.S3.Model;
using System.Net;

namespace MvcCoreAwsS3.Services
{
    public class ServiceStorageS3
    {
        private string BuketName;
        public IAmazonS3 clientS3;
        public ServiceStorageS3(IConfiguration configuration, IAmazonS3 clientS3)
        {
            this.BuketName = configuration.GetValue<string>
                ("AWS:BucketName");
            this.clientS3 = clientS3;
        }
        //METODO PARA RECUPERAR TODOS LOS FICHEROS
        //DEBEMOS INDICAR LA VERSION QUE TENGAMOS
        public async Task<List<string>> GetFilesAsync()
        {
            ListVersionsResponse response = await this.clientS3.ListVersionsAsync(this.BuketName);
            if (response.Versions == null)
            {
                return null;
            }
            //EXTRAEMOS LAS KEYS (FILENAME), POR DEFECTO NOS DEVUELVE LA ULTIMA VERSION
            List<string> ficheros = response.Versions.Select(x => x.Key).ToList();
            return ficheros;
        }
        //METODO PARA SUBIR FICHEROS
        public async Task<int> UploadFileAsync(string name, Stream stream)
        {
            PutObjectRequest request = new PutObjectRequest()
            {
                BucketName = this.BuketName,
                Key = name,
                InputStream = stream
            };
            PutObjectResponse response =
                await this.clientS3.PutObjectAsync(request);
            if (response.HttpStatusCode == HttpStatusCode.OK)
            {
                //Aqui hariamos lo que fuera
            }
            return (int)response.HttpStatusCode;
        }
        public async Task DeleteFileAsync(string fileName)
        {
            DeleteObjectResponse response = await this.clientS3.DeleteObjectAsync(this.BuketName, fileName);
        }

        public async Task<Stream> GetPrivateFileAsync(string fileName)
        {
            GetObjectResponse response = await this.clientS3.GetObjectAsync(this.BuketName, fileName);
            return response.ResponseStream;
        }
    }
}
