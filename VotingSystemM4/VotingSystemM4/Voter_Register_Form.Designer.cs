namespace VotingSystemM4
{
    partial class Voter_Register_Form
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Voter_Register_Form));
            this.nameBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.voterGrid = new System.Windows.Forms.DataGridView();
            this.courseBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.yrSecBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.addVoterBut = new System.Windows.Forms.Button();
            this.delVoterBut = new System.Windows.Forms.Button();
            this.updateVoterBut = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.passBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.userBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.clearVoterBut = new System.Windows.Forms.Button();
            this.searchButton = new System.Windows.Forms.Button();
            this.searchVoterTxtBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.voterRegisterPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.voterGrid)).BeginInit();
            this.voterRegisterPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // nameBox
            // 
            this.nameBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameBox.Location = new System.Drawing.Point(109, 25);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(344, 35);
            this.nameBox.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(19, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 27);
            this.label2.TabIndex = 3;
            this.label2.Text = "Name:";
            // 
            // voterGrid
            // 
            this.voterGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.voterGrid.Location = new System.Drawing.Point(502, 9);
            this.voterGrid.Name = "voterGrid";
            this.voterGrid.RowHeadersWidth = 62;
            this.voterGrid.RowTemplate.Height = 28;
            this.voterGrid.Size = new System.Drawing.Size(1024, 626);
            this.voterGrid.TabIndex = 5;
            this.voterGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.voterGrid_CellClick);
            // 
            // courseBox
            // 
            this.courseBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.courseBox.Location = new System.Drawing.Point(109, 79);
            this.courseBox.Name = "courseBox";
            this.courseBox.Size = new System.Drawing.Size(344, 35);
            this.courseBox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(8, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 27);
            this.label1.TabIndex = 6;
            this.label1.Text = "Course:";
            // 
            // yrSecBox
            // 
            this.yrSecBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yrSecBox.Location = new System.Drawing.Point(109, 132);
            this.yrSecBox.Name = "yrSecBox";
            this.yrSecBox.Size = new System.Drawing.Size(344, 35);
            this.yrSecBox.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(8, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 27);
            this.label3.TabIndex = 8;
            this.label3.Text = "Yr & Sec:";
            // 
            // addVoterBut
            // 
            this.addVoterBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.addVoterBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addVoterBut.ForeColor = System.Drawing.Color.Yellow;
            this.addVoterBut.Location = new System.Drawing.Point(63, 407);
            this.addVoterBut.Name = "addVoterBut";
            this.addVoterBut.Size = new System.Drawing.Size(115, 82);
            this.addVoterBut.TabIndex = 10;
            this.addVoterBut.Text = "Add Voter";
            this.addVoterBut.UseVisualStyleBackColor = false;
            this.addVoterBut.Click += new System.EventHandler(this.addVoterBut_Click);
            // 
            // delVoterBut
            // 
            this.delVoterBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.delVoterBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delVoterBut.ForeColor = System.Drawing.Color.Yellow;
            this.delVoterBut.Location = new System.Drawing.Point(338, 407);
            this.delVoterBut.Name = "delVoterBut";
            this.delVoterBut.Size = new System.Drawing.Size(115, 82);
            this.delVoterBut.TabIndex = 11;
            this.delVoterBut.Text = "Delete Voter";
            this.delVoterBut.UseVisualStyleBackColor = false;
            this.delVoterBut.Click += new System.EventHandler(this.delVoterBut_Click);
            // 
            // updateVoterBut
            // 
            this.updateVoterBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.updateVoterBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateVoterBut.ForeColor = System.Drawing.Color.Yellow;
            this.updateVoterBut.Location = new System.Drawing.Point(201, 407);
            this.updateVoterBut.Name = "updateVoterBut";
            this.updateVoterBut.Size = new System.Drawing.Size(115, 82);
            this.updateVoterBut.TabIndex = 12;
            this.updateVoterBut.Text = "Update Voter";
            this.updateVoterBut.UseVisualStyleBackColor = false;
            this.updateVoterBut.Click += new System.EventHandler(this.updateVoterBut_Click);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.Color.MidnightBlue;
            this.button15.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.ForeColor = System.Drawing.Color.Yellow;
            this.button15.Location = new System.Drawing.Point(10, 691);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(112, 78);
            this.button15.TabIndex = 37;
            this.button15.Text = "Back";
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // passBox
            // 
            this.passBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passBox.Location = new System.Drawing.Point(109, 334);
            this.passBox.Name = "passBox";
            this.passBox.Size = new System.Drawing.Size(344, 35);
            this.passBox.TabIndex = 41;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(12, 283);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 27);
            this.label4.TabIndex = 40;
            this.label4.Text = "Password:";
            // 
            // userBox
            // 
            this.userBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userBox.Location = new System.Drawing.Point(109, 228);
            this.userBox.Name = "userBox";
            this.userBox.Size = new System.Drawing.Size(344, 35);
            this.userBox.TabIndex = 39;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(8, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 27);
            this.label5.TabIndex = 38;
            this.label5.Text = "Username:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clearVoterBut
            // 
            this.clearVoterBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.clearVoterBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearVoterBut.ForeColor = System.Drawing.Color.Yellow;
            this.clearVoterBut.Location = new System.Drawing.Point(148, 691);
            this.clearVoterBut.Name = "clearVoterBut";
            this.clearVoterBut.Size = new System.Drawing.Size(112, 78);
            this.clearVoterBut.TabIndex = 42;
            this.clearVoterBut.Text = "Clear Voters";
            this.clearVoterBut.UseVisualStyleBackColor = false;
            this.clearVoterBut.Click += new System.EventHandler(this.clearVoterBut_Click);
            // 
            // searchButton
            // 
            this.searchButton.BackColor = System.Drawing.Color.MidnightBlue;
            this.searchButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchButton.ForeColor = System.Drawing.Color.Yellow;
            this.searchButton.Location = new System.Drawing.Point(348, 593);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(105, 47);
            this.searchButton.TabIndex = 53;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = false;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // searchVoterTxtBox
            // 
            this.searchVoterTxtBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchVoterTxtBox.Location = new System.Drawing.Point(24, 600);
            this.searchVoterTxtBox.Name = "searchVoterTxtBox";
            this.searchVoterTxtBox.Size = new System.Drawing.Size(301, 35);
            this.searchVoterTxtBox.TabIndex = 52;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Yellow;
            this.label6.Location = new System.Drawing.Point(8, 547);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 27);
            this.label6.TabIndex = 51;
            this.label6.Text = "Search Voter:";
            // 
            // voterRegisterPanel
            // 
            this.voterRegisterPanel.BackColor = System.Drawing.Color.Transparent;
            this.voterRegisterPanel.Controls.Add(this.searchButton);
            this.voterRegisterPanel.Controls.Add(this.courseBox);
            this.voterRegisterPanel.Controls.Add(this.searchVoterTxtBox);
            this.voterRegisterPanel.Controls.Add(this.label2);
            this.voterRegisterPanel.Controls.Add(this.label6);
            this.voterRegisterPanel.Controls.Add(this.nameBox);
            this.voterRegisterPanel.Controls.Add(this.clearVoterBut);
            this.voterRegisterPanel.Controls.Add(this.voterGrid);
            this.voterRegisterPanel.Controls.Add(this.passBox);
            this.voterRegisterPanel.Controls.Add(this.label1);
            this.voterRegisterPanel.Controls.Add(this.label4);
            this.voterRegisterPanel.Controls.Add(this.label3);
            this.voterRegisterPanel.Controls.Add(this.userBox);
            this.voterRegisterPanel.Controls.Add(this.yrSecBox);
            this.voterRegisterPanel.Controls.Add(this.label5);
            this.voterRegisterPanel.Controls.Add(this.addVoterBut);
            this.voterRegisterPanel.Controls.Add(this.button15);
            this.voterRegisterPanel.Controls.Add(this.delVoterBut);
            this.voterRegisterPanel.Controls.Add(this.updateVoterBut);
            this.voterRegisterPanel.Location = new System.Drawing.Point(12, 12);
            this.voterRegisterPanel.Name = "voterRegisterPanel";
            this.voterRegisterPanel.Size = new System.Drawing.Size(1537, 780);
            this.voterRegisterPanel.TabIndex = 54;
            // 
            // Voter_Register_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1561, 804);
            this.Controls.Add(this.voterRegisterPanel);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1284, 860);
            this.Name = "Voter_Register_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Voter Registration";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Voter_Register_Form_Load);
            this.Resize += new System.EventHandler(this.Voter_Register_Form_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.voterGrid)).EndInit();
            this.voterRegisterPanel.ResumeLayout(false);
            this.voterRegisterPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView voterGrid;
        private System.Windows.Forms.TextBox courseBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox yrSecBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button addVoterBut;
        private System.Windows.Forms.Button delVoterBut;
        private System.Windows.Forms.Button updateVoterBut;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.TextBox passBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox userBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button clearVoterBut;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.TextBox searchVoterTxtBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel voterRegisterPanel;
    }
}