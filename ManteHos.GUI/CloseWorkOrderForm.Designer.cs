namespace ManteHos.GUI
{
    partial class CloseWorkOrderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloseWorkOrderForm));
            this.label1 = new System.Windows.Forms.Label();
            this.gridOrders = new System.Windows.Forms.DataGridView();
            this.labelPiezasUtilizadasCoste = new System.Windows.Forms.Label();
            this.gridUsedParts = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.btnCloserOrder = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsedParts)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mis Órdenes Pendientes:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gridOrders
            // 
            this.gridOrders.AllowUserToAddRows = false;
            this.gridOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOrders.Location = new System.Drawing.Point(28, 41);
            this.gridOrders.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gridOrders.MultiSelect = false;
            this.gridOrders.Name = "gridOrders";
            this.gridOrders.ReadOnly = true;
            this.gridOrders.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridOrders.RowTemplate.Height = 24;
            this.gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOrders.Size = new System.Drawing.Size(656, 267);
            this.gridOrders.TabIndex = 1;
            this.gridOrders.SelectionChanged += new System.EventHandler(this.gridOrders_SelectionChanged);
            // 
            // labelPiezasUtilizadasCoste
            // 
            this.labelPiezasUtilizadasCoste.AutoSize = true;
            this.labelPiezasUtilizadasCoste.Location = new System.Drawing.Point(25, 266);
            this.labelPiezasUtilizadasCoste.Name = "labelPiezasUtilizadasCoste";
            this.labelPiezasUtilizadasCoste.Size = new System.Drawing.Size(161, 16);
            this.labelPiezasUtilizadasCoste.TabIndex = 2;
            this.labelPiezasUtilizadasCoste.Text = "Piezas Utilizadas y Coste:";
            // 
            // gridUsedParts
            // 
            this.gridUsedParts.AllowUserToAddRows = false;
            this.gridUsedParts.AllowUserToDeleteRows = false;
            this.gridUsedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsedParts.Location = new System.Drawing.Point(28, 285);
            this.gridUsedParts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gridUsedParts.Name = "gridUsedParts";
            this.gridUsedParts.ReadOnly = true;
            this.gridUsedParts.RowHeadersWidth = 51;
            this.gridUsedParts.RowTemplate.Height = 24;
            this.gridUsedParts.Size = new System.Drawing.Size(1069, 165);
            this.gridUsedParts.TabIndex = 3;
            this.gridUsedParts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridUsedParts_CellContentClick);
            this.gridUsedParts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridUsedParts_CellFormatting);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 476);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Coste Total:";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(144, 476);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(38, 16);
            this.lblTotalCost.TabIndex = 5;
            this.lblTotalCost.Text = "0.00€";
            // 
            // btnCloserOrder
            // 
            this.btnCloserOrder.Location = new System.Drawing.Point(29, 526);
            this.btnCloserOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCloserOrder.Name = "btnCloserOrder";
            this.btnCloserOrder.Size = new System.Drawing.Size(124, 34);
            this.btnCloserOrder.TabIndex = 8;
            this.btnCloserOrder.Text = "Cerrar Orden";
            this.btnCloserOrder.UseVisualStyleBackColor = true;
            this.btnCloserOrder.Click += new System.EventHandler(this.btnCloserOrder_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(972, 526);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(124, 34);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Salir";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(683, 41);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(415, 28);
            this.button2.TabIndex = 23;
            this.button2.Text = "Descripción de la órden pendiente";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(683, 68);
            this.txtDescripcion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ReadOnly = true;
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDescripcion.Size = new System.Drawing.Size(413, 185);
            this.txtDescripcion.TabIndex = 22;
            // 
            // CloseWorkOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1131, 593);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCloserOrder);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.gridUsedParts);
            this.Controls.Add(this.labelPiezasUtilizadasCoste);
            this.Controls.Add(this.gridOrders);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "CloseWorkOrderForm";
            this.Text = "CloseWorkOrderForm";
            this.Load += new System.EventHandler(this.CloseWorkOrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsedParts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridOrders;
        private System.Windows.Forms.Label labelPiezasUtilizadasCoste;
        private System.Windows.Forms.DataGridView gridUsedParts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Button btnCloserOrder;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtDescripcion;
    }
}