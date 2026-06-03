using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.EntityFrameworkCore;
using MvcAWSZapatillasAlonso.Data;
using MvcAWSZapatillasAlonso.Models;
using System.Configuration;
using System.Net;

namespace MvcAWSZapatillasAlonso.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;
        private string BucketName;
        private IAmazonS3 clienteS3;

        public RepositoryZapatillas( ZapatillasContext context, IConfiguration configuration, IAmazonS3 clienteS3 )
        {
            this.context = context;
            this.BucketName = configuration.GetValue<string>("AWS:BucketName");
            this.clienteS3 = clienteS3;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task InsertZapatillasAsync( int id, string nombre, string descripcion, string imagen )
        {
            Zapatilla zapa = new Zapatilla()
            {
                IdProducto = id,
                Nombre = nombre,
                Descripcion = descripcion,
                Imagen = imagen
            };
            await this.context.Zapatillas.AddAsync(zapa);
            await this.context.SaveChangesAsync();
        }

        //Metodo para subir ficheros.
        public async Task<int> UploadFileAsync( string fileName, Stream stream )
        {
            PutObjectRequest request = new PutObjectRequest
            {
                Key = fileName,
                BucketName = this.BucketName,
                InputStream = stream
            };

            PutObjectResponse response = await this.clienteS3.PutObjectAsync(request);

            if ( response.HttpStatusCode == HttpStatusCode.OK )
            {
                //Aqui hariamos lo que fuera...
            }
            int code = (int)response.HttpStatusCode;
            return code;
        }
    }
}
