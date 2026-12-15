namespace SistemaReservaEspaciosEstudio.Formularios
{
    partial class FormUsuario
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
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblTipoUsuario = new System.Windows.Forms.Label();
            this.lblPrioridad = new System.Windows.Forms.Label();
            this.btnCrearReserva = new System.Windows.Forms.Button();
            this.btnVerEspacios = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnMisReservas = new System.Windows.Forms.Button();
            this.dataReservas = new System.Windows.Forms.DataGridView();
            this.btnCancelarReserva = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataReservas)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(17, 16);
            this.lblBienvenida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(110, 25);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Bienveido, ";
            // 
            // lblTipoUsuario
            // 
            this.lblTipoUsuario.AutoSize = true;
            this.lblTipoUsuario.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblTipoUsuario.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoUsuario.ForeColor = System.Drawing.Color.White;
            this.lblTipoUsuario.Location = new System.Drawing.Point(45, 55);
            this.lblTipoUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTipoUsuario.Name = "lblTipoUsuario";
            this.lblTipoUsuario.Size = new System.Drawing.Size(119, 17);
            this.lblTipoUsuario.TabIndex = 1;
            this.lblTipoUsuario.Text = "TIPO DE USUARIO";
            // 
            // lblPrioridad
            // 
            this.lblPrioridad.AutoSize = true;
            this.lblPrioridad.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblPrioridad.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblPrioridad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPrioridad.ForeColor = System.Drawing.Color.White;
            this.lblPrioridad.Location = new System.Drawing.Point(48, 97);
            this.lblPrioridad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrioridad.Name = "lblPrioridad";
            this.lblPrioridad.Size = new System.Drawing.Size(79, 17);
            this.lblPrioridad.TabIndex = 2;
            this.lblPrioridad.Text = "PRIORIDAD";
            // 
            // btnCrearReserva
            // 
            this.btnCrearReserva.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCrearReserva.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCrearReserva.ForeColor = System.Drawing.Color.White;
            this.btnCrearReserva.Location = new System.Drawing.Point(49, 160);
            this.btnCrearReserva.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCrearReserva.Name = "btnCrearReserva";
            this.btnCrearReserva.Size = new System.Drawing.Size(130, 30);
            this.btnCrearReserva.TabIndex = 3;
            this.btnCrearReserva.Text = "Crear Reserva";
            this.btnCrearReserva.UseVisualStyleBackColor = false;
            this.btnCrearReserva.Click += new System.EventHandler(this.btnCrearReserva_Click);
            // 
            // btnVerEspacios
            // 
            this.btnVerEspacios.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnVerEspacios.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVerEspacios.ForeColor = System.Drawing.Color.White;
            this.btnVerEspacios.Location = new System.Drawing.Point(49, 215);
            this.btnVerEspacios.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnVerEspacios.Name = "btnVerEspacios";
            this.btnVerEspacios.Size = new System.Drawing.Size(130, 30);
            this.btnVerEspacios.TabIndex = 5;
            this.btnVerEspacios.Text = "Ver Espacios";
            this.btnVerEspacios.UseVisualStyleBackColor = false;
            this.btnVerEspacios.Click += new System.EventHandler(this.btnVerEspacios_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.Crimson;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(450, 16);
            this.btnCerrarSesion.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(130, 30);
            this.btnCerrarSesion.TabIndex = 6;
            this.btnCerrarSesion.Text = "Cerrar Sesion";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnMisReservas
            // 
            this.btnMisReservas.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnMisReservas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMisReservas.ForeColor = System.Drawing.Color.White;
            this.btnMisReservas.Location = new System.Drawing.Point(275, 160);
            this.btnMisReservas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnMisReservas.Name = "btnMisReservas";
            this.btnMisReservas.Size = new System.Drawing.Size(130, 30);
            this.btnMisReservas.TabIndex = 7;
            this.btnMisReservas.Text = "Ver Mis Reservas";
            this.btnMisReservas.UseVisualStyleBackColor = false;
            this.btnMisReservas.Click += new System.EventHandler(this.btnMisReservas_Click);
            // 
            // dataReservas
            // 
            this.dataReservas.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataReservas.GridColor = System.Drawing.Color.LightGray;
            this.dataReservas.Location = new System.Drawing.Point(14, 282);
            this.dataReservas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataReservas.Name = "dataReservas";
            this.dataReservas.Size = new System.Drawing.Size(566, 173);
            this.dataReservas.TabIndex = 8;
            this.dataReservas.Visible = false;
            // 
            // btnCancelarReserva
            // 
            this.btnCancelarReserva.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCancelarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelarReserva.ForeColor = System.Drawing.Color.White;
            this.btnCancelarReserva.Location = new System.Drawing.Point(275, 215);
            this.btnCancelarReserva.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCancelarReserva.Name = "btnCancelarReserva";
            this.btnCancelarReserva.Size = new System.Drawing.Size(130, 30);
            this.btnCancelarReserva.TabIndex = 9;
            this.btnCancelarReserva.Text = "Cancelar Reserva";
            this.btnCancelarReserva.UseVisualStyleBackColor = false;
            this.btnCancelarReserva.Click += new System.EventHandler(this.btnCancelarReserva_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel1.Controls.Add(this.btnCerrarSesion);
            this.panel1.Controls.Add(this.lblBienvenida);
            this.panel1.Location = new System.Drawing.Point(0, -7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(609, 138);
            this.panel1.TabIndex = 10;
            // 
            // FormUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(609, 466);
            this.Controls.Add(this.btnCancelarReserva);
            this.Controls.Add(this.dataReservas);
            this.Controls.Add(this.btnMisReservas);
            this.Controls.Add(this.btnVerEspacios);
            this.Controls.Add(this.btnCrearReserva);
            this.Controls.Add(this.lblPrioridad);
            this.Controls.Add(this.lblTipoUsuario);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FormUsuario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Reserva-Menu";
            ((System.ComponentModel.ISupportInitialize)(this.dataReservas)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblTipoUsuario;
        private System.Windows.Forms.Label lblPrioridad;
        private System.Windows.Forms.Button btnCrearReserva;
        private System.Windows.Forms.Button btnVerEspacios;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnMisReservas;
        private System.Windows.Forms.Button btnCancelarReserva;
        private System.Windows.Forms.DataGridView dataReservas;
        private System.Windows.Forms.Panel panel1;
    }
}