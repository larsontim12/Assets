using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Wisej.Web;
using Assets.Models;
using Assets.Services;

namespace Assets
{
    public partial class Window1 : Form
    {
        private BindingList<Asset> assets;
        private BindingList<AssetDistribution> distributions;
        private MarriageInfo marriageInfo;
        private Asset currentEditingAsset;
        private DataManager dataManager;
        private bool isLoading = false;

        // Summary labels for totals
        private Label labelAssetSummary;
        private Label labelDistributionSummary;

        public Window1()
        {
            InitializeComponent();
            InitializeApplication();
            
            this.Text = $"Asset Distribution Calculator - Data saved to: {dataManager.GetDataFilePath()}";
        }

        private void InitializeApplication()
        {
            dataManager = new DataManager();
            assets = new BindingList<Asset>();
            distributions = new BindingList<AssetDistribution>();
            marriageInfo = new MarriageInfo();

            SetupAssetTypes();
            SetupEventHandlers();
            SetupDataGridViews();
            
            LoadData();
            
            assets.ListChanged += Assets_ListChanged;
        }

        private void SetupAssetTypes()
        {
            comboBoxAssetType.Items.Clear();
            foreach (AssetType type in Enum.GetValues(typeof(AssetType)))
            {
                comboBoxAssetType.Items.Add(type);
            }
        }

        private void SetupEventHandlers()
        {
            buttonAddAsset.Click += ButtonAddAsset_Click;
            buttonRemoveAsset.Click += ButtonRemoveAsset_Click;
            buttonCalculate.Click += ButtonCalculate_Click;
            buttonSaveAsset.Click += ButtonSaveAsset_Click;
            
            dateTimePickerMarriage.ValueChanged += DateTimePickerMarriage_ValueChanged;
            dateTimePickerSeparation.ValueChanged += DateTimePickerSeparation_ValueChanged;
            
            dataGridViewAssets.SelectionChanged += DataGridViewAssets_SelectionChanged;
            
            checkBoxIsPremarital.CheckedChanged += CheckBoxIsPremarital_CheckedChanged;
            
            numericUpDownCurrentValue.ValueChanged += AssetField_Changed;
            numericUpDownPremaritalValue.ValueChanged += AssetField_Changed;
            numericUpDownPremaritalContribution.ValueChanged += AssetField_Changed;
            textBoxAssetName.TextChanged += AssetField_Changed;
            comboBoxAssetType.SelectedIndexChanged += AssetField_Changed;
            comboBoxOwner.SelectedIndexChanged += AssetField_Changed;
            dateTimePickerAcquisition.ValueChanged += AssetField_Changed;
            textBoxNotes.TextChanged += AssetField_Changed;
        }

        private void SetupDataGridViews()
        {
            dataGridViewAssets.AutoGenerateColumns = false;
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AssetName",
                HeaderText = "Asset Name",
                DataPropertyName = "AssetName",
                Width = 200
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Type",
                HeaderText = "Type",
                DataPropertyName = "Type",
                Width = 150
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Owner",
                HeaderText = "Owner",
                DataPropertyName = "Owner",
                Width = 100
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CurrentValue",
                HeaderText = "Current Value",
                DataPropertyName = "CurrentValue",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PremaritalValue",
                HeaderText = "Premarital Value",
                DataPropertyName = "PremaritalValue",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PremaritalContribution",
                HeaderText = "Premarital Contribution",
                DataPropertyName = "PremaritalContribution",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewAssets.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaritalValue",
                HeaderText = "Marital Value",
                DataPropertyName = "MaritalValue",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            // Add summary label for Assets grid
            labelAssetSummary = new Label
            {
                Name = "labelAssetSummary",
                Text = "Totals: Current: $0.00 | Premarital: $0.00 | Premarital Contrib: $0.00 | Marital: $0.00",
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Size = new System.Drawing.Size(1000, 25),
                Location = new System.Drawing.Point(20, 355),
                Font = new System.Drawing.Font("default", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point),
                BackColor = System.Drawing.Color.LightGray
            };
            tabPageAssets.Controls.Add(labelAssetSummary);

            dataGridViewAssets.DataSource = assets;

            dataGridViewDistribution.AutoGenerateColumns = false;
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AssetName",
                HeaderText = "Asset Name",
                Width = 200
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AssetType",
                HeaderText = "Type",
                Width = 120
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CurrentValue",
                HeaderText = "Total Value",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaritalPortion",
                HeaderText = "Marital Portion",
                DataPropertyName = "MaritalPortion",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HusbandPremarital",
                HeaderText = "Husband Premarital",
                DataPropertyName = "HusbandPremarital",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "WifePremarital",
                HeaderText = "Wife Premarital",
                DataPropertyName = "WifePremarital",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HusbandShare",
                HeaderText = "Husband Total",
                DataPropertyName = "HusbandShare",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "WifeShare",
                HeaderText = "Wife Total",
                DataPropertyName = "WifeShare",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            
            dataGridViewDistribution.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText = "Notes",
                DataPropertyName = "DistributionNotes",
                Width = 200
            });
            
