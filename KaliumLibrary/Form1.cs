using System;
using System.Linq;
using System.Windows.Forms;

namespace KaliumLibrary
{
    public partial class Form1 : Form
    {
        private Biblioteca biblioteca;
        private Kaliumuser usuarioActual;

        public Form1()
        {
            InitializeComponent();
            biblioteca = new Biblioteca();
            usuarioActual = biblioteca.ObtenerUsuario("User1");
            ActualizarUsuario();
            ActualizarInterfaz();
        }
        private void ActualizarUsuario()
        {
            foreach (Control control in this.Controls)
            {
                if (control.Name == "lblUsuario" && control is Label)
                {
                    control.Text = $"👤 Usuario: {usuarioActual.Nombre} (ID: {usuarioActual.IdUsuario})";
                    break;
                }
            }
        }
        private void ActualizarInterfaz()
        {
            ActualizarLibrosDisponibles();
            ActualizarLibrosPrestados();
        }
        private void ActualizarLibrosDisponibles()
        {
            var librosDisponibles = biblioteca.ObtenerLibrosDisponibles();

            lstLibrosDisponibles.Items.Clear();
            cmbLibrosDisponibles.Items.Clear();

            foreach (var libro in librosDisponibles)
            {
                lstLibrosDisponibles.Items.Add(libro.ToString());
                cmbLibrosDisponibles.Items.Add($"{libro.Titulo} - {libro.Autor} (ISBN: {libro.ISBN})");
            }

            if (cmbLibrosDisponibles.Items.Count > 0)
                cmbLibrosDisponibles.SelectedIndex = 0;
        }

        private void ActualizarLibrosPrestados()
        {
            lstLibrosPrestados.Items.Clear();
            cmbLibrosPrestados.Items.Clear();

            foreach (var libro in usuarioActual.LibrosPrestados)
            {
                lstLibrosPrestados.Items.Add(libro.ToString());
                cmbLibrosPrestados.Items.Add($"{libro.Titulo} - {libro.Autor} (ISBN: {libro.ISBN})");
            }

            if (cmbLibrosPrestados.Items.Count > 0)
                cmbLibrosPrestados.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnDevolverLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLibrosPrestados.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un libro para devolver.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var libroSeleccionado = usuarioActual.LibrosPrestados[cmbLibrosPrestados.SelectedIndex];

                usuarioActual.DevolverLibro(libroSeleccionado);

                MessageBox.Show($"Libro '{libroSeleccionado.Titulo}' devuelto exitosamente!",
                    "Devolución Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al devolver el libro: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrestarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLibrosDisponibles.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un libro para prestar",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var librosDisponibles = biblioteca.ObtenerLibrosDisponibles();
                var libroSeleccionado = librosDisponibles[cmbLibrosDisponibles.SelectedIndex];

                usuarioActual.RegistrarLibro(libroSeleccionado);

                MessageBox.Show($"Libro '{libroSeleccionado.Titulo}' prestado exitosamente!",
                    "Prestamo Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al prestar el libro: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegistrarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Ingresa el título del libro",
                        "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTitulo.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAutor.Text))
                {
                    MessageBox.Show("Por favor ingresa el autor del libro.",
                        "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAutor.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtISBN.Text))
                {
                    MessageBox.Show("Ingresa el ISBN del libro",
                        "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtISBN.Focus();
                    return;
                }

                var nuevoLibro = new Libro(txtTitulo.Text.Trim(), txtAutor.Text.Trim(), txtISBN.Text.Trim());

                biblioteca.AgregarLibro(nuevoLibro);

                MessageBox.Show($"Libro '{nuevoLibro.Titulo}' registrado exitosamente en la biblioteca!",
                    "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTitulo.Clear();
                txtAutor.Clear();
                txtISBN.Clear();
                txtTitulo.Focus();

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar el libro: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
