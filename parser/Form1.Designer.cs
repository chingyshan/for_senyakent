namespace HolstedMetricsAnalyzer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCodeInput;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.DataGridView dgvOperators;
        private System.Windows.Forms.DataGridView dgvOperands;
        private System.Windows.Forms.RichTextBox rtbResults;  // Изменено с Label на RichTextBox
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabOperators;
        private System.Windows.Forms.TabPage tabOperands;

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
            this.txtCodeInput = new System.Windows.Forms.TextBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabOperators = new System.Windows.Forms.TabPage();
            this.tabOperands = new System.Windows.Forms.TabPage();
            this.dgvOperators = new System.Windows.Forms.DataGridView();
            this.dgvOperands = new System.Windows.Forms.DataGridView();
            this.rtbResults = new System.Windows.Forms.RichTextBox();  // Изменено
            this.tabControl.SuspendLayout();
            this.tabOperators.SuspendLayout();
            this.tabOperands.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperators)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperands)).BeginInit();
            this.SuspendLayout();

            // txtCodeInput
            this.txtCodeInput.Location = new System.Drawing.Point(12, 12);
            this.txtCodeInput.Multiline = true;
            this.txtCodeInput.Name = "txtCodeInput";
            this.txtCodeInput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCodeInput.Size = new System.Drawing.Size(960, 200);
            this.txtCodeInput.TabIndex = 0;
            this.txtCodeInput.Text = "// Вставьте код на Go здесь...";
            this.txtCodeInput.Font = new System.Drawing.Font("Consolas", 10F);

            // btnAnalyze
            this.btnAnalyze.Location = new System.Drawing.Point(12, 220);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(200, 30);
            this.btnAnalyze.TabIndex = 1;
            this.btnAnalyze.Text = "Анализировать код";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);

            // tabControl
            this.tabControl.Controls.Add(this.tabOperators);
            this.tabControl.Controls.Add(this.tabOperands);
            this.tabControl.Location = new System.Drawing.Point(12, 260);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(960, 300);
            this.tabControl.TabIndex = 2;

            // tabOperators
            this.tabOperators.Controls.Add(this.dgvOperators);
            this.tabOperators.Location = new System.Drawing.Point(4, 24);
            this.tabOperators.Name = "tabOperators";
            this.tabOperators.Padding = new System.Windows.Forms.Padding(3);
            this.tabOperators.Size = new System.Drawing.Size(952, 272);
            this.tabOperators.TabIndex = 0;
            this.tabOperators.Text = "Операторы";
            this.tabOperators.UseVisualStyleBackColor = true;

            // tabOperands
            this.tabOperands.Controls.Add(this.dgvOperands);
            this.tabOperands.Location = new System.Drawing.Point(4, 24);
            this.tabOperands.Name = "tabOperands";
            this.tabOperands.Padding = new System.Windows.Forms.Padding(3);
            this.tabOperands.Size = new System.Drawing.Size(952, 272);
            this.tabOperands.TabIndex = 1;
            this.tabOperands.Text = "Операнды";
            this.tabOperands.UseVisualStyleBackColor = true;

            // dgvOperators
            this.dgvOperators.AllowUserToAddRows = false;
            this.dgvOperators.AllowUserToDeleteRows = false;
            this.dgvOperators.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOperators.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOperators.Location = new System.Drawing.Point(3, 3);
            this.dgvOperators.Name = "dgvOperators";
            this.dgvOperators.ReadOnly = true;
            this.dgvOperators.Size = new System.Drawing.Size(946, 266);
            this.dgvOperators.TabIndex = 0;
            this.dgvOperators.Columns.Add("Operator", "Оператор");
            this.dgvOperators.Columns.Add("Count", "Количество");
            this.dgvOperators.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // dgvOperands
            this.dgvOperands.AllowUserToAddRows = false;
            this.dgvOperands.AllowUserToDeleteRows = false;
            this.dgvOperands.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOperands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOperands.Location = new System.Drawing.Point(3, 3);
            this.dgvOperands.Name = "dgvOperands";
            this.dgvOperands.ReadOnly = true;
            this.dgvOperands.Size = new System.Drawing.Size(946, 266);
            this.dgvOperands.TabIndex = 1;
            this.dgvOperands.Columns.Add("Operand", "Операнд");
            this.dgvOperands.Columns.Add("Count", "Количество");
            this.dgvOperands.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // rtbResults (изменено с lblResults)
            this.rtbResults.Location = new System.Drawing.Point(12, 570);
            this.rtbResults.Name = "rtbResults";
            this.rtbResults.Size = new System.Drawing.Size(960, 120); // Увеличил высоту
            this.rtbResults.TabIndex = 3;
            this.rtbResults.Text = "Результаты анализа будут отображены здесь...";
            this.rtbResults.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbResults.ReadOnly = true;
            this.rtbResults.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbResults.WordWrap = true;
            this.rtbResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 710); // Немного увеличил высоту
            this.Controls.Add(this.rtbResults);  // Изменено
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.txtCodeInput);
            this.Name = "Form1";
            this.Text = "Анализатор метрик Холстеда для Go";
            this.tabControl.ResumeLayout(false);
            this.tabOperators.ResumeLayout(false);
            this.tabOperands.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperators)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperands)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}