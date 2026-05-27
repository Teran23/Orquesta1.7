using System;
using System.ComponentModel;
using System.Windows.Forms;
using Presentation.View.Interfaces;

namespace Presentation.View.Forms
{
    public partial class CambiarContraseña : Form, ICambiarContraseñaView
    {
        public CambiarContraseña()
        {
            InitializeComponent();
            Eventos();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SecurityContraseña
        {
            get => txtConfirmarContraseña.UseSystemPasswordChar;
            set 
            {
                txtContraseñaActual.UseSystemPasswordChar = value;
                txtNuevaContraseña.UseSystemPasswordChar = value;
                txtConfirmarContraseña.UseSystemPasswordChar = value;
            }
        }

        public string ClaveActual => txtContraseñaActual.Text;
        public string NuevaClave => txtNuevaContraseña.Text;
        public string ConfirmarClave => txtConfirmarContraseña.Text;

        public void Eventos()
        {
            chkMostrarContraseña.CheckedChanged += delegate { MostrarContraseña?.Invoke(this, EventArgs.Empty); };
            btnCerrar.Click += delegate { Cerrar?.Invoke(this, EventArgs.Empty); };
            this.MouseDown += delegate { ArrastrarFormulario?.Invoke(this, EventArgs.Empty); };
            la.MouseDown += delegate { ArrastrarFormulario?.Invoke(this, EventArgs.Empty); };
            btnValidar.Click += delegate { SolicitarCambioContraseña?.Invoke(this, EventArgs.Empty); };
        }

        public void MoverFormulario()
        {
            Helpers.MoveForm.ReleaseCapture();
            Helpers.MoveForm.SendMessage(this.Handle, 0x112, 0xf012, 0);

        }

  

        public event EventHandler? MostrarContraseña;
        public event EventHandler? Cerrar;
        public event EventHandler? ArrastrarFormulario;
        public event EventHandler? SolicitarCambioContraseña;

        public void MostrarMensaje(string mensaje, bool esExito)
        {
            if (esExito)
                MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void LimpiarCampos()
        {
            txtContraseñaActual.Clear();
            txtNuevaContraseña.Clear();
            txtConfirmarContraseña.Clear();
        }
    }
}