            // Add summary label for Distribution grid
            labelDistributionSummary = new Label
            {
                Name = "labelDistributionSummary",
                Text = "Totals: Current: $0.00 | Marital: $0.00 | H-Premarital: $0.00 | W-Premarital: $0.00 | H-Total: $0.00 | W-Total: $0.00",
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Size = new System.Drawing.Size(1150, 25),
                Location = new System.Drawing.Point(20, 575),
                Font = new System.Drawing.Font("default", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point),
                BackColor = System.Drawing.Color.LightGray
            };
            tabPageDistribution.Controls.Add(labelDistributionSummary);

            dataGridViewDistribution.CellFormatting += DataGridViewDistribution_CellFormatting;
        }

        private void LoadData()
        {
            isLoading = true;
            
            try
            {
                var data = dataManager.LoadData();
                
                if (data.MarriageInfo != null)
                {
                    marriageInfo = data.MarriageInfo;
                    dateTimePickerMarriage.Value = marriageInfo.MarriageDate != default ? marriageInfo.MarriageDate : DateTime.Now.AddYears(-14);
                    
                    if (marriageInfo.SeparationDate.HasValue)
                    {
                        dateTimePickerSeparation.Value = marriageInfo.SeparationDate.Value;
                        dateTimePickerSeparation.Checked = true;
                    }
                    else
                    {
                        dateTimePickerSeparation.Checked = false;
                    }
                    
                    UpdateYearsMarried();
                }
                else
                {
                    marriageInfo.MarriageDate = DateTime.Now.AddYears(-14);
                    dateTimePickerMarriage.Value = marriageInfo.MarriageDate;
                }
                
                if (data.Assets != null && data.Assets.Count > 0)
                {
                    assets.Clear();
                    foreach (var asset in data.Assets)
                    {
                        assets.Add(asset);
                    }
                }
                else
                {
                    AddSampleAssets();
                }
            }
            finally
            {
                isLoading = false;
                UpdateAssetTotals();
            }
        }

        private void SaveData()
        {
            if (isLoading) return;
            
            var data = new AssetData
            {
                MarriageInfo = marriageInfo,
                Assets = assets.ToList()
            };
            
            dataManager.SaveData(data);
        }

        private void Assets_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (!isLoading)
            {
                SaveData();
                UpdateAssetTotals();
            }
        }

        private void AddSampleAssets()
        {
            DateTime marriageDate = DateTime.Now.AddYears(-14);
            dateTimePickerMarriage.Value = marriageDate;
            marriageInfo.MarriageDate = marriageDate;
            
            assets.Add(new Asset
            {
                AssetName = "401(k) - Previous Employer",
                Type = AssetType.RetirementAccount401k,
                AcquisitionDate = marriageDate.AddYears(-10),
                CurrentValue = 750000,
                OriginalValue = 300000,
                PremaritalValue = 750000,
                PremaritalContribution = 0,
                IsPremarital = true,
                Owner = "Husband",
                Notes = "Fully premarital asset from previous employer"
            });
            
            assets.Add(new Asset
            {
                AssetName = "401(k) - Poet (Current Employer)",
                Type = AssetType.RetirementAccount401k,
                AcquisitionDate = DateTime.Now.AddYears(-20),
                CurrentValue = 1200000,
                OriginalValue = 0,
                PremaritalValue = 400000,
                PremaritalContribution = 0,
                IsPremarital = false,
                Owner = "Husband",
                Notes = "Started 20 years ago, married 14 years ago. Premarital portion based on value at marriage date."
            });
            
            assets.Add(new Asset
            {
                AssetName = "Family Home",
                Type = AssetType.RealEstate,
                AcquisitionDate = marriageDate.AddYears(2),
                CurrentValue = 500000,
                OriginalValue = 400000,
                PremaritalValue = 0,
                PremaritalContribution = 140000,
                IsPremarital = false,
                Owner = "Joint",
                Notes = "Husband contributed $140,000 from premarital funds for down payment"
            });
        }

        private void ButtonAddAsset_Click(object sender, EventArgs e)
        {
            currentEditingAsset = new Asset();
            ClearAssetDetails();
            panelAssetDetails.Visible = true;
        }

        private void ButtonRemoveAsset_Click(object sender, EventArgs e)
        {
            if (dataGridViewAssets.SelectedRows.Count > 0)
            {
                int index = dataGridViewAssets.SelectedRows[0].Index;
                if (index >= 0 && index < assets.Count)
                {
                    assets.RemoveAt(index);
                SaveData();
                }
            }
        }

        private void ButtonSaveAsset_Click(object sender, EventArgs e)
        {
            if (currentEditingAsset == null)
            {
                currentEditingAsset = new Asset();
            }
            
            currentEditingAsset.AssetName = textBoxAssetName.Text;
            currentEditingAsset.Type = (AssetType)comboBoxAssetType.SelectedItem;
            currentEditingAsset.AcquisitionDate = dateTimePickerAcquisition.Value;
            currentEditingAsset.CurrentValue = numericUpDownCurrentValue.Value;
            currentEditingAsset.PremaritalValue = numericUpDownPremaritalValue.Value;
            currentEditingAsset.PremaritalContribution = numericUpDownPremaritalContribution.Value;
            currentEditingAsset.IsPremarital = checkBoxIsPremarital.Checked;
            currentEditingAsset.Owner = comboBoxOwner.Text;
            currentEditingAsset.Notes = textBoxNotes.Text;
            
            if (!assets.Contains(currentEditingAsset))
            {
                assets.Add(currentEditingAsset);
            }
            else
            {
                int index = assets.IndexOf(currentEditingAsset);
                assets.ResetItem(index);
            }
            
            panelAssetDetails.Visible = false;
            currentEditingAsset = null;
            SaveData();
        }

        private void ButtonCalculate_Click(object sender, EventArgs e)
        {
            distributions.Clear();
            
            foreach (var asset in assets)
            {
                var distribution = new AssetDistribution
                {
                    Asset = asset,
                    MaritalPortion = asset.MaritalValue
                };
                
                if (asset.Owner == "Husband")
                {
                    distribution.HusbandPremarital = asset.PremaritalValue + asset.PremaritalContribution;
                    distribution.WifePremarital = 0;
                    distribution.HusbandShare = distribution.HusbandPremarital + (distribution.MaritalPortion / 2);
                    distribution.WifeShare = distribution.MaritalPortion / 2;
                }
                else if (asset.Owner == "Wife")
                {
                    distribution.HusbandPremarital = 0;
                    distribution.WifePremarital = asset.PremaritalValue + asset.PremaritalContribution;
                    distribution.HusbandShare = distribution.MaritalPortion / 2;
                    distribution.WifeShare = distribution.WifePremarital + (distribution.MaritalPortion / 2);
                }
                else
                {
                    distribution.HusbandPremarital = asset.Owner == "Joint" && asset.PremaritalContribution > 0 
                        ? asset.PremaritalContribution 
                        : 0;
                    distribution.WifePremarital = 0;
                    distribution.HusbandShare = distribution.HusbandPremarital + (distribution.MaritalPortion / 2);
                    distribution.WifeShare = distribution.MaritalPortion / 2;
                }
                
                if (asset.IsPremarital)
                {
                    distribution.DistributionNotes = "Fully premarital - no marital portion";
                }
                else if (asset.PremaritalValue > 0 || asset.PremaritalContribution > 0)
                {
                    distribution.DistributionNotes = $"Mixed asset - {asset.PremaritalPercentage:F1}% premarital";
                }
                else
                {
                    distribution.DistributionNotes = "Fully marital asset";
                }
                
                distributions.Add(distribution);
            }
            
            UpdateTotals();
            
            // Refresh the distribution grid to show the data
            dataGridViewDistribution.DataSource = null;
            dataGridViewDistribution.DataSource = distributions;
            
            UpdateDistributionTotals();
            
            tabControl.SelectedTab = tabPageDistribution;
        }

        private void UpdateTotals()
        {
            decimal totalMarital = distributions.Sum(d => d.MaritalPortion);
            decimal totalPremarital = distributions.Sum(d => d.HusbandPremarital + d.WifePremarital);
            
            labelTotalMarital.Text = $"Total Marital Assets: {totalMarital:C2}";
            labelTotalPremarital.Text = $"Total Premarital Assets: {totalPremarital:C2}";
        }

        private void DateTimePickerMarriage_ValueChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            
            marriageInfo.MarriageDate = dateTimePickerMarriage.Value;
            UpdateYearsMarried();
            SaveData();
        }

        private void DateTimePickerSeparation_ValueChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            
            if (dateTimePickerSeparation.Checked)
            {
                marriageInfo.SeparationDate = dateTimePickerSeparation.Value;
            }
            else
            {
                marriageInfo.SeparationDate = null;
            }
            UpdateYearsMarried();
            SaveData();
        }

        private void UpdateYearsMarried()
        {
            if (marriageInfo != null)
            {
                labelYearsMarried.Text = $"Years Married: {marriageInfo.YearsMarried}";
            }
        }

        private void DataGridViewAssets_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewAssets.SelectedRows.Count > 0)
            {
                int index = dataGridViewAssets.SelectedRows[0].Index;
                if (index >= 0 && index < assets.Count)
                {
                    currentEditingAsset = assets[index];
                    LoadAssetDetails(currentEditingAsset);
                    panelAssetDetails.Visible = true;
                }
            }
        }

        private void LoadAssetDetails(Asset asset)
        {
            isLoading = true;
            try
            {
            textBoxAssetName.Text = asset.AssetName;
            comboBoxAssetType.SelectedItem = asset.Type;
            dateTimePickerAcquisition.Value = asset.AcquisitionDate;
            numericUpDownCurrentValue.Value = asset.CurrentValue;
            numericUpDownPremaritalValue.Value = asset.PremaritalValue;
            numericUpDownPremaritalContribution.Value = asset.PremaritalContribution;
            checkBoxIsPremarital.Checked = asset.IsPremarital;
            comboBoxOwner.Text = asset.Owner;
            textBoxNotes.Text = asset.Notes;
            }
            finally
            {
                isLoading = false;
            }
        }

        private void ClearAssetDetails()
        {
            isLoading = true;
            try
            {
                textBoxAssetName.Text = "";
                comboBoxAssetType.SelectedIndex = 0;
                dateTimePickerAcquisition.Value = DateTime.Now;
                numericUpDownCurrentValue.Value = 0;
                numericUpDownPremaritalValue.Value = 0;
                numericUpDownPremaritalContribution.Value = 0;
                checkBoxIsPremarital.Checked = false;
                comboBoxOwner.SelectedIndex = 0;
                textBoxNotes.Text = "";
            }
            finally
            {
                isLoading = false;
            }
        }

        private void CheckBoxIsPremarital_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxIsPremarital.Checked)
            {
                numericUpDownPremaritalValue.Value = numericUpDownCurrentValue.Value;
                numericUpDownPremaritalContribution.Enabled = false;
            }
            else
            {
                numericUpDownPremaritalContribution.Enabled = true;
            }
            
            AssetField_Changed(sender, e);
        }
        
        private void DataGridViewDistribution_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= distributions.Count)
                return;
            
            var distribution = distributions[e.RowIndex];
            var columnName = dataGridViewDistribution.Columns[e.ColumnIndex].Name;
            
            switch (columnName)
            {
                case "AssetName":
                    e.Value = distribution.Asset?.AssetName ?? "";
                    break;
                case "AssetType":
                    e.Value = distribution.Asset?.Type.ToString() ?? "";
                    break;
                case "CurrentValue":
                    e.Value = distribution.Asset?.CurrentValue ?? 0;
                    break;
            }
        }
        
        private void AssetField_Changed(object sender, EventArgs e)
        {
            if (isLoading || currentEditingAsset == null) return;
            
            AutoSaveCurrentAsset();
        }
        
        private void AutoSaveCurrentAsset()
        {
            if (currentEditingAsset == null || isLoading) return;
            
            currentEditingAsset.AssetName = textBoxAssetName.Text;
            
            if (comboBoxAssetType.SelectedItem != null)
                currentEditingAsset.Type = (AssetType)comboBoxAssetType.SelectedItem;
            
            currentEditingAsset.AcquisitionDate = dateTimePickerAcquisition.Value;
            currentEditingAsset.CurrentValue = numericUpDownCurrentValue.Value;
            currentEditingAsset.PremaritalValue = numericUpDownPremaritalValue.Value;
            currentEditingAsset.PremaritalContribution = numericUpDownPremaritalContribution.Value;
            currentEditingAsset.IsPremarital = checkBoxIsPremarital.Checked;
            currentEditingAsset.Owner = comboBoxOwner.Text;
            currentEditingAsset.Notes = textBoxNotes.Text;
            
            if (!assets.Contains(currentEditingAsset) && !string.IsNullOrEmpty(currentEditingAsset.AssetName))
            {
                assets.Add(currentEditingAsset);
            }
            else if (assets.Contains(currentEditingAsset))
            {
                int index = assets.IndexOf(currentEditingAsset);
                assets.ResetItem(index);
            }
            
            SaveData();
            UpdateAssetTotals();
        }

        private void UpdateAssetTotals()
        {
            if (labelAssetSummary == null) return;

            // Calculate totals for Assets grid
            var totalCurrent = assets.Sum(a => a.CurrentValue);
            var totalPremarital = assets.Sum(a => a.PremaritalValue);
            var totalPremaritalContrib = assets.Sum(a => a.PremaritalContribution);
            var totalMarital = assets.Sum(a => a.MaritalValue);

            // Update summary label text
            labelAssetSummary.Text = $"Totals: Current: {totalCurrent:C2} | Premarital: {totalPremarital:C2} | Premarital Contrib: {totalPremaritalContrib:C2} | Marital: {totalMarital:C2}";
        }

        private void UpdateDistributionTotals()
        {
            if (labelDistributionSummary == null || distributions.Count == 0) return;

            // Calculate totals for Distribution grid
            var totalCurrent = distributions.Sum(d => d.Asset?.CurrentValue ?? 0);
            var totalMarital = distributions.Sum(d => d.MaritalPortion);
            var totalHPrem = distributions.Sum(d => d.HusbandPremarital);
            var totalWPrem = distributions.Sum(d => d.WifePremarital);
            var totalHShare = distributions.Sum(d => d.HusbandShare);
            var totalWShare = distributions.Sum(d => d.WifeShare);

            // Update summary label text
            labelDistributionSummary.Text = $"Totals: Current: {totalCurrent:C2} | Marital: {totalMarital:C2} | H-Premarital: {totalHPrem:C2} | W-Premarital: {totalWPrem:C2} | H-Total: {totalHShare:C2} | W-Total: {totalWShare:C2}";
        }
    }
}
