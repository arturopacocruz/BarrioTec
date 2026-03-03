using System;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;
using System.Collections.Generic;

namespace TiendaApp.Views
{
    public class frmNuevaVenta : Form
    {
        private TextBox txtCliente;
        private Button btnBuscarCliente;
        private Button btnAgregarArticulo;
        private Button btnGuardarVenta;
        private Button btnCerrar;
        private DataGridView dgvDetalle;
        private TextBox txtTotal;

        private int clienteIdSeleccionado = 0;
        private VentaController ventaController = new VentaController();
        private List<DetalleVenta> detalles = new List<DetalleVenta>();

        public frmNuevaVenta()
        {
            this.Text = "Nueva Venta";
            this.Width = 800;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            InicializarComponentes();

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        private void InicializarComponentes()
        {
            Label lblCliente = new Label() { Text = "Cliente", Top = 20, Left = 20 };

            txtCliente = new TextBox()
            {
                Top = 40,
                Left = 20,
                Width = 300,
                ReadOnly = true,
                TabIndex = 0
            };

            btnBuscarCliente = new Button()
            {
                Text = "Buscar Cliente",
                Top = 40,
                Left = 340,
                Width = 120,
                TabIndex = 1
            };
            btnBuscarCliente.Click += BtnBuscarCliente_Click;

            btnAgregarArticulo = new Button()
            {
                Text = "Agregar Artículo",
                Top = 90,
                Left = 20,
                Width = 150,
                TabIndex = 2
            };
            btnAgregarArticulo.Click += BtnAgregarArticulo_Click;

            dgvDetalle = new DataGridView()
            {
                Top = 140,
                Left = 20,
                Width = 740,
                Height = 300,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Label lblTotal = new Label() { Text = "Total", Top = 460, Left = 20 };

            txtTotal = new TextBox()
            {
                Top = 480,
                Left = 20,
                Width = 200,
                ReadOnly = true,
                TabIndex = 3
            };

            btnGuardarVenta = new Button()
            {
                Text = "Guardar Venta",
                Top = 480,
                Left = 250,
                Width = 150,
                TabIndex = 4
            };
            btnGuardarVenta.Click += BtnGuardarVenta_Click;

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 480,
                Left = 420,
                Width = 100,
                TabIndex = 5
            };
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(lblCliente);
            this.Controls.Add(txtCliente);
            this.Controls.Add(btnBuscarCliente);
            this.Controls.Add(btnAgregarArticulo);
            this.Controls.Add(dgvDetalle);
            this.Controls.Add(lblTotal);
            this.Controls.Add(txtTotal);
            this.Controls.Add(btnGuardarVenta);
            this.Controls.Add(btnCerrar);

            btnBuscarCliente.Focus(); // 🔥 Foco automático
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (frmBusquedaCliente buscador = new frmBusquedaCliente())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    txtCliente.Text = buscador.ClienteSeleccionado.Nombre;
                    clienteIdSeleccionado = buscador.ClienteSeleccionado.Id;
                }
            }
        }

        private void BtnAgregarArticulo_Click(object sender, EventArgs e)
        {
            using (frmBusquedaArticulo buscador = new frmBusquedaArticulo())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    var articulo = buscador.ArticuloSeleccionado;

                    int cantidad = 1; // Para simplificar
                    decimal subtotal = articulo.Precio * cantidad;

                    detalles.Add(new DetalleVenta
                    {
                        ArticuloId = articulo.Id,
                        ArticuloNombre = articulo.Nombre,
                        Cantidad = cantidad,
                        Subtotal = subtotal
                    });

                    RefrescarGrid();
                }
            }
        }

        private void RefrescarGrid()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = detalles;

            decimal total = 0;
            foreach (var d in detalles)
                total += d.Subtotal;

            txtTotal.Text = total.ToString("0.00");
        }

        private void BtnGuardarVenta_Click(object sender, EventArgs e)
        {
            if (clienteIdSeleccionado == 0 || detalles.Count == 0)
            {
                MessageBox.Show("Debe seleccionar cliente y agregar artículos");
                return;
            }

            Venta venta = new Venta
            {
                ClienteId = clienteIdSeleccionado,
                Total = decimal.Parse(txtTotal.Text),
                Detalles = detalles
            };

            ventaController.RegistrarVenta(venta);

            MessageBox.Show("Venta registrada correctamente");

            this.Close();
        }
    }
}