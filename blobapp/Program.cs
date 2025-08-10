using Azure.Storage.Blobs;

string connectionString = "<your_connection_string>";

BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);

string containerName="scripts";
string fileName="01.sql";
string path=@"C:\tmp8\01.sql";

// Getting a handle to the container
BlobContainerClient blobContainerClient=blobServiceClient.GetBlobContainerClient(containerName);

BlobClient blobClient=blobContainerClient.GetBlobClient(fileName);
await blobClient.UploadAsync(path);

Console.WriteLine("Uploaded Blob to container");