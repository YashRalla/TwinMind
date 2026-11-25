using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoreEngine;

namespace CoreEngine.Repositories;

public interface IAssetRepository
{
	Task<List<AssetComponent>> AllAssets();
	Task<AssetComponent?> GetAsset(string ID);
	Task<List<DocumentHotspot>> AllHotspots();
	Task AddAsset(AssetComponent Asset);
	Task UpdateAsset(AssetComponent Asset);
	Task DeleteAsset(AssetComponent Asset);
}
