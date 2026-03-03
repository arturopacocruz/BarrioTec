using System;
using System.Windows.Forms;
using TiendaApp.Controllers;
using TiendaApp.Models;

namespace TiendaApp.Views
{
    public class frmHistorialVentas : Form
    {
        private DataGridView dgvVentas;
        private Button btnVerDetalle;
        private Button btnCerrar;

        private VentaController controller = new VentaController();

        public frmHistorialVentas()
        {
            this.Text = "Historial de Ventas";
            this.Width = 800;
            this.Height = 500;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            InicializarComponentes();
            CargarVentas();

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        private void InicializarComponentes()
        {
            dgvVentas = new DataGridView()
            {
                Top = 20,
                Left = 20,
                Width = 740,
                Height = 350,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnVerDetalle = new Button()
            {
                Text = "Ver Detalle",
                Top = 390,
                Left = 20,
                Width = 120
            };
            btnVerDetalle.Click += BtnVerDetalle_Click;

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 390,
                Left = 160,
                Width = 100
            };
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(dgvVentas);
            this.Controls.Add(btnVerDetalle);
            this.Controls.Add(btnCerrar);
        }

        private void CargarVentas()
        {
            dgvVentas.DataSource = controller.ObtenerVentas();
        }

        private void BtnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow != null)
            {
                int ventaId = (int)dgvVentas.CurrentRow.Cells["Id"].Value;

                using (frmDetalleVenta detalle = new frmDetalleVenta(ventaId))
                {
                    detalle.ShowDialog();
                }
            }
        }
    }
}