using System;
using System.Windows.Forms;
using TiendaApp.Controllers;

namespace TiendaApp.Views
{
    public class frmDetalleVenta : Form
    {
        private DataGridView dgvDetalle;
        private Button btnCerrar;

        private VentaController controller = new VentaController();
        private int ventaId;

        public frmDetalleVenta(int id)
        {
            ventaId = id;

            this.Text = "Detalle de Venta";
            this.Width = 700;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            InicializarComponentes();
            CargarDetalle();

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        private void InicializarComponentes()
        {
            dgvDetalle = new DataGridView()
            {
                Top = 20,
                Left = 20,
                Width = 640,
                Height = 320,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 360,
                Left = 20,
                Width = 100
            };
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(dgvDetalle);
            this.Controls.Add(btnCerrar);
        }

        private void CargarDetalle()
        {
            dgvDetalle.DataSource = controller.ObtenerDetalleVenta(ventaId);
        }
    }
}