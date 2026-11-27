namespace VotingSystemM4
{
    partial class configureCandidatesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(configureCandidatesForm));
            this.candidateNameBox = new System.Windows.Forms.TextBox();
            this.CandidateGrid = new System.Windows.Forms.DataGridView();
            this.addPBut = new System.Windows.Forms.Button();
            this.delPBut = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.clearCandidateBut = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.positionCombobox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.partylistBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.sortCandidateGridCombobox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.searchCandidateTxtBox = new System.Windows.Forms.TextBox();
            this.sortAscRB = new System.Windows.Forms.RadioButton();
            this.sortDscRB = new System.Windows.Forms.RadioButton();
            this.searchButton = new System.Windows.Forms.Button();
            this.configureCanPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.CandidateGrid)).BeginInit();
            this.configureCanPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // candidateNameBox
            // 
            this.candidateNameBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.candidateNameBox.Location = new System.Drawing.Point(151, 39);
            this.candidateNameBox.Name = "candidateNameBox";
            this.candidateNameBox.Size = new System.Drawing.Size(289, 35);
            this.candidateNameBox.TabIndex = 2;
            // 
            // CandidateGrid
            // 
            this.CandidateGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CandidateGrid.Location = new System.Drawing.Point(480, 9);
            this.CandidateGrid.Name = "CandidateGrid";
            this.CandidateGrid.ReadOnly = true;
            this.CandidateGrid.RowHeadersWidth = 62;
            this.CandidateGrid.RowTemplate.Height = 28;
            this.CandidateGrid.Size = new System.Drawing.Size(751, 781);
            this.CandidateGrid.TabIndex = 3;
            // 
            // addPBut
            // 
            this.addPBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.addPBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addPBut.ForeColor = System.Drawing.Color.Yellow;
            this.addPBut.Location = new System.Drawing.Point(224, 219);
            this.addPBut.Name = "addPBut";
            this.addPBut.Size = new System.Drawing.Size(105, 47);
            this.addPBut.TabIndex = 10;
            this.addPBut.Text = "Add";
            this.addPBut.UseVisualStyleBackColor = false;
            this.addPBut.Click += new System.EventHandler(this.addPBut_Click);
            // 
            // delPBut
            // 
            this.delPBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.delPBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delPBut.ForeColor = System.Drawing.Color.Yellow;
            this.delPBut.Location = new System.Drawing.Point(335, 219);
            this.delPBut.Name = "delPBut";
            this.delPBut.Size = new System.Drawing.Size(105, 47);
            this.delPBut.TabIndex = 14;
            this.delPBut.Text = "Remove";
            this.delPBut.UseVisualStyleBackColor = false;
            this.delPBut.Click += new System.EventHandler(this.delPBut_Click);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.Color.MidnightBlue;
            this.button15.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.ForeColor = System.Drawing.Color.Yellow;
            this.button15.Location = new System.Drawing.Point(20, 612);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(112, 84);
            this.button15.TabIndex = 36;
            this.button15.Text = "Back";
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // clearCandidateBut
            // 
            this.clearCandidateBut.BackColor = System.Drawing.Color.MidnightBlue;
            this.clearCandidateBut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearCandidateBut.ForeColor = System.Drawing.Color.Yellow;
            this.clearCandidateBut.Location = new System.Drawing.Point(154, 612);
            this.clearCandidateBut.Name = "clearCandidateBut";
            this.clearCandidateBut.Size = new System.Drawing.Size(146, 84);
            this.clearCandidateBut.TabIndex = 37;
            this.clearCandidateBut.Text = "Clear Candidates";
            this.clearCandidateBut.UseVisualStyleBackColor = false;
            this.clearCandidateBut.Click += new System.EventHandler(this.clearCandidateBut_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(70, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 27);
            this.label2.TabIndex = 39;
            this.label2.Text = "Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(49, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 27);
            this.label1.TabIndex = 40;
            this.label1.Text = "Position:";
            // 
            // positionCombobox
            // 
            this.positionCombobox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.positionCombobox.FormattingEnabled = true;
            this.positionCombobox.Items.AddRange(new object[] {
            "President",
            "Vice President",
            "Secretary",
            "Treasurer",
            "Auditor",
            "Communication Officer",
            "Procurement Officer"});
            this.positionCombobox.Location = new System.Drawing.Point(151, 97);
            this.positionCombobox.Name = "positionCombobox";
            this.positionCombobox.Size = new System.Drawing.Size(289, 35);
            this.positionCombobox.TabIndex = 41;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(47, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 27);
            this.label3.TabIndex = 42;
            this.label3.Text = "Partylist:";
            // 
            // partylistBox
            // 
            this.partylistBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partylistBox.Location = new System.Drawing.Point(151, 154);
            this.partylistBox.Name = "partylistBox";
            this.partylistBox.Size = new System.Drawing.Size(289, 35);
            this.partylistBox.TabIndex = 43;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(12, 297);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 27);
            this.label4.TabIndex = 44;
            this.label4.Text = "Sort Candidates By:";
            // 
            // sortCandidateGridCombobox
            // 
            this.sortCandidateGridCombobox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sortCandidateGridCombobox.FormattingEnabled = true;
            this.sortCandidateGridCombobox.Items.AddRange(new object[] {
            "By Candidate ID Number",
            "By Name",
            "By Position",
            "By Partylist"});
            this.sortCandidateGridCombobox.Location = new System.Drawing.Point(151, 346);
            this.sortCandidateGridCombobox.Name = "sortCandidateGridCombobox";
            this.sortCandidateGridCombobox.Size = new System.Drawing.Size(289, 35);
            this.sortCandidateGridCombobox.TabIndex = 45;
            this.sortCandidateGridCombobox.SelectedIndexChanged += new System.EventHandler(this.sortCandidateGridCombobox_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(29, 464);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 27);
            this.label5.TabIndex = 46;
            this.label5.Text = "Search Candidate:";
            // 
            // searchCandidateTxtBox
            // 
            this.searchCandidateTxtBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchCandidateTxtBox.Location = new System.Drawing.Point(17, 514);
            this.searchCandidateTxtBox.Name = "searchCandidateTxtBox";
            this.searchCandidateTxtBox.Size = new System.Drawing.Size(301, 35);
            this.searchCandidateTxtBox.TabIndex = 47;
            // 
            // sortAscRB
            // 
            this.sortAscRB.AutoSize = true;
            this.sortAscRB.BackColor = System.Drawing.Color.Transparent;
            this.sortAscRB.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sortAscRB.ForeColor = System.Drawing.Color.Yellow;
            this.sortAscRB.Location = new System.Drawing.Point(137, 409);
            this.sortAscRB.Name = "sortAscRB";
            this.sortAscRB.Size = new System.Drawing.Size(138, 31);
            this.sortAscRB.TabIndex = 48;
            this.sortAscRB.TabStop = true;
            this.sortAscRB.Text = "Ascending";
            this.sortAscRB.UseVisualStyleBackColor = false;
            this.sortAscRB.CheckedChanged += new System.EventHandler(this.sortAscRB_CheckedChanged);
            // 
            // sortDscRB
            // 
            this.sortDscRB.AutoSize = true;
            this.sortDscRB.BackColor = System.Drawing.Color.Transparent;
            this.sortDscRB.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sortDscRB.ForeColor = System.Drawing.Color.Yellow;
            this.sortDscRB.Location = new System.Drawing.Point(291, 409);
            this.sortDscRB.Name = "sortDscRB";
            this.sortDscRB.Size = new System.Drawing.Size(149, 31);
            this.sortDscRB.TabIndex = 49;
            this.sortDscRB.TabStop = true;
            this.sortDscRB.Text = "Descending";
            this.sortDscRB.UseVisualStyleBackColor = false;
            this.sortDscRB.CheckedChanged += new System.EventHandler(this.sortDscRB_CheckedChanged);
            // 
            // searchButton
            // 
            this.searchButton.BackColor = System.Drawing.Color.MidnightBlue;
            this.searchButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchButton.ForeColor = System.Drawing.Color.Yellow;
            this.searchButton.Location = new System.Drawing.Point(335, 506);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(105, 47);
            this.searchButton.TabIndex = 50;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = false;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // configureCanPanel
            // 
            this.configureCanPanel.BackColor = System.Drawing.Color.Transparent;
            this.configureCanPanel.Controls.Add(this.searchButton);
            this.configureCanPanel.Controls.Add(this.candidateNameBox);
            this.configureCanPanel.Controls.Add(this.sortDscRB);
            this.configureCanPanel.Controls.Add(this.CandidateGrid);
            this.configureCanPanel.Controls.Add(this.sortAscRB);
            this.configureCanPanel.Controls.Add(this.addPBut);
            this.configureCanPanel.Controls.Add(this.searchCandidateTxtBox);
            this.configureCanPanel.Controls.Add(this.delPBut);
            this.configureCanPanel.Controls.Add(this.label5);
            this.configureCanPanel.Controls.Add(this.button15);
            this.configureCanPanel.Controls.Add(this.sortCandidateGridCombobox);
            this.configureCanPanel.Controls.Add(this.clearCandidateBut);
            this.configureCanPanel.Controls.Add(this.label4);
            this.configureCanPanel.Controls.Add(this.label2);
            this.configureCanPanel.Controls.Add(this.partylistBox);
            this.configureCanPanel.Controls.Add(this.label1);
            this.configureCanPanel.Controls.Add(this.label3);
            this.configureCanPanel.Controls.Add(this.positionCombobox);
            this.configureCanPanel.Location = new System.Drawing.Point(12, 12);
            this.configureCanPanel.Name = "configureCanPanel";
            this.configureCanPanel.Size = new System.Drawing.Size(1243, 809);
            this.configureCanPanel.TabIndex = 51;
            // 
            // configureCandidatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1284, 853);
            this.Controls.Add(this.configureCanPanel);
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(1306, 909);
            this.Name = "configureCandidatesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configure Candidates";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.configureCandidatesForm_Load);
            this.Resize += new System.EventHandler(this.adVerForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.CandidateGrid)).EndInit();
            this.configureCanPanel.ResumeLayout(false);
            this.configureCanPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox candidateNameBox;
        private System.Windows.Forms.DataGridView CandidateGrid;
        private System.Windows.Forms.Button addPBut;
        private System.Windows.Forms.Button delPBut;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button clearCandidateBut;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox positionCombobox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox partylistBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox sortCandidateGridCombobox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox searchCandidateTxtBox;
        private System.Windows.Forms.RadioButton sortAscRB;
        private System.Windows.Forms.RadioButton sortDscRB;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Panel configureCanPanel;
    }
}