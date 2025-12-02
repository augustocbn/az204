const { BlobServiceClient } = require("@azure/storage-blob");

const connectionString = "DefaultEndpointsProtocol=https;AccountName=stgaccountdev001;AccountKey=n3MkLy3IH/VVd5r4xKSJVjfI7MCSl2e0CDok+eF0TAuyXG/L2khTpV5DfWHZZy001+sCSX7N+dCF+AStFqXSug==;EndpointSuffix=core.windows.net";
const containerName = "placas";
const blobName = "placa1.jpg";

async function main(){
    const serviceClient = BlobServiceClient.fromConnectionString(connectionString);
    const containerClient = serviceClient.getContainerClient(containerName);
    const blobClient = containerClient.getBlobClient(blobName);

    const properties = await blobClient.getProperties();
    console.log(properties.metadata);
    console.log("Tamanho ", properties.contentLength);
    console.log("Ultima modificacao", properties.lastModified);
    console.log("Estado", properties.estado);
    console.log(blobClient.name);

    //const meta = properties.metadata;
    //meta.veiculoId = "0001";
    //await blobClient.setMetadata(meta);
}

main().catch(console.error);