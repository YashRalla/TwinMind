using Microsoft.AspNetCore.Mvc;
using CoreEngine.Repositories;
using System.Threading.Tasks;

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

	public async Task<IEnumerable<AssetComponent>> Get() => await _assetRepo.AllAssets();

	[HttpGet("{id}")]

	public async Task<ActionResult<AssetComponent>> GetAsset(string id)
	{
		var asset = await _assetRepo.GetAsset(id);
		if (asset == null)
		{
			return NotFound();
		}
		return asset;
	}

	[HttpPost]

	public async Task<IActionResult> Create(AssetComponent asset)
	{
		await _assetRepo.AddAsset(asset);
		return CreatedAtAction(nameof(GetAsset), 
				new { id = asset.Id }, asset);
	}

	[HttpPut("{id}")]

	public async Task<IActionResult> Update(string id, AssetComponent asset)
	{
		if (id != asset.Id)
			return BadRequest();

		var existingAsset = await _assetRepo.GetAsset(id);
		if (existingAsset is null)
			return NotFound();

		await _assetRepo.UpdateAsset(asset);

		return NoContent();
	}

	[HttpDelete("{id}")]

	public async Task<IActionResult> Delete(string id)
	{
		var asset = await _assetRepo.GetAsset(id);

		if (asset is null)
			return NotFound();

		await _assetRepo.DeleteAsset(asset);

		return NoContent();
	}
}
