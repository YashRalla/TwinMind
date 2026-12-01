namespace CoreEngine.Models;

public class CreateAssetRequest
{//This is a REQUEST because we send data TO the API
	public string Id {get; set;} = string.Empty;
	public string Tag {get; set;} = string.Empty;
	public string Name {get; set;} = string.Empty;
	public string Status {get; set;} = string.Empty;
	public DateTime LastInspectTime {get; set;}
}
