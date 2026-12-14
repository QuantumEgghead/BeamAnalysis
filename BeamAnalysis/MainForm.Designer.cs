namespace BeamAnalysis
{
    partial class MainForm
    {
        private System.Windows.Forms.TextBox lengthBox;
        private System.Windows.Forms.TextBox widthBox;
        private System.Windows.Forms.TextBox heightBox;
        private System.Windows.Forms.TextBox forceBox;
        private System.Windows.Forms.ComboBox materialBox;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.DataGridView resultsGrid;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label lengthLabel;
        private System.Windows.Forms.Label widthLabel;
        private System.Windows.Forms.Label heightLabel;
        private System.Windows.Forms.Label forceLabel;
        private System.Windows.Forms.Label materialLabel;
        private System.Windows.Forms.Label noteLabel;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.TextBox positionBox;
        private System.Windows.Forms.Button pointButton;
        private System.Windows.Forms.Label pointResultsLabel;
        private System.Windows.Forms.Panel graphPanel;
        private System.Windows.Forms.DataGridViewTextBoxColumn designColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn materialColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lengthColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn widthColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn heightColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn forceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deflectionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn safetyColumn;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            lengthBox = new System.Windows.Forms.TextBox();
            widthBox = new System.Windows.Forms.TextBox();
            heightBox = new System.Windows.Forms.TextBox();
            forceBox = new System.Windows.Forms.TextBox();
            materialBox = new System.Windows.Forms.ComboBox();
            addButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();
            resultsGrid = new System.Windows.Forms.DataGridView();
            designColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            materialColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lengthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            widthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            heightColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            forceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            stressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            deflectionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            safetyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            titleLabel = new System.Windows.Forms.Label();
            lengthLabel = new System.Windows.Forms.Label();
            widthLabel = new System.Windows.Forms.Label();
            heightLabel = new System.Windows.Forms.Label();
            forceLabel = new System.Windows.Forms.Label();
            materialLabel = new System.Windows.Forms.Label();
            noteLabel = new System.Windows.Forms.Label();
            positionLabel = new System.Windows.Forms.Label();
            positionBox = new System.Windows.Forms.TextBox();
            pointButton = new System.Windows.Forms.Button();
            pointResultsLabel = new System.Windows.Forms.Label();
            graphPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)resultsGrid).BeginInit();
            SuspendLayout();
            // 
            // lengthBox
            // 
            lengthBox.Location = new System.Drawing.Point(16, 72);
            lengthBox.Name = "lengthBox";
            lengthBox.Size = new System.Drawing.Size(110, 23);
            lengthBox.TabIndex = 0;
            lengthBox.Text = "1000";
            // 
            // widthBox
            // 
            widthBox.Location = new System.Drawing.Point(143, 72);
            widthBox.Name = "widthBox";
            widthBox.Size = new System.Drawing.Size(110, 23);
            widthBox.TabIndex = 1;
            widthBox.Text = "30";
            // 
            // heightBox
            // 
            heightBox.Location = new System.Drawing.Point(270, 72);
            heightBox.Name = "heightBox";
            heightBox.Size = new System.Drawing.Size(110, 23);
            heightBox.TabIndex = 2;
            heightBox.Text = "50";
            // 
            // forceBox
            // 
            forceBox.Location = new System.Drawing.Point(397, 72);
            forceBox.Name = "forceBox";
            forceBox.Size = new System.Drawing.Size(110, 23);
            forceBox.TabIndex = 3;
            forceBox.Text = "100";
            // 
            // materialBox
            // 
            materialBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            materialBox.Location = new System.Drawing.Point(524, 72);
            materialBox.Name = "materialBox";
            materialBox.Size = new System.Drawing.Size(190, 23);
            materialBox.TabIndex = 4;
            // 
            // addButton
            // 
            addButton.Location = new System.Drawing.Point(16, 111);
            addButton.Name = "addButton";
            addButton.Size = new System.Drawing.Size(145, 30);
            addButton.TabIndex = 5;
            addButton.Text = "Calculate and Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new System.Drawing.Point(172, 111);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(110, 30);
            clearButton.TabIndex = 6;
            clearButton.Text = "Clear Results";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += ClearButton_Click;
            // 
            // resultsGrid
            // 
            resultsGrid.AllowUserToAddRows = false;
            resultsGrid.AllowUserToDeleteRows = false;
            resultsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            resultsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            resultsGrid.ColumnHeadersHeight = 42;
            resultsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { designColumn, materialColumn, lengthColumn, widthColumn, heightColumn, forceColumn, stressColumn, deflectionColumn, safetyColumn });
            resultsGrid.Location = new System.Drawing.Point(16, 155);
            resultsGrid.MultiSelect = false;
            resultsGrid.Name = "resultsGrid";
            resultsGrid.ReadOnly = true;
            resultsGrid.RowHeadersVisible = false;
            resultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            resultsGrid.Size = new System.Drawing.Size(968, 165);
            resultsGrid.TabIndex = 7;
            resultsGrid.SelectionChanged += ResultsGrid_SelectionChanged;
            // 
            // designColumn
            // 
            designColumn.FillWeight = 55F;
            designColumn.HeaderText = "Design";
            designColumn.Name = "designColumn";
            designColumn.ReadOnly = true;
            // 
            // materialColumn
            // 
            materialColumn.FillWeight = 170F;
            materialColumn.HeaderText = "Material";
            materialColumn.Name = "materialColumn";
            materialColumn.ReadOnly = true;
            // 
            // lengthColumn
            // 
            lengthColumn.HeaderText = "Length (mm)";
            lengthColumn.Name = "lengthColumn";
            lengthColumn.ReadOnly = true;
            // 
            // widthColumn
            // 
            widthColumn.HeaderText = "Width (mm)";
            widthColumn.Name = "widthColumn";
            widthColumn.ReadOnly = true;
            // 
            // heightColumn
            // 
            heightColumn.HeaderText = "Height (mm)";
            heightColumn.Name = "heightColumn";
            heightColumn.ReadOnly = true;
            // 
            // forceColumn
            // 
            forceColumn.HeaderText = "Force (N)";
            forceColumn.Name = "forceColumn";
            forceColumn.ReadOnly = true;
            // 
            // stressColumn
            // 
            dataGridViewCellStyle1.Format = "G5";
            stressColumn.DefaultCellStyle = dataGridViewCellStyle1;
            stressColumn.HeaderText = "Max Stress (MPa)";
            stressColumn.Name = "stressColumn";
            stressColumn.ReadOnly = true;
            // 
            // deflectionColumn
            // 
            dataGridViewCellStyle2.Format = "G5";
            deflectionColumn.DefaultCellStyle = dataGridViewCellStyle2;
            deflectionColumn.HeaderText = "Max Deflection (mm)";
            deflectionColumn.Name = "deflectionColumn";
            deflectionColumn.ReadOnly = true;
            // 
            // safetyColumn
            // 
            safetyColumn.HeaderText = "Factor of Safety";
            safetyColumn.Name = "safetyColumn";
            safetyColumn.ReadOnly = true;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            titleLabel.Location = new System.Drawing.Point(16, 15);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new System.Drawing.Size(382, 21);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Cantilever Beam - Rectangular Section / Tip Load";
            // 
            // lengthLabel
            // 
            lengthLabel.AutoSize = true;
            lengthLabel.Location = new System.Drawing.Point(16, 52);
            lengthLabel.Name = "lengthLabel";
            lengthLabel.Size = new System.Drawing.Size(77, 15);
            lengthLabel.TabIndex = 1;
            lengthLabel.Text = "Length (mm)";
            // 
            // widthLabel
            // 
            widthLabel.AutoSize = true;
            widthLabel.Location = new System.Drawing.Point(143, 52);
            widthLabel.Name = "widthLabel";
            widthLabel.Size = new System.Drawing.Size(72, 15);
            widthLabel.TabIndex = 2;
            widthLabel.Text = "Width (mm)";
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Location = new System.Drawing.Point(270, 52);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new System.Drawing.Size(76, 15);
            heightLabel.TabIndex = 3;
            heightLabel.Text = "Height (mm)";
            // 
            // forceLabel
            // 
            forceLabel.AutoSize = true;
            forceLabel.Location = new System.Drawing.Point(397, 52);
            forceLabel.Name = "forceLabel";
            forceLabel.Size = new System.Drawing.Size(56, 15);
            forceLabel.TabIndex = 4;
            forceLabel.Text = "Force (N)";
            // 
            // materialLabel
            // 
            materialLabel.AutoSize = true;
            materialLabel.Location = new System.Drawing.Point(524, 52);
            materialLabel.Name = "materialLabel";
            materialLabel.Size = new System.Drawing.Size(50, 15);
            materialLabel.TabIndex = 5;
            materialLabel.Text = "Material";
            // 
            // noteLabel
            // 
            noteLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            noteLabel.AutoSize = true;
            noteLabel.Location = new System.Drawing.Point(16, 648);
            noteLabel.Name = "noteLabel";
            noteLabel.Size = new System.Drawing.Size(547, 15);
            noteLabel.TabIndex = 12;
            noteLabel.Text = "Linear elastic, small-deflection model. Factor of safety is based on bending yield only. N/A = zero load.";
            // 
            // positionLabel
            // 
            positionLabel.AutoSize = true;
            positionLabel.Location = new System.Drawing.Point(16, 337);
            positionLabel.Name = "positionLabel";
            positionLabel.Size = new System.Drawing.Size(166, 15);
            positionLabel.TabIndex = 8;
            positionLabel.Text = "Position from fixed end (mm):";
            // 
            // positionBox
            // 
            positionBox.Enabled = false;
            positionBox.Location = new System.Drawing.Point(201, 333);
            positionBox.Name = "positionBox";
            positionBox.Size = new System.Drawing.Size(110, 23);
            positionBox.TabIndex = 8;
            positionBox.TextChanged += PositionBox_TextChanged;
            // 
            // pointButton
            // 
            pointButton.Enabled = false;
            pointButton.Location = new System.Drawing.Point(322, 330);
            pointButton.Name = "pointButton";
            pointButton.Size = new System.Drawing.Size(128, 29);
            pointButton.TabIndex = 9;
            pointButton.Text = "Calculate at Point";
            pointButton.UseVisualStyleBackColor = true;
            pointButton.Click += PointButton_Click;
            // 
            // pointResultsLabel
            // 
            pointResultsLabel.AutoSize = true;
            pointResultsLabel.Location = new System.Drawing.Point(16, 369);
            pointResultsLabel.Name = "pointResultsLabel";
            pointResultsLabel.Size = new System.Drawing.Size(183, 15);
            pointResultsLabel.TabIndex = 10;
            pointResultsLabel.Text = "Select a design to view its graphs.";
            // 
            // graphPanel
            // 
            graphPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            graphPanel.BackColor = System.Drawing.Color.White;
            graphPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            graphPanel.Location = new System.Drawing.Point(16, 393);
            graphPanel.Name = "graphPanel";
            graphPanel.Size = new System.Drawing.Size(968, 242);
            graphPanel.TabIndex = 11;
            graphPanel.Paint += GraphPanel_Paint;
            graphPanel.Resize += GraphPanel_Resize;
            // 
            // MainForm
            // 
            AcceptButton = addButton;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 680);
            Controls.Add(titleLabel);
            Controls.Add(lengthLabel);
            Controls.Add(lengthBox);
            Controls.Add(widthLabel);
            Controls.Add(widthBox);
            Controls.Add(heightLabel);
            Controls.Add(heightBox);
            Controls.Add(forceLabel);
            Controls.Add(forceBox);
            Controls.Add(materialLabel);
            Controls.Add(materialBox);
            Controls.Add(addButton);
            Controls.Add(clearButton);
            Controls.Add(resultsGrid);
            Controls.Add(positionLabel);
            Controls.Add(positionBox);
            Controls.Add(pointButton);
            Controls.Add(pointResultsLabel);
            Controls.Add(graphPanel);
            Controls.Add(noteLabel);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            MinimumSize = new System.Drawing.Size(900, 650);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Beam Analysis Application";
            ((System.ComponentModel.ISupportInitialize)resultsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}