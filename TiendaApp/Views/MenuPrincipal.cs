using System;
using System.Windows.Forms;

namespace TiendaApp.Views
{
    public class MenuPrincipal : Form
    {
        private Button btnClientes;
        private Button btnArticulos;
        private Button btnVentas;
        private Button btnHistorial;

        public MenuPrincipal()
        {
            this.Text = "Sistema BarrioTec - Menú Principal";
            this.Width = 400;
            this.Height = 350;
            this.StartPosition = FormStartPosition.CenterScreen;

            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            btnClientes = new Button()
            {
                Text = "Gestión de Clientes",
                Width = 200,
                Height = 40,
                Top = 30,
                Left = 90,
                TabIndex = 0
            };

            btnArticulos = new Button()
            {
                Text = "Gestión de Artículos",
                Width = 200,
                Height = 40,
                Top = 90,
                Left = 90,
                TabIndex = 1
            };

            btnVentas = new Button()
            {
                Text = "Nueva Venta",
                Width = 200,
                Height = 40,
                Top = 150,
                Left = 90,
                TabIndex = 2
            };

            btnHistorial = new Button()
            {
                Text = "Historial de Ventas",
                Width = 200,
                Height = 40,
                Top = 210,
                Left = 90,
                TabIndex = 3
            };

            // Eventos
            btnClientes.Click += (s, e) => new frmClientes().Show();
            btnArticulos.Click += (s, e) => new frmArticulos().Show();
            btnVentas.Click += (s, e) => new frmNuevaVenta().Show();
            btnHistorial.Click += (s, e) => new frmHistorialVentas().Show();

            this.Controls.Add(btnClientes);
            this.Controls.Add(btnArticulos);
            this.Controls.Add(btnVentas);
            this.Controls.Add(btnHistorial);
        }
    }
}