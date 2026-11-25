using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using CoreEngine.Controllers;
using CoreEngine.Repositories;
using System.Threading.Tasks;

namespace CoreEngine.Tests;

public class AssetsControllerTests
{
    [Fact] // This attribute marks this method as a test.
    public async Task TestWrongID()
    {
	var mockRepo = new Mock<IAssetRepository>();
	var controller = new AssetsController(mockRepo.Object);
	string ID = "999";

	var result = await controller.GetAsset(ID);
	Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task TestExistingID()
    {
	string ID = "1";
	var asset = new AssetComponent
	{
		Id = ID,
		Name = "Test Asset",
		Tag = "TAG_1",
		Status = "Active"
	};
	var mockRepo = new Mock<IAssetRepository>();
	//'repo' is a temporary name for this repository instance.
	//in C#, whenever '=>' is used, whatever is to the left of this is [cont'd]
	//a temporary placeholder name used just for that single line.
	mockRepo.Setup(repo => repo.GetAsset(ID)).ReturnsAsync(asset);
	var controller = new AssetsController(mockRepo.Object);

	var result = await controller.GetAsset(ID);
	Assert.NotNull(result.Value);
	Assert.Equal(ID, result.Value.Id);
    }

    [Fact]
    public async Task CreateNewAsset()
    {
	var asset = new AssetComponent
	{
		Id = "1",
		Name = "Test Asset",
		Tag = "Tag_1",
		Status = "Active"
	};
	var mockRepo = new Mock<IAssetRepository>();
	var controller = new AssetsController(mockRepo.Object);

	var result = await controller.Create(asset);
	Assert.IsType<CreatedAtActionResult>(result);
    }

    [Fact]
    public async Task WrongAssetUpdate()
    {
	string urlID = "1";
	string ID = "2";
	var asset = new AssetComponent
	{
		Id = ID,
		Name = "Test Asset Plus",
		Tag = "Tag_1-1",
		Status = "Active"
	};
	var mockRepo = new Mock<IAssetRepository>();
	var controller = new AssetsController(mockRepo.Object);

	var result = await controller.Update(urlID, asset);
	Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task GhostAssetUpdate()
    {
	string urlID = "1";
	string ID = "1";
	var asset = new AssetComponent
	{
		Id = ID,
		Name = "Test Asset Plus",
		Tag = "Tag_1-1",
		Status = "Active"
	};
	var mockRepo = new Mock<IAssetRepository>();
	//Not writing the below line as I believe it has the same effect as not writing it at all
	//mockRepo.Setup(repo => repo.GetAsset(ID)).Returns(null);

	var controller = new AssetsController(mockRepo.Object);

        var result = await controller.Update(urlID, asset);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AssetUpdate()
    {
	string urlID = "1";
	string ID = "1";
	var asset = new AssetComponent
        {
                Id = ID,
                Name = "Test Asset",
                Tag = "Tag_1",
                Status = "Active"
        };
        var mockRepo = new Mock<IAssetRepository>();
	mockRepo.Setup(repo => repo.GetAsset(ID)).ReturnsAsync(asset);
        var controller = new AssetsController(mockRepo.Object);

	var updatedAsset = new AssetComponent
	{
		Id = ID,
		Name = "Test Asset Plus",
		Tag = "Tag_1-1",
		Status = "Active"
	};

	var result = await controller.Update(ID, updatedAsset);
	Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteGhostAsset()
    {
	string ID = "1";

	var mockRepo = new Mock<IAssetRepository>();

	//Not writing the below line as I believe it has the same effect as not writing it at all
        //mockRepo.Setup(repo => repo.GetAsset(ID)).Returns(null);
	var controller = new AssetsController(mockRepo.Object);

	var result = await controller.Delete(ID);
	Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteAsset()
    {
	string urlID = "1";
        string ID = "1";
        var asset = new AssetComponent
        {
                Id = ID,
                Name = "Test Asset",
                Tag = "Tag_1",
                Status = "Active"
        };
        var mockRepo = new Mock<IAssetRepository>();
        mockRepo.Setup(repo => repo.GetAsset(ID)).ReturnsAsync(asset);
        var controller = new AssetsController(mockRepo.Object);

	var result = await controller.Delete(ID);
	Assert.IsType<NoContentResult>(result);
    }
}
