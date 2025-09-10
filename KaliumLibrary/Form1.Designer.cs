namespace KaliumLibrary
{
    partial class Form1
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
            this.lTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.gbLibrosDisponibles = new System.Windows.Forms.GroupBox();
            this.btnPrestarLibro = new System.Windows.Forms.Button();
            this.cmbLibrosDisponibles = new System.Windows.Forms.ComboBox();
            this.lstLibrosDisponibles = new System.Windows.Forms.ListBox();
            this.gbLibrosPrestados = new System.Windows.Forms.GroupBox();
            this.btnDevolverLibro = new System.Windows.Forms.Button();
            this.cmbLibrosPrestados = new System.Windows.Forms.ComboBox();
            this.lstLibrosPrestados = new System.Windows.Forms.ListBox();
            this.gbRegistrarLibro = new System.Windows.Forms.GroupBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblISBN = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.btnRegistrarLibro = new System.Windows.Forms.Button();
            this.gbLibrosDisponibles.SuspendLayout();
            this.gbLibrosPrestados.SuspendLayout();
            this.gbRegistrarLibro.SuspendLayout();
            this.SuspendLayout();
            // 
            // lTitulo
            // 
            this.lTitulo.AutoSize = true;
            this.lTitulo.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lTitulo.Location = new System.Drawing.Point(197, 18);
            this.lTitulo.Name = "lTitulo";
            this.lTitulo.Size = new System.Drawing.Size(399, 50);
            this.lTitulo.TabIndex = 0;
            this.lTitulo.Text = "KALIUM LIBRARY\r\n🏛️ Sistema de Gestión de Biblioteca Virtual 🏛️\r\n";
            this.lTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblUsuario.Location = new System.Drawing.Point(21, 90);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(93, 21);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "👤 Usuario:";
            // 
            // gbLibrosDisponibles
            // 
            this.gbLibrosDisponibles.Controls.Add(this.btnPrestarLibro);
            this.gbLibrosDisponibles.Controls.Add(this.cmbLibrosDisponibles);
            this.gbLibrosDisponibles.Controls.Add(this.lstLibrosDisponibles);
            this.gbLibrosDisponibles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbLibrosDisponibles.ForeColor = System.Drawing.Color.DarkBlue;
            this.gbLibrosDisponibles.Location = new System.Drawing.Point(25, 327);
            this.gbLibrosDisponibles.Name = "gbLibrosDisponibles";
            this.gbLibrosDisponibles.Size = new System.Drawing.Size(367, 300);
            this.gbLibrosDisponibles.TabIndex = 2;
            this.gbLibrosDisponibles.TabStop = false;
            this.gbLibrosDisponibles.Text = "📖 Libros Disponibles para Préstamo";
            // 
            // btnPrestarLibro
            // 
            this.btnPrestarLibro.BackColor = System.Drawing.Color.ForestGreen;
            this.btnPrestarLibro.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnPrestarLibro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrestarLibro.ForeColor = System.Drawing.SystemColors.Info;
            this.btnPrestarLibro.Location = new System.Drawing.Point(236, 261);
            this.btnPrestarLibro.Name = "btnPrestarLibro";
            this.btnPrestarLibro.Size = new System.Drawing.Size(111, 27);
            this.btnPrestarLibro.TabIndex = 2;
            this.btnPrestarLibro.Text = "Prestar Libro";
            this.btnPrestarLibro.UseVisualStyleBackColor = false;
            this.btnPrestarLibro.Click += new System.EventHandler(this.BtnPrestarLibro_Click);
            // 
            // cmbLibrosDisponibles
            // 
            this.cmbLibrosDisponibles.BackColor = System.Drawing.Color.ForestGreen;
            this.cmbLibrosDisponibles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLibrosDisponibles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLibrosDisponibles.ForeColor = System.Drawing.SystemColors.Info;
            this.cmbLibrosDisponibles.FormattingEnabled = true;
            this.cmbLibrosDisponibles.Location = new System.Drawing.Point(19, 263);
            this.cmbLibrosDisponibles.Name = "cmbLibrosDisponibles";
            this.cmbLibrosDisponibles.Size = new System.Drawing.Size(211, 25);
            this.cmbLibrosDisponibles.TabIndex = 1;
            // 
            // lstLibrosDisponibles
            // 
            this.lstLibrosDisponibles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstLibrosDisponibles.ForeColor = System.Drawing.Color.ForestGreen;
            this.lstLibrosDisponibles.FormattingEnabled = true;
            this.lstLibrosDisponibles.ItemHeight = 17;
            this.lstLibrosDisponibles.Location = new System.Drawing.Point(19, 32);
            this.lstLibrosDisponibles.Name = "lstLibrosDisponibles";
            this.lstLibrosDisponibles.Size = new System.Drawing.Size(328, 208);
            this.lstLibrosDisponibles.TabIndex = 0;
            // 
            // gbLibrosPrestados
            // 
            this.gbLibrosPrestados.Controls.Add(this.btnDevolverLibro);
            this.gbLibrosPrestados.Controls.Add(this.cmbLibrosPrestados);
            this.gbLibrosPrestados.Controls.Add(this.lstLibrosPrestados);
            this.gbLibrosPrestados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbLibrosPrestados.ForeColor = System.Drawing.Color.DarkBlue;
            this.gbLibrosPrestados.Location = new System.Drawing.Point(425, 327);
            this.gbLibrosPrestados.Name = "gbLibrosPrestados";
            this.gbLibrosPrestados.Size = new System.Drawing.Size(377, 300);
            this.gbLibrosPrestados.TabIndex = 3;
            this.gbLibrosPrestados.TabStop = false;
            this.gbLibrosPrestados.Text = "📚Mis Libros Prestados";
            // 
            // btnDevolverLibro
            // 
            this.btnDevolverLibro.BackColor = System.Drawing.Color.Tomato;
            this.btnDevolverLibro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDevolverLibro.ForeColor = System.Drawing.SystemColors.Info;
            this.btnDevolverLibro.Location = new System.Drawing.Point(240, 259);
            this.btnDevolverLibro.Name = "btnDevolverLibro";
            this.btnDevolverLibro.Size = new System.Drawing.Size(123, 29);
            this.btnDevolverLibro.TabIndex = 2;
            this.btnDevolverLibro.Text = "Devolver Libro";
            this.btnDevolverLibro.UseVisualStyleBackColor = false;
            this.btnDevolverLibro.Click += new System.EventHandler(this.BtnDevolverLibro_Click);
            // 
            // cmbLibrosPrestados
            // 
            this.cmbLibrosPrestados.BackColor = System.Drawing.Color.Tomato;
            this.cmbLibrosPrestados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLibrosPrestados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLibrosPrestados.ForeColor = System.Drawing.SystemColors.Info;
            this.cmbLibrosPrestados.FormattingEnabled = true;
            this.cmbLibrosPrestados.Location = new System.Drawing.Point(21, 261);
            this.cmbLibrosPrestados.Name = "cmbLibrosPrestados";
            this.cmbLibrosPrestados.Size = new System.Drawing.Size(206, 25);
            this.cmbLibrosPrestados.TabIndex = 1;
            // 
            // lstLibrosPrestados
            // 
            this.lstLibrosPrestados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstLibrosPrestados.ForeColor = System.Drawing.Color.Tomato;
            this.lstLibrosPrestados.FormattingEnabled = true;
            this.lstLibrosPrestados.ItemHeight = 17;
            this.lstLibrosPrestados.Location = new System.Drawing.Point(21, 32);
            this.lstLibrosPrestados.Name = "lstLibrosPrestados";
            this.lstLibrosPrestados.Size = new System.Drawing.Size(342, 208);
            this.lstLibrosPrestados.TabIndex = 0;
            // 
            // gbRegistrarLibro
            // 
            this.gbRegistrarLibro.Controls.Add(this.btnRegistrarLibro);
            this.gbRegistrarLibro.Controls.Add(this.txtISBN);
            this.gbRegistrarLibro.Controls.Add(this.txtAutor);
            this.gbRegistrarLibro.Controls.Add(this.txtTitulo);
            this.gbRegistrarLibro.Controls.Add(this.lblISBN);
            this.gbRegistrarLibro.Controls.Add(this.lblAutor);
            this.gbRegistrarLibro.Controls.Add(this.lblTitulo);
            this.gbRegistrarLibro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRegistrarLibro.ForeColor = System.Drawing.Color.DarkBlue;
            this.gbRegistrarLibro.Location = new System.Drawing.Point(25, 127);
            this.gbRegistrarLibro.Name = "gbRegistrarLibro";
            this.gbRegistrarLibro.Size = new System.Drawing.Size(367, 177);
            this.gbRegistrarLibro.TabIndex = 4;
            this.gbRegistrarLibro.TabStop = false;
            this.gbRegistrarLibro.Text = "Registrar Nuevo Libro";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(19, 34);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(46, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Título:";
            // 
            // lblAutor
            // 
            this.lblAutor.AutoSize = true;
            this.lblAutor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutor.Location = new System.Drawing.Point(19, 63);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(47, 19);
            this.lblAutor.TabIndex = 1;
            this.lblAutor.Text = "Autor:";
            // 
            // lblISBN
            // 
            this.lblISBN.AutoSize = true;
            this.lblISBN.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblISBN.Location = new System.Drawing.Point(19, 101);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Size = new System.Drawing.Size(41, 19);
            this.lblISBN.TabIndex = 2;
            this.lblISBN.Text = "ISBN:";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.Location = new System.Drawing.Point(100, 27);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(247, 25);
            this.txtTitulo.TabIndex = 3;
            // 
            // txtAutor
            // 
            this.txtAutor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAutor.Location = new System.Drawing.Point(100, 63);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(230, 25);
            this.txtAutor.TabIndex = 4;
            // 
            // txtISBN
            // 
            this.txtISBN.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtISBN.Location = new System.Drawing.Point(100, 94);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(208, 25);
            this.txtISBN.TabIndex = 5;
            // 
            // btnRegistrarLibro
            // 
            this.btnRegistrarLibro.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnRegistrarLibro.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRegistrarLibro.Location = new System.Drawing.Point(123, 134);
            this.btnRegistrarLibro.Name = "btnRegistrarLibro";
            this.btnRegistrarLibro.Size = new System.Drawing.Size(126, 27);
            this.btnRegistrarLibro.TabIndex = 6;
            this.btnRegistrarLibro.Text = "Registrar Libro";
            this.btnRegistrarLibro.UseVisualStyleBackColor = false;
            this.btnRegistrarLibro.Click += new System.EventHandler(this.BtnRegistrarLibro_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(824, 646);
            this.Controls.Add(this.gbRegistrarLibro);
            this.Controls.Add(this.gbLibrosPrestados);
            this.Controls.Add(this.gbLibrosDisponibles);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lTitulo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kalium Library - Sistema de Gestión";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbLibrosDisponibles.ResumeLayout(false);
            this.gbLibrosPrestados.ResumeLayout(false);
            this.gbRegistrarLibro.ResumeLayout(false);
            this.gbRegistrarLibro.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.GroupBox gbLibrosDisponibles;
        private System.Windows.Forms.ListBox lstLibrosDisponibles;
        private System.Windows.Forms.Button btnPrestarLibro;
        private System.Windows.Forms.ComboBox cmbLibrosDisponibles;
        private System.Windows.Forms.GroupBox gbLibrosPrestados;
        private System.Windows.Forms.Button btnDevolverLibro;
        private System.Windows.Forms.ComboBox cmbLibrosPrestados;
        private System.Windows.Forms.ListBox lstLibrosPrestados;
        private System.Windows.Forms.GroupBox gbRegistrarLibro;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.Button btnRegistrarLibro;
    }
}

