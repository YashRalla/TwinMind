using Microsoft.AspNetCore.Mvc;
using CoreEngine.Repositories;
using CoreEngine.Models;//Adding this as the DTO involves files in Models.
using System.Threading.Tasks;
using Mapster;

namespace CoreEngine.Controllers;

[ApiController]
[Route("[controller]")]
public class AssetsController : ControllerBase
{
	private readonly IAssetRepository _assetRepo;
	
	public AssetsController(IAssetRepository assetRepo)
	{
		_assetRepo = assetRepo;
	}

	[HttpGet(Name="GetAssets")]

	public async Task<ActionResult<IEnumerable<AssetComponentResponse>>> Get()
	{
		var assets = await _assetRepo.AllAssets();
		var response = assets.Adapt<IEnumerable<AssetComponentResponse>>();
		return Ok(response);
	}

	[HttpGet("{id}")]

	public async Task<ActionResult<AssetComponentResponse>> GetAsset(string id)//As part of DTO, updated AssetComponent to AssetComponentResponse
	{
		var asset = await _assetRepo.GetAsset(id);
		if (asset == null)
		{
			return NotFound();
		}
		
		/*AssetComponentResponse response = new AssetComponentResponse
		{
			Id = asset.Id,
			Tag = asset.Tag,
			Name = asset.Name,
			Status = asset.Status,
			LastInspectTime = asset.LastInspectTime,
		};*///Only adding this block to show what I would probably do manually, but no need for all of this as I have installed the Mapster NuGet pkg.

		var response = asset.Adapt<AssetComponentResponse>();//This is the Mapster line, replaces the need for the above commented block of code.

		return Ok(response);//Can also do return response;
	}

	[HttpPost]

	public async Task<ActionResult<AssetComponentResponse>> Create(CreateAssetRequest request)
	{
		var asset = request.Adapt<AssetComponent>();
		await _assetRepo.AddAsset(asset);
		var response = asset.Adapt<AssetComponentResponse>();
		return CreatedAtAction(nameof(GetAsset), 
				new { id = response.Id }, response);
	}

	[HttpPut("{id}")]

	public async Task<ActionResult<AssetComponentResponse>> Update(string id, CreateAssetRequest request)
	{
		if (id != request.Id)
			return BadRequest();

		var existingAsset = await _assetRepo.GetAsset(id);
		if (existingAsset is null)
			return NotFound();
		
		request.Adapt(existingAsset);
		await _assetRepo.UpdateAsset(existingAsset);

		return NoContent();
	}

	[HttpDelete("{id}")]

	public async Task<IActionResult> Delete(string id)// No need for DTO for this one
	{
		var asset = await _assetRepo.GetAsset(id);

		if (asset is null)
			return NotFound();

		await _assetRepo.DeleteAsset(asset);

		return NoContent();
	}
}
