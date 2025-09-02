using System;

namespace Assets.Models
{
    public class Asset
    {
        public string AssetName { get; set; }
        public AssetType Type { get; set; }
        public DateTime AcquisitionDate { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal OriginalValue { get; set; }
        public decimal PremaritalValue { get; set; }
        public decimal PremaritalContribution { get; set; }
        public bool IsPremarital { get; set; }
        public string Owner { get; set; }
        public string Notes { get; set; }
        
        public decimal MaritalValue => CurrentValue - PremaritalValue - PremaritalContribution;
        public decimal MaritalPercentage => CurrentValue > 0 ? (MaritalValue / CurrentValue) * 100 : 0;
        public decimal PremaritalPercentage => CurrentValue > 0 ? ((PremaritalValue + PremaritalContribution) / CurrentValue) * 100 : 0;
    }

    public enum AssetType
    {
        RealEstate,
        RetirementAccount401k,
        RetirementAccountIRA,
        BankAccount,
        Investment,
        Vehicle,
        PersonalProperty,
        Business,
        Other
    }

    public class MarriageInfo
    {
        public DateTime MarriageDate { get; set; }
        public DateTime? SeparationDate { get; set; }
        public int YearsMarried => SeparationDate.HasValue 
            ? (int)((SeparationDate.Value - MarriageDate).TotalDays / 365.25)
            : (int)((DateTime.Now - MarriageDate).TotalDays / 365.25);
    }

    public class AssetDistribution
    {
        public Asset Asset { get; set; }
        public decimal HusbandShare { get; set; }
        public decimal WifeShare { get; set; }
        public decimal HusbandPremarital { get; set; }
        public decimal WifePremarital { get; set; }
        public decimal MaritalPortion { get; set; }
        
        public string DistributionNotes { get; set; }
    }
}