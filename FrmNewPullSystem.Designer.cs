namespace PullSystemApp
{
    partial class FrmNewPullSystem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPoNo = new Label();
            this.txtPoNo = new TextBox();
            this.btnProcess = new Button();
            this.btnAllPO = new Button();
            this.lblTotalProcessTime = new Label();
            this.txtTotalProcessingTime = new TextBox();
            this.dgvGrid1 = new DataGridView();
            this.dgvGrid2 = new DataGridView();
            this.statusStrip = new StatusStrip();
            this.statusLabel = new ToolStripStatusLabel();
            this.lblConnectionString = new Label();
            this.txtConnectionString = new TextBox();
            this.btnConnect = new Button();
            this.panelTop = new Panel();
            this.panelGrids = new SplitContainer();

            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelGrids)).BeginInit();
            this.panelGrids.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // lblConnectionString
            this.lblConnectionString.AutoSize = true;
            this.lblConnectionString.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblConnectionString.Location = new Point(12, 15);
            this.lblConnectionString.Text = "Connection String:";

            // txtConnectionString
            this.txtConnectionString.Location = new Point(140, 12);
            this.txtConnectionString.Size = new Size(500, 23);
            this.txtConnectionString.Text = "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_USER;Password=YOUR_PASS;";

            // btnConnect
            this.btnConnect.Location = new Point(650, 11);
            this.btnConnect.Size = new Size(80, 25);
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // lblPoNo
            this.lblPoNo.AutoSize = true;
            this.lblPoNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPoNo.Location = new Point(12, 50);
            this.lblPoNo.Text = "PO No:";

            // txtPoNo
            this.txtPoNo.Location = new Point(140, 47);
            this.txtPoNo.Size = new Size(190, 23);

            // btnProcess
            this.btnProcess.Location = new Point(350, 46);
            this.btnProcess.Size = new Size(80, 25);
            this.btnProcess.Text = "Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new EventHandler(this.btnProcess_Click);

            // btnAllPO
            this.btnAllPO.Location = new Point(440, 46);
            this.btnAllPO.Size = new Size(80, 25);
            this.btnAllPO.Text = "All PO";
            this.btnAllPO.UseVisualStyleBackColor = true;
            this.btnAllPO.Click += new EventHandler(this.btnAllPO_Click);

            // lblTotalProcessTime
            this.lblTotalProcessTime.AutoSize = true;
            this.lblTotalProcessTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTotalProcessTime.Location = new Point(12, 85);
            this.lblTotalProcessTime.Text = "Total Process Time:";

            // txtTotalProcessingTime
            this.txtTotalProcessingTime.Location = new Point(140, 82);
            this.txtTotalProcessingTime.Size = new Size(250, 23);
            this.txtTotalProcessingTime.ReadOnly = true;

            // panelTop
            this.panelTop.Controls.Add(this.lblConnectionString);
            this.panelTop.Controls.Add(this.txtConnectionString);
            this.panelTop.Controls.Add(this.btnConnect);
            this.panelTop.Controls.Add(this.lblPoNo);
            this.panelTop.Controls.Add(this.txtPoNo);
            this.panelTop.Controls.Add(this.btnProcess);
            this.panelTop.Controls.Add(this.btnAllPO);
            this.panelTop.Controls.Add(this.lblTotalProcessTime);
            this.panelTop.Controls.Add(this.txtTotalProcessingTime);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Location = new Point(0, 0);
            this.panelTop.Size = new Size(1100, 115);

            // dgvGrid1
            this.dgvGrid1.AllowUserToAddRows = false;
            this.dgvGrid1.AllowUserToDeleteRows = false;
            this.dgvGrid1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrid1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrid1.Dock = DockStyle.Fill;
            this.dgvGrid1.Location = new Point(0, 0);
            this.dgvGrid1.MultiSelect = false;
            this.dgvGrid1.ReadOnly = true;
            this.dgvGrid1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrid1.AllowUserToResizeColumns = true;
            this.dgvGrid1.AllowUserToResizeRows = true;
            this.dgvGrid1.SelectionChanged += new EventHandler(this.dgvGrid1_SelectionChanged);

            // dgvGrid2
            this.dgvGrid2.AllowUserToAddRows = false;
            this.dgvGrid2.AllowUserToDeleteRows = false;
            this.dgvGrid2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrid2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrid2.Dock = DockStyle.Fill;
            this.dgvGrid2.Location = new Point(0, 0);
            this.dgvGrid2.MultiSelect = false;
            this.dgvGrid2.ReadOnly = true;
            this.dgvGrid2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrid2.AllowUserToResizeColumns = true;
            this.dgvGrid2.AllowUserToResizeRows = true;

            // panelGrids
            this.panelGrids.Dock = DockStyle.Fill;
            this.panelGrids.Location = new Point(0, 115);
            this.panelGrids.Orientation = Orientation.Horizontal;
            this.panelGrids.Panel1.Controls.Add(this.dgvGrid1);
            this.panelGrids.Panel2.Controls.Add(this.dgvGrid2);
            this.panelGrids.SplitterDistance = 350;

            // statusStrip
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
            this.statusStrip.Location = new Point(0, 628);
            this.statusStrip.Text = "statusStrip";

            // statusLabel
            this.statusLabel.Text = "Ready. Enter connection string and click Connect.";

            // FrmNewPullSystem
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 650);
            this.Controls.Add(this.panelGrids);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.Text = "Pull System - WIP Tracking";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelGrids)).EndInit();
            this.panelGrids.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblPoNo;
        private TextBox txtPoNo;
        private Button btnProcess;
        private Button btnAllPO;
        private Label lblTotalProcessTime;
        private TextBox txtTotalProcessingTime;
        private DataGridView dgvGrid1;
        private DataGridView dgvGrid2;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Label lblConnectionString;
        private TextBox txtConnectionString;
        private Button btnConnect;
        private Panel panelTop;
        private SplitContainer panelGrids;
    }
}
