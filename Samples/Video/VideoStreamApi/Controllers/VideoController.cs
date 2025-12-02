using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;

namespace VideoStreamApi.Controllers;

[ApiController]
[Route("video")]
public class VideoController : ControllerBase
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public VideoController(IConfiguration config)
    {
        _blobServiceClient = new BlobServiceClient(config["AzureStorage:ConnectionString"]);
        _containerName = config["AzureStorage:ContainerName"];
    }

    [HttpGet("{fileName}")]
    public async Task<IActionResult> StreamVideo(string fileName)
    {
        var container = _blobServiceClient.GetBlobContainerClient(_containerName);
        var blob = container.GetBlobClient(fileName);

        if (!await blob.ExistsAsync())
            return NotFound("Vídeo não encontrado.");

        var blobProps = await blob.GetPropertiesAsync();
        var totalLength = blobProps.Value.ContentLength;

        Request.Headers.TryGetValue("Range", out var rangeHeader);

        long start = 0;
        long end = totalLength - 1;

        if (!string.IsNullOrEmpty(rangeHeader))
        {
            var range = rangeHeader.ToString().Replace("bytes=", "").Split('-');
            start = long.Parse(range[0]);
            if (range.Length > 1 && !string.IsNullOrEmpty(range[1]))
                end = long.Parse(range[1]);
        }

        var length = end - start + 1;

        var stream = await blob.OpenReadAsync(new Azure.Storage.Blobs.Models.BlobOpenReadOptions(false)
        {
            Position = start
        });

        Response.Headers.Add("Accept-Ranges", "bytes");
        Response.Headers.Add("Content-Length", length.ToString());
        Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{totalLength}");

        return File(stream, "video/mp4", enableRangeProcessing: true);
    }
}
