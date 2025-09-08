using Microsoft.AspNetCore.Mvc;
namespace ShopForHome.Api.DTOs;

public class BulkUploadRequest
{
    [FromForm] 
    public required IFormFile File { get; set; }
}
