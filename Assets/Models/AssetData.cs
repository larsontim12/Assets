using System;
using System.Collections.Generic;

namespace Assets.Models
{
    public class AssetData
    {
        public MarriageInfo MarriageInfo { get; set; }
        public List<Asset> Assets { get; set; }
        public DateTime LastModified { get; set; }
        
        public AssetData()
        {
            MarriageInfo = new MarriageInfo();
            Assets = new List<Asset>();
            LastModified = DateTime.Now;
        }
    }
}