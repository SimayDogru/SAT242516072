using ApiServices;
using FileStorage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;
[Authorize]
[ApiController, Route("api/files")]
public sealed class FilesController(FileUploadStore store, Authorization.OperationAuthorization authorization) : ControllerBase
{
    [HttpPost, RequestSizeLimit(FileUploadStore.MaxBytes + 65536)]
    public async Task<ActionResult<UploadedFile>> Upload(IFormFile file, CancellationToken token)
    {
        try
        {
            await authorization.RequireAdministratorAsync();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }

        if (file.Length is <= 0 or > FileUploadStore.MaxBytes)
            return BadRequest(new ApiResult("Dosya boyutu uygun değil."));
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(await store.SaveAsync(stream, file.FileName, token));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResult(ex.Message));
        }
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResult>> Delete(string url)
    {
        try
        {
            await authorization.RequireAdministratorAsync();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }

        try
        {
            store.Delete(url);
            return Ok(new ApiResult("Dosya silindi."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResult(ex.Message));
        }
    }
}
