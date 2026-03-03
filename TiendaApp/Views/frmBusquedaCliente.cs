using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp.Views
{
    public class frmBusquedaCliente : Form
    {
        private TextBox txtFiltro;
        private DataGridView dgvClientes;

        private ClienteController controller = new ClienteController();
        private List<Cliente> listaClientes;

        public Cliente ClienteSeleccionado { get; private set; }

        public frmBusquedaCliente()
        {
            this.Text = "Buscar Cliente";
            this.Width = 600;
            this.Height = 450;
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
            Label lblFiltro = new Label()
            {
                Text = "Buscar:",
                Top = 20,
                Left = 20
            };

            txtFiltro = new TextBox()
            {
                Top = 40,
                Left = 20,
                Width = 540
            };

            txtFiltro.TextChanged += TxtFiltro_TextChanged;

            dgvClientes = new DataGridView()
            {
                Top = 80,
                Left = 20,
                Width = 540,
                Height = 300,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvClientes.CellDoubleClick += DgvClientes_CellDoubleClick;

            this.Controls.Add(lblFiltro);
            this.Controls.Add(txtFiltro);
            this.Controls.Add(dgvClientes);

            txtFiltro.Focus();
        }

        private void CargarClientes()
        {
            listaClientes = controller.ObtenerTodos();
            dgvClientes.DataSource = listaClientes;
        }

        private void TxtFiltro_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtFiltro.Text.ToLower();

            var filtrados = listaClientes
                .Where(c => c.Nombre.ToLower().Contains(filtro) ||
                            c.NIT.ToLower().Contains(filtro))
                .ToList();

            dgvClientes.DataSource = filtrados;
        }

        private void DgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ClienteSeleccionado = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}