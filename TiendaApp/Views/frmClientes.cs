using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp.Views
{
    public class frmClientes : Form
    {
        private TextBox txtNombre;
        private TextBox txtNIT;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCerrar;
        private DataGridView dgvClientes;

        private ClienteController controller = new ClienteController();
        private int clienteSeleccionadoId = 0;

        public frmClientes()
        {
            this.Text = "Gestión de Clientes";
            this.Width = 600;
            this.Height = 500;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            InicializarComponentes();
            CargarClientes();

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

            Label lblNIT = new Label() { Text = "NIT", Top = 80, Left = 20 };
            txtNIT = new TextBox() { Top = 100, Left = 20, Width = 200, TabIndex = 1 };

            btnGuardar = new Button()
            {
                Text = "Guardar",
                Top = 140,
                Left = 20,
                Width = 100,
                TabIndex = 2
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnEliminar = new Button()
            {
                Text = "Eliminar",
                Top = 140,
                Left = 130,
                Width = 100,
                TabIndex = 3
            };
            btnEliminar.Click += BtnEliminar_Click;

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 140,
                Left = 240,
                Width = 100,
                TabIndex = 4
            };
            btnCerrar.Click += (s, e) => this.Close();

            dgvClientes = new DataGridView()
            {
                Top = 200,
                Left = 20,
                Width = 540,
                Height = 230,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvClientes.CellClick += DgvClientes_CellClick;

            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblNIT);
            this.Controls.Add(txtNIT);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(btnCerrar);
            this.Controls.Add(dgvClientes);
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = controller.ObtenerTodos();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente
            {
                Id = clienteSeleccionadoId,
                Nombre = txtNombre.Text,
                NIT = txtNIT.Text
            };

            if (clienteSeleccionadoId == 0)
                controller.Crear(cliente);
            else
                controller.Actualizar(cliente);

            Limpiar();
            CargarClientes();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoId != 0)
            {
                controller.Eliminar(clienteSeleccionadoId);
                Limpiar();
                CargarClientes();
            }
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvClientes.Rows[e.RowIndex];

                clienteSeleccionadoId = (int)fila.Cells["Id"].Value;
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtNIT.Text = fila.Cells["NIT"].Value.ToString();
            }
        }

        private void Limpiar()
        {
            clienteSeleccionadoId = 0;
            txtNombre.Clear();
            txtNIT.Clear();
        }
    }
}