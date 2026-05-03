namespace uchebkaPZ1tt
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            dgvRequests = new DataGridView();
            btnAdd = new Button();
            btnRefresh = new Button();
            label2 = new Label();
            lblTotal = new Label();
            lblCompleted = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // dgvRequests
            // 
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Location = new Point(10, 59);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.RowTemplate.Height = 24;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(1015, 441);
            dgvRequests.TabIndex = 0;
            dgvRequests.CellContentClick += dgvRequests_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(725, 514);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(153, 27);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(884, 514);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 27);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(406, 20);
            label2.TabIndex = 6;
            label2.Text = "Учет заявок на ремонт компьютерной техники";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(12, 503);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(38, 15);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "label3";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(12, 529);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(38, 15);
            lblCompleted.TabIndex = 8;
            lblCompleted.Text = "label3";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 553);
            Controls.Add(lblCompleted);
            Controls.Add(lblTotal);
            Controls.Add(label2);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            Controls.Add(dgvRequests);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Список заявок";
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTotal;
        private Label lblCompleted;
    }
}