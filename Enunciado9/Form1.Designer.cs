namespace Enunciado9
{
    partial class frmEnunciado9
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCosto = new System.Windows.Forms.Label();
            this.txtCostoProducto = new System.Windows.Forms.TextBox();
            this.txtCantidadDeDinero = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.gbCambio = new System.Windows.Forms.GroupBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.gbRespuesta = new System.Windows.Forms.GroupBox();
            this.lblError = new System.Windows.Forms.Label();
            this.txtRespuesta = new System.Windows.Forms.TextBox();
            this.lblCambio = new System.Windows.Forms.Label();
            this.gbCambio.SuspendLayout();
            this.gbRespuesta.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Location = new System.Drawing.Point(21, 44);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(209, 16);
            this.lblCosto.TabIndex = 0;
            this.lblCosto.Text = "Ingrese el costo del producto";
            // 
            // txtCostoProducto
            // 
            this.txtCostoProducto.Location = new System.Drawing.Point(236, 41);
            this.txtCostoProducto.Name = "txtCostoProducto";
            this.txtCostoProducto.Size = new System.Drawing.Size(100, 22);
            this.txtCostoProducto.TabIndex = 1;
            // 
            // txtCantidadDeDinero
            // 
            this.txtCantidadDeDinero.Location = new System.Drawing.Point(349, 98);
            this.txtCantidadDeDinero.Name = "txtCantidadDeDinero";
            this.txtCantidadDeDinero.Size = new System.Drawing.Size(100, 22);
            this.txtCantidadDeDinero.TabIndex = 2;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(541, 19);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 3;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(541, 53);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(541, 91);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // gbCambio
            // 
            this.gbCambio.Controls.Add(this.lblCantidad);
            this.gbCambio.Controls.Add(this.lblCosto);
            this.gbCambio.Controls.Add(this.btnCalcular);
            this.gbCambio.Controls.Add(this.btnSalir);
            this.gbCambio.Controls.Add(this.txtCostoProducto);
            this.gbCambio.Controls.Add(this.btnLimpiar);
            this.gbCambio.Controls.Add(this.txtCantidadDeDinero);
            this.gbCambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCambio.Location = new System.Drawing.Point(41, 47);
            this.gbCambio.Name = "gbCambio";
            this.gbCambio.Size = new System.Drawing.Size(694, 173);
            this.gbCambio.TabIndex = 6;
            this.gbCambio.TabStop = false;
            this.gbCambio.Text = "Compra";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(21, 98);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(322, 16);
            this.lblCantidad.TabIndex = 1;
            this.lblCantidad.Text = "Ingrese la cantidad para cancelar el producto";
            // 
            // gbRespuesta
            // 
            this.gbRespuesta.Controls.Add(this.lblCambio);
            this.gbRespuesta.Controls.Add(this.txtRespuesta);
            this.gbRespuesta.Controls.Add(this.lblError);
            this.gbRespuesta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRespuesta.Location = new System.Drawing.Point(41, 252);
            this.gbRespuesta.Name = "gbRespuesta";
            this.gbRespuesta.Size = new System.Drawing.Size(667, 153);
            this.gbRespuesta.TabIndex = 7;
            this.gbRespuesta.TabStop = false;
            this.gbRespuesta.Text = "Respuesta";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Location = new System.Drawing.Point(41, 44);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(41, 16);
            this.lblError.TabIndex = 0;
            this.lblError.Text = "Error";
            this.lblError.Click += new System.EventHandler(this.lblError_Click);
            // 
            // txtRespuesta
            // 
            this.txtRespuesta.Location = new System.Drawing.Point(170, 77);
            this.txtRespuesta.Name = "txtRespuesta";
            this.txtRespuesta.Size = new System.Drawing.Size(102, 22);
            this.txtRespuesta.TabIndex = 1;
            // 
            // lblCambio
            // 
            this.lblCambio.AutoSize = true;
            this.lblCambio.Location = new System.Drawing.Point(41, 77);
            this.lblCambio.Name = "lblCambio";
            this.lblCambio.Size = new System.Drawing.Size(123, 16);
            this.lblCambio.TabIndex = 2;
            this.lblCambio.Text = "El cambio es de:";
            // 
            // frmEnunciado9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbRespuesta);
            this.Controls.Add(this.gbCambio);
            this.Name = "frmEnunciado9";
            this.Text = "Cambio segun compra";
            this.Load += new System.EventHandler(this.frmEnunciado9_Load);
            this.gbCambio.ResumeLayout(false);
            this.gbCambio.PerformLayout();
            this.gbRespuesta.ResumeLayout(false);
            this.gbRespuesta.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblCosto;
        private System.Windows.Forms.TextBox txtCostoProducto;
        private System.Windows.Forms.TextBox txtCantidadDeDinero;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox gbCambio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.GroupBox gbRespuesta;
        private System.Windows.Forms.TextBox txtRespuesta;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblCambio;
    }
}

