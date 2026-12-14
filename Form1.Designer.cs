namespace SmartClinic
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnRegister = new Button();
            txtId = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            btnNext = new Button();
            btnUndo = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnSearch = new Button();
            pnHeader = new Panel();
            lblTitle = new Label();
            lblRegistered = new Label();
            lblWaiting = new Label();
            lblEmergency = new Label();
            lblServed = new Label();
            btnHistory = new Button();
            cmbType = new ComboBox();
            dgvQueue = new DataGridView();
            btnExit = new Button();
            pnlMenu = new Panel();
            pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQueue).BeginInit();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Maroon;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(10, 20);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(170, 40);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Register ";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(326, 98);
            txtId.Name = "txtId";
            txtId.Size = new Size(274, 27);
            txtId.TabIndex = 1;
            txtId.TextChanged += textBox1_TextChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(325, 139);
            txtName.Name = "txtName";
            txtName.Size = new Size(275, 27);
            txtName.TabIndex = 2;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(325, 176);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(274, 27);
            txtAge.TabIndex = 3;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Maroon;
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(10, 70);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(170, 40);
            btnNext.TabIndex = 6;
            btnNext.Text = "Next Patient";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnUndo
            // 
            btnUndo.BackColor = Color.Navy;
            btnUndo.ForeColor = Color.White;
            btnUndo.Location = new Point(10, 120);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(170, 40);
            btnUndo.TabIndex = 7;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = false;
            btnUndo.Click += btnUndo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(267, 110);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 9;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(257, 139);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 10;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(267, 179);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 11;
            label3.Text = "Age";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Maroon;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(10, 170);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(170, 40);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Peru;
            pnHeader.Controls.Add(lblTitle);
            pnHeader.Dock = DockStyle.Top;
            pnHeader.ForeColor = Color.White;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(1352, 80);
            pnHeader.TabIndex = 13;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblTitle.Location = new Point(205, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(690, 57);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Smart Clinic Management System";
            // 
            // lblRegistered
            // 
            lblRegistered.AutoSize = true;
            lblRegistered.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegistered.Location = new Point(639, 92);
            lblRegistered.Name = "lblRegistered";
            lblRegistered.Size = new Size(151, 32);
            lblRegistered.TabIndex = 14;
            lblRegistered.Text = "Registered: 0";
            // 
            // lblWaiting
            // 
            lblWaiting.AutoSize = true;
            lblWaiting.Font = new Font("Segoe UI", 14F);
            lblWaiting.Location = new Point(639, 133);
            lblWaiting.Name = "lblWaiting";
            lblWaiting.Size = new Size(127, 32);
            lblWaiting.TabIndex = 15;
            lblWaiting.Text = "Waiting : 0";
            lblWaiting.Click += label4_Click;
            // 
            // lblEmergency
            // 
            lblEmergency.AutoSize = true;
            lblEmergency.Font = new Font("Segoe UI", 14F);
            lblEmergency.Location = new Point(639, 176);
            lblEmergency.Name = "lblEmergency";
            lblEmergency.Size = new Size(164, 32);
            lblEmergency.TabIndex = 16;
            lblEmergency.Text = "Emergency : 0";
            // 
            // lblServed
            // 
            lblServed.AutoSize = true;
            lblServed.Font = new Font("Segoe UI", 14F);
            lblServed.Location = new Point(639, 223);
            lblServed.Name = "lblServed";
            lblServed.Size = new Size(119, 32);
            lblServed.TabIndex = 17;
            lblServed.Text = "Served : 0";
            lblServed.Click += lblServed_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.Maroon;
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(10, 220);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(170, 40);
            btnHistory.TabIndex = 18;
            btnHistory.Text = "Visit History";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(325, 229);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(274, 28);
            cmbType.TabIndex = 19;
            // 
            // dgvQueue
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvQueue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvQueue.DefaultCellStyle = dataGridViewCellStyle2;
            dgvQueue.Location = new Point(227, 281);
            dgvQueue.Name = "dgvQueue";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvQueue.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvQueue.RowHeadersWidth = 51;
            dgvQueue.Size = new Size(771, 320);
            dgvQueue.TabIndex = 20;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(10, 270);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(170, 40);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Firebrick;
            pnlMenu.Controls.Add(btnRegister);
            pnlMenu.Controls.Add(btnExit);
            pnlMenu.Controls.Add(btnNext);
            pnlMenu.Controls.Add(btnHistory);
            pnlMenu.Controls.Add(btnSearch);
            pnlMenu.Controls.Add(btnUndo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 80);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(190, 750);
            pnlMenu.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1352, 830);
            Controls.Add(pnlMenu);
            Controls.Add(dgvQueue);
            Controls.Add(cmbType);
            Controls.Add(lblServed);
            Controls.Add(lblEmergency);
            Controls.Add(lblWaiting);
            Controls.Add(lblRegistered);
            Controls.Add(pnHeader);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.Black;
            Name = "Form1";
            Load += Form1_Load;
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQueue).EndInit();
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtAge;
        private Button btnRegister;
        private Button btnNext;
        private Button btnUndo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSearch;
        private Panel pnHeader;
        private Label lblTitle;
        private Label lblRegistered;
        private Label lblWaiting;
        private Label lblEmergency;
        private Label lblServed;
        private Button btnHistory;
        private ComboBox cmbType;
        private DataGridView dgvQueue;
        private Button btnExit;
        private Panel pnlMenu;
    }
}
