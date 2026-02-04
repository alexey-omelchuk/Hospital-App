namespace ManteHos.GUI
{
    partial class AssignWorkOrderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AssignWorkOrderForm));
            this.btnClose = new System.Windows.Forms.Button();
            this.gridIncidents = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnViewOperators = new System.Windows.Forms.Button();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.labelDepartamento = new System.Windows.Forms.Label();
            this.txtDepartamento = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnFinishAssignment = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridIncidents)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(1019, 388);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(99, 43);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Salir";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gridIncidents
            // 
            this.gridIncidents.AllowUserToAddRows = false;
            this.gridIncidents.AllowUserToDeleteRows = false;
            this.gridIncidents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridIncidents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridIncidents.Location = new System.Drawing.Point(76, 255);
            this.gridIncidents.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gridIncidents.MultiSelect = false;
            this.gridIncidents.Name = "gridIncidents";
            this.gridIncidents.ReadOnly = true;
            this.gridIncidents.RowHeadersWidth = 51;
            this.gridIncidents.RowTemplate.Height = 24;
            this.gridIncidents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridIncidents.Size = new System.Drawing.Size(1041, 114);
            this.gridIncidents.TabIndex = 1;
            this.gridIncidents.SelectionChanged += new System.EventHandler(this.gridIncidents_SelectionChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Incidencia Asignable:";
            // 
            // btnViewOperators
            // 
            this.btnViewOperators.Location = new System.Drawing.Point(76, 388);
            this.btnViewOperators.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewOperators.Name = "btnViewOperators";
            this.btnViewOperators.Size = new System.Drawing.Size(187, 39);
            this.btnViewOperators.TabIndex = 15;
            this.btnViewOperators.Text = "Ver Operarios";
            this.btnViewOperators.UseVisualStyleBackColor = true;
            this.btnViewOperators.Click += new System.EventHandler(this.btnViewOperators_Click);
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(665, 92);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ReadOnly = true;
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDescripcion.Size = new System.Drawing.Size(451, 95);
            this.txtDescripcion.TabIndex = 16;
            // 
            // labelDepartamento
            // 
            this.labelDepartamento.AutoSize = true;
            this.labelDepartamento.Location = new System.Drawing.Point(72, 74);
            this.labelDepartamento.Name = "labelDepartamento";
            this.labelDepartamento.Size = new System.Drawing.Size(0, 16);
            this.labelDepartamento.TabIndex = 19;
            // 
            // txtDepartamento
            // 
            this.txtDepartamento.Location = new System.Drawing.Point(76, 92);
            this.txtDepartamento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDepartamento.Multiline = true;
            this.txtDepartamento.Name = "txtDepartamento";
            this.txtDepartamento.ReadOnly = true;
            this.txtDepartamento.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDepartamento.Size = new System.Drawing.Size(451, 95);
            this.txtDepartamento.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(75, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 16);
            this.label3.TabIndex = 20;
            this.label3.Text = "Datos adicionales de la incidencia:";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(665, 64);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(452, 28);
            this.button2.TabIndex = 21;
            this.button2.Text = "Descripción de la incidencia";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(76, 64);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(452, 28);
            this.button1.TabIndex = 22;
            this.button1.Text = "Departamento / Ubicación de la incidencia";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnFinishAssignment
            // 
            this.btnFinishAssignment.Location = new System.Drawing.Point(319, 388);
            this.btnFinishAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFinishAssignment.Name = "btnFinishAssignment";
            this.btnFinishAssignment.Size = new System.Drawing.Size(187, 39);
            this.btnFinishAssignment.TabIndex = 23;
            this.btnFinishAssignment.Text = "Guardar Orden";
            this.btnFinishAssignment.UseVisualStyleBackColor = true;
            this.btnFinishAssignment.Click += new System.EventHandler(this.btnFinishAssignment_Click);
            // 
            // AssignWorkOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1188, 463);
            this.Controls.Add(this.btnFinishAssignment);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelDepartamento);
            this.Controls.Add(this.txtDepartamento);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.btnViewOperators);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gridIncidents);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AssignWorkOrderForm";
            this.Text = "AssignWorkOrderForm";
            this.Load += new System.EventHandler(this.AssignWorkOrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridIncidents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridIncidents;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnViewOperators;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label labelDepartamento;
        private System.Windows.Forms.TextBox txtDepartamento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnFinishAssignment;
    }
}