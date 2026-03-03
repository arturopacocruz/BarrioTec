using System;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp.Views
{
    public class frmArticulos : Form
    {
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCerrar;
        private DataGridView dgvArticulos;

        private ArticuloController controller = new ArticuloController();
        private int articuloSeleccionadoId = 0;

        public frmArticulos()
        {
            this.Text = "Gestión de Artículos";
            this.Width = 700;
            this.Height = 550;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            InicializarComponentes();
            CargarArticulos();

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        private void InicializarComponentes()
        {
            Label lblNombre = new Label() { Text = "Nombre", Top = 20, Left = 20 };
            txtNombre = new TextBox() { Top = 40, Left = 20, Width = 200, TabIndex = 0 };

            Label lblPrecio = new Label() { Text = "Precio", Top = 80, Left = 20 };
            txtPrecio = new TextBox() { Top = 100, Left = 20, Width = 200, TabIndex = 1 };

            Label lblStock = new Label() { Text = "Stock", Top = 140, Left = 20 };
            txtStock = new TextBox() { Top = 160, Left = 20, Width = 200, TabIndex = 2 };

            btnGuardar = new Button()
            {
                Text = "Guardar",
                Top = 200,
                Left = 20,
                Width = 100,
                TabIndex = 3
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnEliminar = new Button()
            {
                Text = "Eliminar",
                Top = 200,
                Left = 130,
                Width = 100,
                TabIndex = 4
            };
            btnEliminar.Click += BtnEliminar_Click;

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 200,
                Left = 240,
                Width = 100,
                TabIndex = 5
            };
            btnCerrar.Click += (s, e) => this.Close();

            dgvArticulos = new DataGridView()
            {
                Top = 260,
                Left = 20,
                Width = 640,
                Height = 230,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvArticulos.CellClick += DgvArticulos_CellClick;

            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblPrecio);
            this.Controls.Add(txtPrecio);
            this.Controls.Add(lblStock);
            this.Controls.Add(txtStock);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(btnCerrar);
            this.Controls.Add(dgvArticulos);
        }

        private void CargarArticulos()
        {
            dgvArticulos.DataSource = controller.ObtenerTodos();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Precio o Stock inválido");
                return;
            }

            Articulo articulo = new Articulo
            {
                Id = articuloSeleccionadoId,
                Nombre = txtNombre.Text,
                Precio = precio,
                Stock = stock
            };

            if (articuloSeleccionadoId == 0)
                controller.Crear(articulo);
            else
                controller.Actualizar(articulo);

            Limpiar();
            CargarArticulos();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (articuloSeleccionadoId != 0)
            {
                controller.Eliminar(articuloSeleccionadoId);
                Limpiar();
                CargarArticulos();
            }
        }

        private void DgvArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvArticulos.Rows[e.RowIndex];

                articuloSeleccionadoId = (int)fila.Cells["Id"].Value;
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
                txtStock.Text = fila.Cells["Stock"].Value.ToString();
            }
        }

        private void Limpiar()
        {
            articuloSeleccionadoId = 0;
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }
    }
}