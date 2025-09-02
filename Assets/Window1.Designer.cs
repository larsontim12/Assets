using System;
using System.ComponentModel;
using Wisej.Web;

namespace Assets
{
    partial class Window1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Wisej.NET Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new Wisej.Web.TabControl();
            this.tabPageMarriage = new Wisej.Web.TabPage();
            this.tabPageAssets = new Wisej.Web.TabPage();
            this.tabPageDistribution = new Wisej.Web.TabPage();
            this.dateTimePickerMarriage = new Wisej.Web.DateTimePicker();
            this.dateTimePickerSeparation = new Wisej.Web.DateTimePicker();
            this.labelMarriage = new Wisej.Web.Label();
            this.labelSeparation = new Wisej.Web.Label();
            this.dataGridViewAssets = new Wisej.Web.DataGridView();
            this.buttonAddAsset = new Wisej.Web.Button();
            this.buttonRemoveAsset = new Wisej.Web.Button();
            this.buttonCalculate = new Wisej.Web.Button();
            this.panelAssetDetails = new Wisej.Web.Panel();
            this.textBoxAssetName = new Wisej.Web.TextBox();
            this.comboBoxAssetType = new Wisej.Web.ComboBox();
            this.dateTimePickerAcquisition = new Wisej.Web.DateTimePicker();
            this.numericUpDownCurrentValue = new Wisej.Web.NumericUpDown();
            this.numericUpDownPremaritalValue = new Wisej.Web.NumericUpDown();
            this.numericUpDownPremaritalContribution = new Wisej.Web.NumericUpDown();
            this.checkBoxIsPremarital = new Wisej.Web.CheckBox();
            this.comboBoxOwner = new Wisej.Web.ComboBox();
            this.textBoxNotes = new Wisej.Web.TextBox();
            this.labelAssetName = new Wisej.Web.Label();
            this.labelAssetType = new Wisej.Web.Label();
            this.labelAcquisition = new Wisej.Web.Label();
            this.labelCurrentValue = new Wisej.Web.Label();
            this.labelPremaritalValue = new Wisej.Web.Label();
            this.labelPremaritalContribution = new Wisej.Web.Label();
            this.labelOwner = new Wisej.Web.Label();
            this.labelNotes = new Wisej.Web.Label();
            this.dataGridViewDistribution = new Wisej.Web.DataGridView();
            this.labelTotalMarital = new Wisej.Web.Label();
            this.labelTotalPremarital = new Wisej.Web.Label();
            this.buttonSaveAsset = new Wisej.Web.Button();
            this.labelYearsMarried = new Wisej.Web.Label();
            this.tabControl.SuspendLayout();
            this.tabPageMarriage.SuspendLayout();
            this.tabPageAssets.SuspendLayout();
            this.tabPageDistribution.SuspendLayout();
            this.panelAssetDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAssets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDistribution)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurrentValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPremaritalValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPremaritalContribution)).BeginInit();
            SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageMarriage);
            this.tabControl.Controls.Add(this.tabPageAssets);
            this.tabControl.Controls.Add(this.tabPageDistribution);
            this.tabControl.Dock = Wisej.Web.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.Size = new System.Drawing.Size(1200, 700);
            this.tabControl.TabIndex = 0;
            // 
            // tabPageMarriage
            // 
            this.tabPageMarriage.Controls.Add(this.labelYearsMarried);
            this.tabPageMarriage.Controls.Add(this.labelSeparation);
            this.tabPageMarriage.Controls.Add(this.labelMarriage);
            this.tabPageMarriage.Controls.Add(this.dateTimePickerSeparation);
            this.tabPageMarriage.Controls.Add(this.dateTimePickerMarriage);
            this.tabPageMarriage.Location = new System.Drawing.Point(1, 40);
            this.tabPageMarriage.Name = "tabPageMarriage";
            this.tabPageMarriage.Size = new System.Drawing.Size(1198, 659);
            this.tabPageMarriage.Text = "Marriage Information";
            // 
            // tabPageAssets
            // 
            this.tabPageAssets.Controls.Add(this.panelAssetDetails);
            this.tabPageAssets.Controls.Add(this.buttonCalculate);
            this.tabPageAssets.Controls.Add(this.buttonRemoveAsset);
            this.tabPageAssets.Controls.Add(this.buttonAddAsset);
            this.tabPageAssets.Controls.Add(this.dataGridViewAssets);
            this.tabPageAssets.Location = new System.Drawing.Point(1, 40);
            this.tabPageAssets.Name = "tabPageAssets";
            this.tabPageAssets.Size = new System.Drawing.Size(1198, 659);
            this.tabPageAssets.Text = "Assets";
            // 
            // tabPageDistribution
            // 
            this.tabPageDistribution.Controls.Add(this.labelTotalPremarital);
            this.tabPageDistribution.Controls.Add(this.labelTotalMarital);
            this.tabPageDistribution.Controls.Add(this.dataGridViewDistribution);
            this.tabPageDistribution.Location = new System.Drawing.Point(1, 40);
            this.tabPageDistribution.Name = "tabPageDistribution";
            this.tabPageDistribution.Size = new System.Drawing.Size(1198, 659);
            this.tabPageDistribution.Text = "Distribution";
            // 
            // dateTimePickerMarriage
            // 
            this.dateTimePickerMarriage.Location = new System.Drawing.Point(150, 50);
            this.dateTimePickerMarriage.Name = "dateTimePickerMarriage";
            this.dateTimePickerMarriage.Size = new System.Drawing.Size(250, 30);
            this.dateTimePickerMarriage.TabIndex = 0;
            // 
            // dateTimePickerSeparation
            // 
            this.dateTimePickerSeparation.Checked = false;
            this.dateTimePickerSeparation.Location = new System.Drawing.Point(150, 100);
            this.dateTimePickerSeparation.Name = "dateTimePickerSeparation";
            this.dateTimePickerSeparation.ShowCheckBox = true;
            this.dateTimePickerSeparation.Size = new System.Drawing.Size(250, 30);
            this.dateTimePickerSeparation.TabIndex = 1;
            // 
            // labelMarriage
            // 
            this.labelMarriage.Location = new System.Drawing.Point(20, 50);
            this.labelMarriage.Name = "labelMarriage";
            this.labelMarriage.Size = new System.Drawing.Size(120, 30);
            this.labelMarriage.TabIndex = 2;
            this.labelMarriage.Text = "Marriage Date:";
            // 
            // labelSeparation
            // 
            this.labelSeparation.Location = new System.Drawing.Point(20, 100);
            this.labelSeparation.Name = "labelSeparation";
            this.labelSeparation.Size = new System.Drawing.Size(120, 30);
            this.labelSeparation.TabIndex = 3;
            this.labelSeparation.Text = "Separation Date:";
            // 
            // labelYearsMarried
            // 
            this.labelYearsMarried.Location = new System.Drawing.Point(20, 150);
            this.labelYearsMarried.Name = "labelYearsMarried";
            this.labelYearsMarried.Size = new System.Drawing.Size(380, 30);
            this.labelYearsMarried.TabIndex = 4;
            this.labelYearsMarried.Text = "Years Married: ";
            // 
            // dataGridViewAssets
            // 
            this.dataGridViewAssets.Anchor = ((Wisej.Web.AnchorStyles)(((Wisej.Web.AnchorStyles.Top | Wisej.Web.AnchorStyles.Left) 
            | Wisej.Web.AnchorStyles.Right)));
            this.dataGridViewAssets.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewAssets.Name = "dataGridViewAssets";
            this.dataGridViewAssets.Size = new System.Drawing.Size(1158, 300);
            this.dataGridViewAssets.TabIndex = 0;
            // 
            // buttonAddAsset
            // 
            this.buttonAddAsset.Location = new System.Drawing.Point(20, 10);
            this.buttonAddAsset.Name = "buttonAddAsset";
            this.buttonAddAsset.Size = new System.Drawing.Size(100, 30);
            this.buttonAddAsset.TabIndex = 1;
            this.buttonAddAsset.Text = "Add Asset";
            // 
            // buttonRemoveAsset
            // 
            this.buttonRemoveAsset.Location = new System.Drawing.Point(130, 10);
            this.buttonRemoveAsset.Name = "buttonRemoveAsset";
            this.buttonRemoveAsset.Size = new System.Drawing.Size(100, 30);
            this.buttonRemoveAsset.TabIndex = 2;
            this.buttonRemoveAsset.Text = "Remove Asset";
            // 
            // buttonCalculate
            // 
            this.buttonCalculate.Location = new System.Drawing.Point(240, 10);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(150, 30);
            this.buttonCalculate.TabIndex = 3;
            this.buttonCalculate.Text = "Calculate Distribution";
            // 
            // panelAssetDetails
            // 
            this.panelAssetDetails.Anchor = ((Wisej.Web.AnchorStyles)((((Wisej.Web.AnchorStyles.Top | Wisej.Web.AnchorStyles.Bottom) 
            | Wisej.Web.AnchorStyles.Left) 
            | Wisej.Web.AnchorStyles.Right)));
            this.panelAssetDetails.BorderStyle = Wisej.Web.BorderStyle.Solid;
            this.panelAssetDetails.Controls.Add(this.buttonSaveAsset);
            this.panelAssetDetails.Controls.Add(this.labelNotes);
            this.panelAssetDetails.Controls.Add(this.labelOwner);
            this.panelAssetDetails.Controls.Add(this.labelPremaritalContribution);
            this.panelAssetDetails.Controls.Add(this.labelPremaritalValue);
            this.panelAssetDetails.Controls.Add(this.labelCurrentValue);
            this.panelAssetDetails.Controls.Add(this.labelAcquisition);
            this.panelAssetDetails.Controls.Add(this.labelAssetType);
            this.panelAssetDetails.Controls.Add(this.labelAssetName);
            this.panelAssetDetails.Controls.Add(this.textBoxNotes);
            this.panelAssetDetails.Controls.Add(this.comboBoxOwner);
            this.panelAssetDetails.Controls.Add(this.checkBoxIsPremarital);
            this.panelAssetDetails.Controls.Add(this.numericUpDownPremaritalContribution);
            this.panelAssetDetails.Controls.Add(this.numericUpDownPremaritalValue);
            this.panelAssetDetails.Controls.Add(this.numericUpDownCurrentValue);
            this.panelAssetDetails.Controls.Add(this.dateTimePickerAcquisition);
            this.panelAssetDetails.Controls.Add(this.comboBoxAssetType);
            this.panelAssetDetails.Controls.Add(this.textBoxAssetName);
            this.panelAssetDetails.Location = new System.Drawing.Point(20, 360);
            this.panelAssetDetails.Name = "panelAssetDetails";
            this.panelAssetDetails.Size = new System.Drawing.Size(1158, 280);
            this.panelAssetDetails.TabIndex = 4;
            this.panelAssetDetails.Visible = false;
            // 
            // textBoxAssetName
            // 
            this.textBoxAssetName.Location = new System.Drawing.Point(150, 20);
            this.textBoxAssetName.Name = "textBoxAssetName";
            this.textBoxAssetName.Size = new System.Drawing.Size(300, 30);
            this.textBoxAssetName.TabIndex = 0;
            // 
            // comboBoxAssetType
            // 
            this.comboBoxAssetType.Location = new System.Drawing.Point(150, 60);
            this.comboBoxAssetType.Name = "comboBoxAssetType";
            this.comboBoxAssetType.Size = new System.Drawing.Size(300, 30);
            this.comboBoxAssetType.TabIndex = 1;
            // 
            // dateTimePickerAcquisition
            // 
            this.dateTimePickerAcquisition.Location = new System.Drawing.Point(150, 100);
            this.dateTimePickerAcquisition.Name = "dateTimePickerAcquisition";
            this.dateTimePickerAcquisition.Size = new System.Drawing.Size(300, 30);
            this.dateTimePickerAcquisition.TabIndex = 2;
            // 
            // numericUpDownCurrentValue
            // 
            this.numericUpDownCurrentValue.DecimalPlaces = 2;
            this.numericUpDownCurrentValue.Location = new System.Drawing.Point(150, 140);
            this.numericUpDownCurrentValue.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDownCurrentValue.Name = "numericUpDownCurrentValue";
            this.numericUpDownCurrentValue.Size = new System.Drawing.Size(300, 30);
            this.numericUpDownCurrentValue.TabIndex = 3;
            this.numericUpDownCurrentValue.ThousandsSeparator = true;
            // 
            // numericUpDownPremaritalValue
            // 
            this.numericUpDownPremaritalValue.DecimalPlaces = 2;
            this.numericUpDownPremaritalValue.Location = new System.Drawing.Point(650, 20);
            this.numericUpDownPremaritalValue.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDownPremaritalValue.Name = "numericUpDownPremaritalValue";
            this.numericUpDownPremaritalValue.Size = new System.Drawing.Size(300, 30);
            this.numericUpDownPremaritalValue.TabIndex = 4;
            this.numericUpDownPremaritalValue.ThousandsSeparator = true;
            // 
            // numericUpDownPremaritalContribution
            // 
            this.numericUpDownPremaritalContribution.DecimalPlaces = 2;
            this.numericUpDownPremaritalContribution.Location = new System.Drawing.Point(650, 60);
            this.numericUpDownPremaritalContribution.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDownPremaritalContribution.Name = "numericUpDownPremaritalContribution";
            this.numericUpDownPremaritalContribution.Size = new System.Drawing.Size(300, 30);
            this.numericUpDownPremaritalContribution.TabIndex = 5;
            this.numericUpDownPremaritalContribution.ThousandsSeparator = true;
            // 
            // checkBoxIsPremarital
            // 
            this.checkBoxIsPremarital.Location = new System.Drawing.Point(650, 100);
            this.checkBoxIsPremarital.Name = "checkBoxIsPremarital";
            this.checkBoxIsPremarital.Size = new System.Drawing.Size(300, 30);
            this.checkBoxIsPremarital.TabIndex = 6;
            this.checkBoxIsPremarital.Text = "Fully Premarital Asset";
            // 
            // comboBoxOwner
            // 
            this.comboBoxOwner.Items.AddRange(new object[] {
            "Husband",
            "Wife",
            "Joint"});
            this.comboBoxOwner.Location = new System.Drawing.Point(650, 140);
            this.comboBoxOwner.Name = "comboBoxOwner";
            this.comboBoxOwner.Size = new System.Drawing.Size(300, 30);
            this.comboBoxOwner.TabIndex = 7;
            // 
            // textBoxNotes
            // 
            this.textBoxNotes.Location = new System.Drawing.Point(150, 180);
            this.textBoxNotes.Multiline = true;
            this.textBoxNotes.Name = "textBoxNotes";
            this.textBoxNotes.Size = new System.Drawing.Size(800, 50);
            this.textBoxNotes.TabIndex = 8;
            // 
            // labelAssetName
            // 
            this.labelAssetName.Location = new System.Drawing.Point(20, 20);
            this.labelAssetName.Name = "labelAssetName";
            this.labelAssetName.Size = new System.Drawing.Size(120, 30);
            this.labelAssetName.TabIndex = 9;
            this.labelAssetName.Text = "Asset Name:";
            // 
            // labelAssetType
            // 
            this.labelAssetType.Location = new System.Drawing.Point(20, 60);
            this.labelAssetType.Name = "labelAssetType";
            this.labelAssetType.Size = new System.Drawing.Size(120, 30);
            this.labelAssetType.TabIndex = 10;
            this.labelAssetType.Text = "Asset Type:";
            // 
            // labelAcquisition
            // 
            this.labelAcquisition.Location = new System.Drawing.Point(20, 100);
            this.labelAcquisition.Name = "labelAcquisition";
            this.labelAcquisition.Size = new System.Drawing.Size(120, 30);
            this.labelAcquisition.TabIndex = 11;
            this.labelAcquisition.Text = "Acquisition Date:";
            // 
            // labelCurrentValue
            // 
            this.labelCurrentValue.Location = new System.Drawing.Point(20, 140);
            this.labelCurrentValue.Name = "labelCurrentValue";
            this.labelCurrentValue.Size = new System.Drawing.Size(120, 30);
            this.labelCurrentValue.TabIndex = 12;
            this.labelCurrentValue.Text = "Current Value:";
            // 
            // labelPremaritalValue
            // 
            this.labelPremaritalValue.Location = new System.Drawing.Point(480, 20);
            this.labelPremaritalValue.Name = "labelPremaritalValue";
            this.labelPremaritalValue.Size = new System.Drawing.Size(160, 30);
            this.labelPremaritalValue.TabIndex = 13;
            this.labelPremaritalValue.Text = "Premarital Value:";
            // 
            // labelPremaritalContribution
            // 
            this.labelPremaritalContribution.Location = new System.Drawing.Point(480, 60);
            this.labelPremaritalContribution.Name = "labelPremaritalContribution";
            this.labelPremaritalContribution.Size = new System.Drawing.Size(160, 30);
            this.labelPremaritalContribution.TabIndex = 14;
            this.labelPremaritalContribution.Text = "Premarital Contribution:";
            // 
            // labelOwner
            // 
            this.labelOwner.Location = new System.Drawing.Point(480, 140);
            this.labelOwner.Name = "labelOwner";
            this.labelOwner.Size = new System.Drawing.Size(160, 30);
            this.labelOwner.TabIndex = 15;
            this.labelOwner.Text = "Owner:";
            // 
            // labelNotes
            // 
            this.labelNotes.Location = new System.Drawing.Point(20, 180);
            this.labelNotes.Name = "labelNotes";
            this.labelNotes.Size = new System.Drawing.Size(120, 30);
            this.labelNotes.TabIndex = 16;
            this.labelNotes.Text = "Notes:";
            // 
            // dataGridViewDistribution
            // 
            this.dataGridViewDistribution.Anchor = ((Wisej.Web.AnchorStyles)((((Wisej.Web.AnchorStyles.Top | Wisej.Web.AnchorStyles.Bottom) 
            | Wisej.Web.AnchorStyles.Left) 
            | Wisej.Web.AnchorStyles.Right)));
            this.dataGridViewDistribution.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewDistribution.Name = "dataGridViewDistribution";
            this.dataGridViewDistribution.Size = new System.Drawing.Size(1158, 550);
            this.dataGridViewDistribution.TabIndex = 0;
            // 
            // labelTotalMarital
            // 
            this.labelTotalMarital.Anchor = ((Wisej.Web.AnchorStyles)((Wisej.Web.AnchorStyles.Bottom | Wisej.Web.AnchorStyles.Left)));
            this.labelTotalMarital.Font = new System.Drawing.Font("default", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTotalMarital.Location = new System.Drawing.Point(20, 580);
            this.labelTotalMarital.Name = "labelTotalMarital";
            this.labelTotalMarital.Size = new System.Drawing.Size(400, 30);
            this.labelTotalMarital.TabIndex = 1;
            this.labelTotalMarital.Text = "Total Marital Assets: $0.00";
            // 
            // labelTotalPremarital
            // 
            this.labelTotalPremarital.Anchor = ((Wisej.Web.AnchorStyles)((Wisej.Web.AnchorStyles.Bottom | Wisej.Web.AnchorStyles.Left)));
            this.labelTotalPremarital.Font = new System.Drawing.Font("default", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelTotalPremarital.Location = new System.Drawing.Point(20, 610);
            this.labelTotalPremarital.Name = "labelTotalPremarital";
            this.labelTotalPremarital.Size = new System.Drawing.Size(400, 30);
            this.labelTotalPremarital.TabIndex = 2;
            this.labelTotalPremarital.Text = "Total Premarital Assets: $0.00";
            // 
            // buttonSaveAsset
            // 
            this.buttonSaveAsset.Location = new System.Drawing.Point(150, 240);
            this.buttonSaveAsset.Name = "buttonSaveAsset";
            this.buttonSaveAsset.Size = new System.Drawing.Size(100, 30);
            this.buttonSaveAsset.TabIndex = 17;
            this.buttonSaveAsset.Text = "Save Asset";
            // 
            // Window1
            // 
            AutoScaleMode = Wisej.Web.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 700);
            Controls.Add(this.tabControl);
            Name = "Window1";
            Text = "Asset Distribution Calculator";
            this.tabControl.ResumeLayout(false);
            this.tabPageMarriage.ResumeLayout(false);
            this.tabPageAssets.ResumeLayout(false);
            this.tabPageDistribution.ResumeLayout(false);
            this.panelAssetDetails.ResumeLayout(false);
            this.panelAssetDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAssets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDistribution)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurrentValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPremaritalValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPremaritalContribution)).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Wisej.Web.TabControl tabControl;
        private Wisej.Web.TabPage tabPageMarriage;
        private Wisej.Web.TabPage tabPageAssets;
        private Wisej.Web.TabPage tabPageDistribution;
        private Wisej.Web.DateTimePicker dateTimePickerMarriage;
        private Wisej.Web.DateTimePicker dateTimePickerSeparation;
        private Wisej.Web.Label labelMarriage;
        private Wisej.Web.Label labelSeparation;
        private Wisej.Web.Label labelYearsMarried;
        private Wisej.Web.DataGridView dataGridViewAssets;
        private Wisej.Web.Button buttonAddAsset;
        private Wisej.Web.Button buttonRemoveAsset;
        private Wisej.Web.Button buttonCalculate;
        private Wisej.Web.Panel panelAssetDetails;
        private Wisej.Web.TextBox textBoxAssetName;
        private Wisej.Web.ComboBox comboBoxAssetType;
        private Wisej.Web.DateTimePicker dateTimePickerAcquisition;
        private Wisej.Web.NumericUpDown numericUpDownCurrentValue;
        private Wisej.Web.NumericUpDown numericUpDownPremaritalValue;
        private Wisej.Web.NumericUpDown numericUpDownPremaritalContribution;
        private Wisej.Web.CheckBox checkBoxIsPremarital;
        private Wisej.Web.ComboBox comboBoxOwner;
        private Wisej.Web.TextBox textBoxNotes;
        private Wisej.Web.Label labelAssetName;
        private Wisej.Web.Label labelAssetType;
        private Wisej.Web.Label labelAcquisition;
        private Wisej.Web.Label labelCurrentValue;
        private Wisej.Web.Label labelPremaritalValue;
        private Wisej.Web.Label labelPremaritalContribution;
        private Wisej.Web.Label labelOwner;
        private Wisej.Web.Label labelNotes;
        private Wisej.Web.DataGridView dataGridViewDistribution;
        private Wisej.Web.Label labelTotalMarital;
        private Wisej.Web.Label labelTotalPremarital;
        private Wisej.Web.Button buttonSaveAsset;
    }

}
