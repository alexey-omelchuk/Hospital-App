namespace ManteHos.GUI
{
    partial class AssignWorkFinal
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
            this.btnRemoveOperator = new System.Windows.Forms.Button();
            this.btnAddOperator = new System.Windows.Forms.Button();
            this.comboOperators = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.listaAsignedOperator = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.listaAsignedOperator)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRemoveOperator
            // 
            this.btnRemoveOperator.Location = new System.Drawing.Point(453, 238);
            this.btnRemoveOperator.Margin = new System.Windows.Forms.Padding(2);
            this.btnRemoveOperator.Name = "btnRemoveOperator";
            this.btnRemoveOperator.Size = new System.Drawing.Size(140, 32);
            this.btnRemoveOperator.TabIndex = 15;
            this.btnRemoveOperator.Text = "Quitar de la Orden";
            this.btnRemoveOperator.UseVisualStyleBackColor = true;
            this.btnRemoveOperator.Click += new System.EventHandler(this.btnRemoveOperator_Click);
            // 
            // btnAddOperator
            // 
            this.btnAddOperator.Location = new System.Drawing.Point(297, 238);
            this.btnAddOperator.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddOperator.Name = "btnAddOperator";
            this.btnAddOperator.Size = new System.Drawing.Size(140, 32);
            this.btnAddOperator.TabIndex = 14;
            this.btnAddOperator.Text = "Añadir a la Orden";
            this.btnAddOperator.UseVisualStyleBackColor = true;
            this.btnAddOperator.Click += new System.EventHandler(this.btnAddOperator_Click);
            // 
            // comboOperators
            // 
            this.comboOperators.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOperators.FormattingEnabled = true;
            this.comboOperators.Location = new System.Drawing.Point(149, 244);
            this.comboOperators.Margin = new System.Windows.Forms.Padding(2);
            this.comboOperators.Name = "comboOperators";
            this.comboOperators.Size = new System.Drawing.Size(131, 21);
            this.comboOperators.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 247);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "Operario a Asignar:";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(519, 308);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(74, 35);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Salir";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 17);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Operarios Asignados:";
            // 
            // listaAsignedOperator
            // 
            this.listaAsignedOperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listaAsignedOperator.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.listaAsignedOperator.Location = new System.Drawing.Point(29, 42);
            this.listaAsignedOperator.Margin = new System.Windows.Forms.Padding(2);
            this.listaAsignedOperator.Name = "listaAsignedOperator";
            this.listaAsignedOperator.ReadOnly = true;
            this.listaAsignedOperator.RowHeadersWidth = 51;
            this.listaAsignedOperator.RowTemplate.Height = 24;
            this.listaAsignedOperator.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.listaAsignedOperator.Size = new System.Drawing.Size(564, 170);
            this.listaAsignedOperator.TabIndex = 9;
            // 
            // AssignWorkFinal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 359);
            this.Controls.Add(this.btnRemoveOperator);
            this.Controls.Add(this.btnAddOperator);
            this.Controls.Add(this.comboOperators);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listaAsignedOperator);
            this.Name = "AssignWorkFinal";
            this.Text = "AssignWorkFinal";
            this.Load += new System.EventHandler(this.AssignWorkFinal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.listaAsignedOperator)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView listaAsignedOperator;
        private System.Windows.Forms.Button btnRemoveOperator;
        private System.Windows.Forms.Button btnAddOperator;
        private System.Windows.Forms.ComboBox comboOperators;
        private System.Windows.Forms.Label label2;
    }
}