using System;
using System.Collections.Generic;

namespace CoreEngine.Models;

public class AssetComponentResponse
{//This is a RESPONSE because data comes FROM the API
        public string Id {get; set;} = "0";
        public string Tag {get; set;} = string.Empty;//to avoid CS8618 error
        public string Name {get; set;} = string.Empty;
        public string Status {get; set;} = string.Empty;
        public DateTime LastInspectTime {get; set;}
}//Removed Parent, Parent ID, Children and DocumentHotspots fields as I felt they may not be necessary.
