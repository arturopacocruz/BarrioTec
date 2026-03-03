using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp.Views
{
    public class frmBusquedaArticulo : Form
    {
        private TextBox txtFiltro;
        private DataGridView dgvArticulos;

        private ArticuloController controller = new ArticuloController();
        private List<Articulo> listaArticulos;

        public Articulo ArticuloSeleccionado { get; private set; }

        public frmBusquedaArticulo()
        {
            this.Text = "Buscar Artículo";
            this.Width = 700;
            this.Height = 450;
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
                Width = 640
            };

            txtFiltro.TextChanged += TxtFiltro_TextChanged;

            dgvArticulos = new DataGridView()
            {
                Top = 80,
                Left = 20,
                Width = 640,
                Height = 300,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvArticulos.CellDoubleClick += DgvArticulos_CellDoubleClick;

            this.Controls.Add(lblFiltro);
            this.Controls.Add(txtFiltro);
            this.Controls.Add(dgvArticulos);

            txtFiltro.Focus();
        }

        private void CargarArticulos()
        {
            listaArticulos = controller.ObtenerTodos();
            dgvArticulos.DataSource = listaArticulos;
        }

        private void TxtFiltro_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtFiltro.Text.ToLower();

            var filtrados = listaArticulos
                .Where(a => a.Nombre.ToLower().Contains(filtro))
                .ToList();

            dgvArticulos.DataSource = filtrados;
        }

        private void DgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ArticuloSeleccionado = (Articulo)dgvArticulos.Rows[e.RowIndex].DataBoundItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}