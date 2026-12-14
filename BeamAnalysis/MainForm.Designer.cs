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
            lengthBox = new System.Windows.Forms.TextBox();
            lengthBox.Name = "lengthBox";
            widthBox = new System.Windows.Forms.TextBox();
            widthBox.Name = "widthBox";
            heightBox = new System.Windows.Forms.TextBox();
            heightBox.Name = "heightBox";
            forceBox = new System.Windows.Forms.TextBox();
            forceBox.Name = "forceBox";
            materialBox = new System.Windows.Forms.ComboBox();
            materialBox.Name = "materialBox";
            addButton = new System.Windows.Forms.Button();
            addButton.Name = "addButton";
            clearButton = new System.Windows.Forms.Button();
            clearButton.Name = "clearButton";
            resultsGrid = new System.Windows.Forms.DataGridView();
            resultsGrid.Name = "resultsGrid";
            titleLabel = new System.Windows.Forms.Label();
            titleLabel.Name = "titleLabel";
            lengthLabel = new System.Windows.Forms.Label();
            lengthLabel.Name = "lengthLabel";
            widthLabel = new System.Windows.Forms.Label();
            widthLabel.Name = "widthLabel";
            heightLabel = new System.Windows.Forms.Label();
            heightLabel.Name = "heightLabel";
            forceLabel = new System.Windows.Forms.Label();
            forceLabel.Name = "forceLabel";
            materialLabel = new System.Windows.Forms.Label();
            materialLabel.Name = "materialLabel";
            noteLabel = new System.Windows.Forms.Label();
            noteLabel.Name = "noteLabel";
            positionLabel = new System.Windows.Forms.Label();
            positionBox = new System.Windows.Forms.TextBox();
            pointButton = new System.Windows.Forms.Button();
            pointResultsLabel = new System.Windows.Forms.Label();
            graphPanel = new System.Windows.Forms.Panel();
            designColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            designColumn.Name = "designColumn";
            materialColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            materialColumn.Name = "materialColumn";
            lengthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lengthColumn.Name = "lengthColumn";
            widthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            widthColumn.Name = "widthColumn";
            heightColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            heightColumn.Name = "heightColumn";
            forceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            forceColumn.Name = "forceColumn";
            stressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            stressColumn.Name = "stressColumn";
            deflectionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            deflectionColumn.Name = "deflectionColumn";
            safetyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            safetyColumn.Name = "safetyColumn";
            ((System.ComponentModel.ISupportInitialize)resultsGrid).BeginInit();
            SuspendLayout();

            titleLabel.AutoSize = true;
            titleLabel.Location = new System.Drawing.Point(16, 15);
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            titleLabel.Text = "Cantilever Beam - Rectangular Section / Tip Load";

            lengthLabel.AutoSize = true;
            lengthLabel.Location = new System.Drawing.Point(16, 52);
            lengthLabel.Text = "Length (mm)";
            lengthBox.Location = new System.Drawing.Point(16, 72);
            lengthBox.Size = new System.Drawing.Size(110, 23);
            lengthBox.Text = "1000";
            lengthBox.TabIndex = 0;

            widthLabel.AutoSize = true;
            widthLabel.Location = new System.Drawing.Point(143, 52);
            widthLabel.Text = "Width (mm)";
            widthBox.Location = new System.Drawing.Point(143, 72);
            widthBox.Size = new System.Drawing.Size(110, 23);
            widthBox.Text = "30";
            widthBox.TabIndex = 1;

            heightLabel.AutoSize = true;
            heightLabel.Location = new System.Drawing.Point(270, 52);
            heightLabel.Text = "Height (mm)";
            heightBox.Location = new System.Drawing.Point(270, 72);
            heightBox.Size = new System.Drawing.Size(110, 23);
            heightBox.Text = "50";
            heightBox.TabIndex = 2;

            forceLabel.AutoSize = true;
            forceLabel.Location = new System.Drawing.Point(397, 52);
            forceLabel.Text = "Force (N)";
            forceBox.Location = new System.Drawing.Point(397, 72);
            forceBox.Size = new System.Drawing.Size(110, 23);
            forceBox.Text = "100";
            forceBox.TabIndex = 3;

            materialLabel.AutoSize = true;
            materialLabel.Location = new System.Drawing.Point(524, 52);
            materialLabel.Text = "Material";
            materialBox.Location = new System.Drawing.Point(524, 72);
            materialBox.Size = new System.Drawing.Size(190, 23);
            materialBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            materialBox.TabIndex = 4;

            addButton.Location = new System.Drawing.Point(16, 111);
            addButton.Size = new System.Drawing.Size(145, 30);
            addButton.Text = "Calculate and Add";
            addButton.TabIndex = 5;
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;

            clearButton.Location = new System.Drawing.Point(172, 111);
            clearButton.Size = new System.Drawing.Size(110, 30);
            clearButton.Text = "Clear Results";
            clearButton.TabIndex = 6;
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += ClearButton_Click;

            designColumn.HeaderText = "Design";
            designColumn.FillWeight = 55F;
            materialColumn.HeaderText = "Material";
            materialColumn.FillWeight = 170F;
            lengthColumn.HeaderText = "Length (mm)";
            widthColumn.HeaderText = "Width (mm)";
            heightColumn.HeaderText = "Height (mm)";
            forceColumn.HeaderText = "Force (N)";
            stressColumn.HeaderText = "Max Stress (MPa)";
            stressColumn.DefaultCellStyle.Format = "G5";
            deflectionColumn.HeaderText = "Max Deflection (mm)";
            deflectionColumn.DefaultCellStyle.Format = "G5";
            safetyColumn.HeaderText = "Factor of Safety";

            resultsGrid.Location = new System.Drawing.Point(16, 155);
            resultsGrid.Size = new System.Drawing.Size(968, 165);
            resultsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            resultsGrid.AllowUserToAddRows = false;
            resultsGrid.AllowUserToDeleteRows = false;
            resultsGrid.ReadOnly = true;
            resultsGrid.RowHeadersVisible = false;
            resultsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            resultsGrid.ColumnHeadersHeight = 42;
            resultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            resultsGrid.Columns.AddRange(designColumn, materialColumn, lengthColumn,
                widthColumn, heightColumn, forceColumn, stressColumn, deflectionColumn, safetyColumn);
            resultsGrid.TabIndex = 7;
            resultsGrid.MultiSelect = false;
            resultsGrid.SelectionChanged += ResultsGrid_SelectionChanged;

            positionLabel.Name = "positionLabel";
            positionLabel.AutoSize = true;
            positionLabel.Location = new System.Drawing.Point(16, 337);
            positionLabel.Text = "Position from fixed end (mm):";

            positionBox.Name = "positionBox";
            positionBox.Location = new System.Drawing.Point(201, 333);
            positionBox.Size = new System.Drawing.Size(110, 23);
            positionBox.TabIndex = 8;
            positionBox.Enabled = false;
            positionBox.TextChanged += PositionBox_TextChanged;

            pointButton.Name = "pointButton";
            pointButton.Location = new System.Drawing.Point(322, 330);
            pointButton.Size = new System.Drawing.Size(128, 29);
            pointButton.Text = "Calculate at Point";
            pointButton.TabIndex = 9;
            pointButton.Enabled = false;
            pointButton.UseVisualStyleBackColor = true;
            pointButton.Click += PointButton_Click;

            pointResultsLabel.Name = "pointResultsLabel";
            pointResultsLabel.AutoSize = true;
            pointResultsLabel.Location = new System.Drawing.Point(16, 369);
            pointResultsLabel.Text = "Select a design to view its graphs.";

            graphPanel.Name = "graphPanel";
            graphPanel.Location = new System.Drawing.Point(16, 393);
            graphPanel.Size = new System.Drawing.Size(968, 242);
            graphPanel.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            graphPanel.BackColor = System.Drawing.Color.White;
            graphPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            graphPanel.Paint += GraphPanel_Paint;
            graphPanel.Resize += GraphPanel_Resize;

            noteLabel.AutoSize = true;
            noteLabel.Location = new System.Drawing.Point(16, 648);
            noteLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            noteLabel.Text = "Linear elastic, small-deflection model. Factor of safety is based on bending yield only. N/A = zero load.";

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Font = new System.Drawing.Font("Segoe UI", 9F);
            ClientSize = new System.Drawing.Size(1000, 680);
            MinimumSize = new System.Drawing.Size(900, 650);
            Controls.AddRange(new System.Windows.Forms.Control[] { titleLabel, lengthLabel,
                lengthBox, widthLabel, widthBox, heightLabel, heightBox, forceLabel, forceBox,
                materialLabel, materialBox, addButton, clearButton, resultsGrid,
                positionLabel, positionBox, pointButton, pointResultsLabel, graphPanel, noteLabel });
            AcceptButton = addButton;
            Name = "MainForm";
            Text = "Beam Analysis";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)resultsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
