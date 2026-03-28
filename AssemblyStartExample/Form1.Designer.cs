namespace AssemblyStartExample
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
            dgvPrograms = new DataGridView();
            groupBox1 = new GroupBox();
            lblStatus = new Label();
            lblCount = new Label();
            lblPath = new Label();
            lblName = new Label();
            btnStart = new Button();
            btnEnd = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPrograms
            // 
            dgvPrograms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrograms.Location = new Point(77, 59);
            dgvPrograms.Name = "dgvPrograms";
            dgvPrograms.RowHeadersWidth = 51;
            dgvPrograms.Size = new Size(302, 263);
            dgvPrograms.TabIndex = 0;
            dgvPrograms.CellClick += dgvPrograms_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(lblCount);
            groupBox1.Controls.Add(lblPath);
            groupBox1.Controls.Add(lblName);
            groupBox1.Location = new Point(400, 59);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(255, 218);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "[Process Info]";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 140);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "label4";
            lblStatus.Click += label4_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(15, 102);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(50, 20);
            lblCount.TabIndex = 2;
            lblCount.Text = "label3";
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(15, 67);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(50, 20);
            lblPath.TabIndex = 1;
            lblPath.Text = "label2";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 33);
            lblName.Name = "lblName";
            lblName.Size = new Size(50, 20);
            lblName.TabIndex = 0;
            lblName.Text = "label1";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(400, 283);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(83, 29);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnEnd
            // 
            btnEnd.Location = new Point(579, 283);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(76, 29);
            btnEnd.TabIndex = 3;
            btnEnd.Text = "End";
            btnEnd.UseVisualStyleBackColor = true;
            btnEnd.Click += btnEnd_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(489, 283);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(84, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAdd);
            Controls.Add(btnEnd);
            Controls.Add(btnStart);
            Controls.Add(groupBox1);
            Controls.Add(dgvPrograms);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPrograms).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPrograms;
        private GroupBox groupBox1;
        private Label lblStatus;
        private Label lblCount;
        private Label lblPath;
        private Label lblName;
        private Button btnStart;
        private Button btnEnd;
        private Button btnAdd;
    }
}
