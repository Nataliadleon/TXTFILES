namespace TXTFILES
{
    public partial class Form1 : Form
    {
        private string archivosDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MisArchivos");
        private string archivoActualSeleccionado = "";

        public Form1()
        {
            InitializeComponent();
            CrearDirectorio();
            CargarArbol();
            ConfigurarColores();
        }

        private void CrearDirectorio()
        {
            if (!Directory.Exists(archivosDir))
            {
                Directory.CreateDirectory(archivosDir);
            }
        }

        private void ConfigurarColores()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            btnSeleccionar.BackColor = Color.FromArgb(155, 89, 182);
            btnSeleccionar.ForeColor = Color.White;
            btnCrear.BackColor = Color.FromArgb(52, 152, 219);
            btnCrear.ForeColor = Color.White;
            btnLeer.BackColor = Color.FromArgb(52, 152, 219);
            btnLeer.ForeColor = Color.White;
            btnActualizar.BackColor = Color.FromArgb(241, 196, 15);
            btnActualizar.ForeColor = Color.White;
            btnEliminar.BackColor = Color.FromArgb(231, 76, 60);
            btnEliminar.ForeColor = Color.White;
            btnLimpiar.BackColor = Color.FromArgb(149, 165, 166);
            btnLimpiar.ForeColor = Color.White;

            treeView.BackColor = Color.White;
            treeView.ForeColor = Color.Black;
            txtContenido.BackColor = Color.White;
            txtContenido.ForeColor = Color.Black;
            txtNombreArchivo.BackColor = Color.White;
            txtNombreArchivo.ForeColor = Color.Black;
            lblRuta.ForeColor = Color.Black;
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Seleccione la carpeta de trabajo";
                dialog.SelectedPath = archivosDir;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    archivosDir = dialog.SelectedPath;
                    lblRuta.Text = $"Ruta: {archivosDir}";
                    CargarArbol();
                    LimpiarFormulario();
                }
            }
        }

        private void CargarArbol()
        {
            treeView.Nodes.Clear();

            try
            {
                if (Directory.Exists(archivosDir))
                {
                    TreeNode nodoRaiz = new TreeNode(Path.GetFileName(archivosDir));
                    nodoRaiz.Tag = archivosDir;
                    CargarSubdirectorios(nodoRaiz, archivosDir);
                    treeView.Nodes.Add(nodoRaiz);
                    nodoRaiz.Expand();
                    lblRuta.Text = $"Ruta: {archivosDir}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar árbol: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSubdirectorios(TreeNode nodo, string ruta)
        {
            try
            {
                var archivos = Directory.GetFiles(ruta, "*.txt");
                foreach (var archivo in archivos)
                {
                    TreeNode nodoArchivo = new TreeNode(Path.GetFileName(archivo));
                    nodoArchivo.Tag = archivo;
                    nodoArchivo.ForeColor = Color.FromArgb(52, 152, 219);
                    nodo.Nodes.Add(nodoArchivo);
                }

                var subdirectorios = Directory.GetDirectories(ruta);
                foreach (var subdirectorio in subdirectorios)
                {
                    TreeNode nodoSubdir = new TreeNode(Path.GetFileName(subdirectorio));
                    nodoSubdir.Tag = subdirectorio;
                    CargarSubdirectorios(nodoSubdir, subdirectorio);
                    nodo.Nodes.Add(nodoSubdir);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar subdirectorios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                string ruta = e.Node.Tag.ToString();

                if (File.Exists(ruta) && ruta.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    archivoActualSeleccionado = ruta;
                    try
                    {
                        string contenido = File.ReadAllText(ruta);
                        txtNombreArchivo.Text = Path.GetFileName(ruta);
                        txtContenido.Text = contenido;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al leer archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string nombreArchivo = txtNombreArchivo.Text.Trim();
            string contenido = txtContenido.Text;

            if (string.IsNullOrWhiteSpace(nombreArchivo))
            {
                MessageBox.Show("Ingrese un nombre para el archivo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!nombreArchivo.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                nombreArchivo += ".txt";
            }

            string rutaArchivo = Path.Combine(archivosDir, nombreArchivo);

            try
            {
                if (File.Exists(rutaArchivo))
                {
                    MessageBox.Show("El archivo ya existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                File.WriteAllText(rutaArchivo, contenido);
                MessageBox.Show("Archivo creado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarArbol();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActualSeleccionado))
            {
                MessageBox.Show("Seleccione un archivo para leer", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string contenido = File.ReadAllText(archivoActualSeleccionado);
                txtNombreArchivo.Text = Path.GetFileName(archivoActualSeleccionado);
                txtContenido.Text = contenido;
                MessageBox.Show("Archivo cargado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActualSeleccionado))
            {
                MessageBox.Show("Seleccione un archivo para actualizar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nuevoContenido = txtContenido.Text;

            try
            {
                File.WriteAllText(archivoActualSeleccionado, nuevoContenido);
                MessageBox.Show("Archivo actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarArbol();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(archivoActualSeleccionado))
            {
                MessageBox.Show("Seleccione un archivo para eliminar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show($"¿Está seguro que desea eliminar '{Path.GetFileName(archivoActualSeleccionado)}'?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    File.Delete(archivoActualSeleccionado);
                    MessageBox.Show("Archivo eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarArbol();
                    LimpiarFormulario();
                    archivoActualSeleccionado = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombreArchivo.Clear();
            txtContenido.Clear();
            archivoActualSeleccionado = "";
        }
    }
}
