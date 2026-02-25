namespace TXTFILES
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Labels
            Label lblArchivos = new Label();
            Label lblNombre = new Label();
            Label lblContenido = new Label();

            // TreeView
            treeView = new TreeView();

            // TextBoxes
            txtNombreArchivo = new TextBox();
            txtContenido = new RichTextBox();

            // Buttons
            btnSeleccionar = new Button();
            btnCrear = new Button();
            btnLeer = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();

            // Label ruta
            lblRuta = new Label();

            SuspendLayout();

            // lblArchivos
            lblArchivos.AutoSize = true;
            lblArchivos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArchivos.Location = new Point(12, 9);
            lblArchivos.Name = "lblArchivos";
            lblArchivos.Size = new Size(90, 19);
            lblArchivos.TabIndex = 0;
            lblArchivos.Text = "Explorador:";

            // btnSeleccionar
            btnSeleccionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSeleccionar.Location = new Point(12, 31);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(175, 25);
            btnSeleccionar.TabIndex = 1;
            btnSeleccionar.Text = "Seleccionar Carpeta...";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += btnSeleccionar_Click;

            // treeView
            treeView.Font = new Font("Segoe UI", 10F);
            treeView.Location = new Point(12, 62);
            treeView.Name = "treeView";
            treeView.Size = new Size(175, 343);
            treeView.TabIndex = 2;
            treeView.AfterSelect += treeView_AfterSelect;

            // lblRuta
            lblRuta.AutoSize = true;
            lblRuta.Font = new Font("Segoe UI", 8F);
            lblRuta.Location = new Point(12, 408);
            lblRuta.Name = "lblRuta";
            lblRuta.Size = new Size(35, 13);
            lblRuta.TabIndex = 3;
            lblRuta.Text = "Ruta: ";

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNombre.Location = new Point(195, 9);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(176, 19);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre del Archivo:";

            // txtNombreArchivo
            txtNombreArchivo.Font = new Font("Segoe UI", 10F);
            txtNombreArchivo.Location = new Point(195, 31);
            txtNombreArchivo.Name = "txtNombreArchivo";
            txtNombreArchivo.Size = new Size(585, 27);
            txtNombreArchivo.TabIndex = 5;

            // lblContenido
            lblContenido.AutoSize = true;
            lblContenido.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblContenido.Location = new Point(195, 65);
            lblContenido.Name = "lblContenido";
            lblContenido.Size = new Size(82, 19);
            lblContenido.TabIndex = 6;
            lblContenido.Text = "Contenido:";

            // txtContenido
            txtContenido.Font = new Font("Segoe UI", 10F);
            txtContenido.Location = new Point(195, 87);
            txtContenido.Name = "txtContenido";
            txtContenido.Size = new Size(585, 230);
            txtContenido.TabIndex = 7;
            txtContenido.Text = "";

            // btnCrear
            btnCrear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCrear.Location = new Point(195, 323);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(108, 35);
            btnCrear.TabIndex = 8;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;

            // btnLeer
            btnLeer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLeer.Location = new Point(309, 323);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(108, 35);
            btnLeer.TabIndex = 9;
            btnLeer.Text = "Leer";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;

            // btnActualizar
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.Location = new Point(423, 323);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(108, 35);
            btnActualizar.TabIndex = 10;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;

            // btnEliminar
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.Location = new Point(537, 323);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(108, 35);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;

            // btnLimpiar
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.Location = new Point(651, 323);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(129, 35);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(792, 428);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnLeer);
            Controls.Add(btnCrear);
            Controls.Add(txtContenido);
            Controls.Add(lblContenido);
            Controls.Add(txtNombreArchivo);
            Controls.Add(lblNombre);
            Controls.Add(lblRuta);
            Controls.Add(treeView);
            Controls.Add(btnSeleccionar);
            Controls.Add(lblArchivos);
            Name = "Form1";
            Text = "Gestor de Archivos TXT";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TreeView treeView;
        public TextBox txtNombreArchivo;
        public RichTextBox txtContenido;
        public Button btnSeleccionar;
        public Button btnCrear;
        public Button btnLeer;
        public Button btnActualizar;
        public Button btnEliminar;
        public Button btnLimpiar;
        public Label lblRuta;
    }
}
