const { BlobServiceClient } = require("@azure/storage-blob");

const conn = "";
const containerName = "placas";
const blobName = "placa1.jpg";

async function main(){
    const serviceClient = BlobServiceClient.fromConnectionString(conn);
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