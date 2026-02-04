namespace ManteHos.GUI
{
    partial class CloseWorkFinal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloseWorkFinal));
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCloserOrder = new System.Windows.Forms.Button();
            this.txtReportRepair = new System.Windows.Forms.TextBox();
            this.labelReporteReparacion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label4.Location = new System.Drawing.Point(11, 51);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 54;
            this.label4.Text = "(Opcional)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.label2.Location = new System.Drawing.Point(11, 38);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 16);
            this.label2.TabIndex = 53;
            this.label2.Text = "Fecha de Reparación:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "";
            this.dateTimePicker1.Font = new System.Drawing.Font("Century Gothic", 8F);
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(202, 33);
            this.dateTimePicker1.MaxDate = new System.DateTime(2026, 12, 11, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(2020, 12, 11, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.ShowCheckBox = true;
            this.dateTimePicker1.Size = new System.Drawing.Size(159, 21);
            this.dateTimePicker1.TabIndex = 52;
            this.dateTimePicker1.Value = new System.DateTime(2025, 12, 11, 0, 0, 0, 0);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(519, 165);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 28);
            this.btnCancel.TabIndex = 51;
            this.btnCancel.Text = "Salir";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCloserOrder
            // 
            this.btnCloserOrder.Location = new System.Drawing.Point(406, 165);
            this.btnCloserOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnCloserOrder.Name = "btnCloserOrder";
            this.btnCloserOrder.Size = new System.Drawing.Size(93, 28);
            this.btnCloserOrder.TabIndex = 50;
            this.btnCloserOrder.Text = "Cerrar Orden";
            this.btnCloserOrder.UseVisualStyleBackColor = true;
            this.btnCloserOrder.Click += new System.EventHandler(this.btnCloserOrder_Click);
            // 
            // txtReportRepair
            // 
            this.txtReportRepair.Location = new System.Drawing.Point(180, 92);
            this.txtReportRepair.Margin = new System.Windows.Forms.Padding(2);
            this.txtReportRepair.Multiline = true;
            this.txtReportRepair.Name = "txtReportRepair";
            this.txtReportRepair.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReportRepair.Size = new System.Drawing.Size(181, 101);
            this.txtReportRepair.TabIndex = 49;
            // 
            // labelReporteReparacion
            // 
            this.labelReporteReparacion.AutoSize = true;
            this.labelReporteReparacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.labelReporteReparacion.Location = new System.Drawing.Point(11, 95);
            this.labelReporteReparacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelReporteReparacion.Name = "labelReporteReparacion";
            this.labelReporteReparacion.Size = new System.Drawing.Size(152, 16);
            this.labelReporteReparacion.TabIndex = 48;
            this.labelReporteReparacion.Text = "Reporte de Reparación:";
            // 
            // CloseWorkFinal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 225);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCloserOrder);
            this.Controls.Add(this.txtReportRepair);
            this.Controls.Add(this.labelReporteReparacion);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CloseWorkFinal";
            this.Text = "CloseWorkFinal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCloserOrder;
        private System.Windows.Forms.TextBox txtReportRepair;
        private System.Windows.Forms.Label labelReporteReparacion;
    }
}