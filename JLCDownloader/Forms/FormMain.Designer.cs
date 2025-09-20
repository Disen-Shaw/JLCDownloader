namespace JLC3dDownloader
{
    partial class FormMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsBtnSearchSavePath = new System.Windows.Forms.ToolStripButton();
            this.cmbxSavePath = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsBtnTopMost = new System.Windows.Forms.ToolStripButton();
            this.pnlDownload = new System.Windows.Forms.Panel();
            this.grvBxMultipDownload = new System.Windows.Forms.GroupBox();
            this.btnMultipDownload = new System.Windows.Forms.Button();
            this.btnSearchCsvFile = new System.Windows.Forms.Button();
            this.txtBxCsvFilePath = new System.Windows.Forms.TextBox();
            this.grvBxNormalDownload = new System.Windows.Forms.GroupBox();
            this.btnNormalDownload = new System.Windows.Forms.Button();
            this.txtBxDeviceCode = new System.Windows.Forms.TextBox();
            this.lblDeviceCode = new System.Windows.Forms.Label();
            this.txtBxFileName = new System.Windows.Forms.TextBox();
            this.lblFileName = new System.Windows.Forms.Label();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.txtBxLog = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.pnlDownload.SuspendLayout();
            this.grvBxMultipDownload.SuspendLayout();
            this.grvBxNormalDownload.SuspendLayout();
            this.pnlLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Font = new System.Drawing.Font("黑体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsBtnSearchSavePath,
            this.cmbxSavePath,
            this.toolStripSeparator1,
            this.tsBtnTopMost});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(784, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsBtnSearchSavePath
            // 
            this.tsBtnSearchSavePath.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnSearchSavePath.Image = ((System.Drawing.Image)(resources.GetObject("tsBtnSearchSavePath.Image")));
            this.tsBtnSearchSavePath.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsBtnSearchSavePath.Name = "tsBtnSearchSavePath";
            this.tsBtnSearchSavePath.Size = new System.Drawing.Size(95, 22);
            this.tsBtnSearchSavePath.Text = "设置保存目录";
            this.tsBtnSearchSavePath.Click += new System.EventHandler(this.tsBtnSearchSavePath_Click);
            // 
            // cmbxSavePath
            // 
            this.cmbxSavePath.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbxSavePath.Font = new System.Drawing.Font("黑体", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbxSavePath.Name = "cmbxSavePath";
            this.cmbxSavePath.Size = new System.Drawing.Size(640, 25);
            this.cmbxSavePath.SelectedIndexChanged += new System.EventHandler(this.cmbxSavePath_SelectedIndexChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // tsBtnTopMost
            // 
            this.tsBtnTopMost.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsBtnTopMost.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnTopMost.Image = ((System.Drawing.Image)(resources.GetObject("tsBtnTopMost.Image")));
            this.tsBtnTopMost.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsBtnTopMost.Name = "tsBtnTopMost";
            this.tsBtnTopMost.Size = new System.Drawing.Size(25, 22);
            this.tsBtnTopMost.Text = "↑";
            this.tsBtnTopMost.Click += new System.EventHandler(this.tsBtnTopMost_Click);
            // 
            // pnlDownload
            // 
            this.pnlDownload.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDownload.Controls.Add(this.grvBxMultipDownload);
            this.pnlDownload.Controls.Add(this.grvBxNormalDownload);
            this.pnlDownload.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDownload.Location = new System.Drawing.Point(0, 25);
            this.pnlDownload.Name = "pnlDownload";
            this.pnlDownload.Padding = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.pnlDownload.Size = new System.Drawing.Size(784, 126);
            this.pnlDownload.TabIndex = 1;
            // 
            // grvBxMultipDownload
            // 
            this.grvBxMultipDownload.Controls.Add(this.btnMultipDownload);
            this.grvBxMultipDownload.Controls.Add(this.btnSearchCsvFile);
            this.grvBxMultipDownload.Controls.Add(this.txtBxCsvFilePath);
            this.grvBxMultipDownload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grvBxMultipDownload.Location = new System.Drawing.Point(387, 5);
            this.grvBxMultipDownload.Name = "grvBxMultipDownload";
            this.grvBxMultipDownload.Size = new System.Drawing.Size(393, 117);
            this.grvBxMultipDownload.TabIndex = 1;
            this.grvBxMultipDownload.TabStop = false;
            this.grvBxMultipDownload.Text = "CSV批量下载";
            // 
            // btnMultipDownload
            // 
            this.btnMultipDownload.Location = new System.Drawing.Point(6, 80);
            this.btnMultipDownload.Name = "btnMultipDownload";
            this.btnMultipDownload.Size = new System.Drawing.Size(384, 30);
            this.btnMultipDownload.TabIndex = 2;
            this.btnMultipDownload.Text = "批量下载";
            this.btnMultipDownload.UseVisualStyleBackColor = true;
            this.btnMultipDownload.Click += new System.EventHandler(this.btnMultipDownload_Click);
            // 
            // btnSearchCsvFile
            // 
            this.btnSearchCsvFile.Location = new System.Drawing.Point(6, 47);
            this.btnSearchCsvFile.Name = "btnSearchCsvFile";
            this.btnSearchCsvFile.Size = new System.Drawing.Size(384, 27);
            this.btnSearchCsvFile.TabIndex = 1;
            this.btnSearchCsvFile.Text = "文件选择";
            this.btnSearchCsvFile.UseVisualStyleBackColor = true;
            this.btnSearchCsvFile.Click += new System.EventHandler(this.btnSearchCsvFile_Click);
            // 
            // txtBxCsvFilePath
            // 
            this.txtBxCsvFilePath.Location = new System.Drawing.Point(6, 18);
            this.txtBxCsvFilePath.Name = "txtBxCsvFilePath";
            this.txtBxCsvFilePath.ReadOnly = true;
            this.txtBxCsvFilePath.Size = new System.Drawing.Size(384, 25);
            this.txtBxCsvFilePath.TabIndex = 0;
            // 
            // grvBxNormalDownload
            // 
            this.grvBxNormalDownload.Controls.Add(this.btnNormalDownload);
            this.grvBxNormalDownload.Controls.Add(this.txtBxDeviceCode);
            this.grvBxNormalDownload.Controls.Add(this.lblDeviceCode);
            this.grvBxNormalDownload.Controls.Add(this.txtBxFileName);
            this.grvBxNormalDownload.Controls.Add(this.lblFileName);
            this.grvBxNormalDownload.Dock = System.Windows.Forms.DockStyle.Left;
            this.grvBxNormalDownload.Location = new System.Drawing.Point(5, 5);
            this.grvBxNormalDownload.Name = "grvBxNormalDownload";
            this.grvBxNormalDownload.Size = new System.Drawing.Size(382, 117);
            this.grvBxNormalDownload.TabIndex = 0;
            this.grvBxNormalDownload.TabStop = false;
            this.grvBxNormalDownload.Text = "简单下载";
            // 
            // btnNormalDownload
            // 
            this.btnNormalDownload.Location = new System.Drawing.Point(9, 80);
            this.btnNormalDownload.Name = "btnNormalDownload";
            this.btnNormalDownload.Size = new System.Drawing.Size(367, 30);
            this.btnNormalDownload.TabIndex = 4;
            this.btnNormalDownload.Text = "下载元件";
            this.btnNormalDownload.UseVisualStyleBackColor = true;
            this.btnNormalDownload.Click += new System.EventHandler(this.btnNormalDownload_Click);
            // 
            // txtBxDeviceCode
            // 
            this.txtBxDeviceCode.Location = new System.Drawing.Point(107, 49);
            this.txtBxDeviceCode.Name = "txtBxDeviceCode";
            this.txtBxDeviceCode.Size = new System.Drawing.Size(269, 25);
            this.txtBxDeviceCode.TabIndex = 3;
            // 
            // lblDeviceCode
            // 
            this.lblDeviceCode.AutoSize = true;
            this.lblDeviceCode.Location = new System.Drawing.Point(6, 52);
            this.lblDeviceCode.Name = "lblDeviceCode";
            this.lblDeviceCode.Size = new System.Drawing.Size(79, 15);
            this.lblDeviceCode.TabIndex = 2;
            this.lblDeviceCode.Text = "立创编码:";
            // 
            // txtBxFileName
            // 
            this.txtBxFileName.Location = new System.Drawing.Point(107, 18);
            this.txtBxFileName.Name = "txtBxFileName";
            this.txtBxFileName.Size = new System.Drawing.Size(269, 25);
            this.txtBxFileName.TabIndex = 1;
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(6, 21);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(95, 15);
            this.lblFileName.TabIndex = 0;
            this.lblFileName.Text = "保存文件名:";
            // 
            // pnlLog
            // 
            this.pnlLog.Controls.Add(this.txtBxLog);
            this.pnlLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLog.Location = new System.Drawing.Point(0, 151);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Size = new System.Drawing.Size(784, 210);
            this.pnlLog.TabIndex = 2;
            // 
            // txtBxLog
            // 
            this.txtBxLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBxLog.Location = new System.Drawing.Point(0, 0);
            this.txtBxLog.Multiline = true;
            this.txtBxLog.Name = "txtBxLog";
            this.txtBxLog.ReadOnly = true;
            this.txtBxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBxLog.Size = new System.Drawing.Size(784, 210);
            this.txtBxLog.TabIndex = 0;
            this.txtBxLog.WordWrap = false;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 361);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.pnlDownload);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("黑体", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "嘉立创3D封装下载工具";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.pnlDownload.ResumeLayout(false);
            this.grvBxMultipDownload.ResumeLayout(false);
            this.grvBxMultipDownload.PerformLayout();
            this.grvBxNormalDownload.ResumeLayout(false);
            this.grvBxNormalDownload.PerformLayout();
            this.pnlLog.ResumeLayout(false);
            this.pnlLog.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsBtnSearchSavePath;
        private System.Windows.Forms.ToolStripComboBox cmbxSavePath;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsBtnTopMost;
        private System.Windows.Forms.Panel pnlDownload;
        private System.Windows.Forms.GroupBox grvBxNormalDownload;
        private System.Windows.Forms.GroupBox grvBxMultipDownload;
        private System.Windows.Forms.Panel pnlLog;
        private System.Windows.Forms.TextBox txtBxLog;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.TextBox txtBxFileName;
        private System.Windows.Forms.Label lblDeviceCode;
        private System.Windows.Forms.TextBox txtBxDeviceCode;
        private System.Windows.Forms.Button btnNormalDownload;
        private System.Windows.Forms.TextBox txtBxCsvFilePath;
        private System.Windows.Forms.Button btnSearchCsvFile;
        private System.Windows.Forms.Button btnMultipDownload;
    }
}

