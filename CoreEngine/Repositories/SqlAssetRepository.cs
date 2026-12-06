using CoreEngine.Data;
using CoreEngine; // Adjusts to find AssetComponent and DocumentHotspot in the root namespace
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CoreEngine.Repositories;

public class SqlAssetRepository : IAssetRepository
{
    private readonly CoreEngineContext _context;

    public SqlAssetRepository(CoreEngineContext context)
    {
        _context = context;
    }

    public async Task<List<AssetComponent>> AllAssets()
    {
        return await _context.AssetComponents.AsNoTracking().ToListAsync();
    }//Async method, so have to use await here. Can either use a separate variable for await, or can directly use await like this. 

    public async Task<AssetComponent?> GetAsset(string ID)
    {
        return await _context.AssetComponents.AsNoTracking()
		.FirstOrDefaultAsync(a => a.Id == ID);
    }//Changed Find to FindAsync, later replaced with FirstOrDefaultAsync

    public async Task<List<DocumentHotspot>> AllHotspots()
    {
        return await _context.DocumentHotspots.ToListAsync();
    }//Changing ToList to ToListAsync

    public async Task AddAsset(AssetComponent asset)
    {
        _context.AssetComponents.Add(asset);
        await _context.SaveChangesAsync();
    }//Task<void> isn't a thing so we just write Task

    public async Task UpdateAsset(AssetComponent asset)
    {
        var existingAsset = await _context.AssetComponents
		.FirstOrDefaultAsync(a => a.Id == asset.Id);
	if (existingAsset != null)
	{
            _context.Entry(existingAsset).CurrentValues.SetValues(asset);
	    await _context.SaveChangesAsync();
	}
    }

    public async Task DeleteAsset(AssetComponent asset)
    {
    	var trackedAsset = await _context.AssetComponents
		.FirstOrDefaultAsync(a => a.Id == asset.Id);

    	if (trackedAsset != null)
    	{
        	_context.AssetComponents.Remove(trackedAsset);
        	await _context.SaveChangesAsync();
    	}
    }
}
