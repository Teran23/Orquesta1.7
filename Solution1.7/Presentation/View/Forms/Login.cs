using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Presentation.View.Interfaces;

namespace Presentation.View.Forms
{
    public partial class Login : Form, Interfaces.IloginView
    {

        #region Propiedades

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Usuario
        {
            get => txtUsuario.Text;
            set => txtUsuario.Text = value;

        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Contraseña
        {
            get => txtContraseña.Text;
            set => txtContraseña.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SecurityContraseña
        {
            get => txtContraseña.UseSystemPasswordChar;
            set => txtContraseña.UseSystemPasswordChar = value;
        }

        #endregion

        public Login()
        {
            InitializeComponent();
            AsociarEventos();
            this.ActiveControl = lblLogin;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Helpers.AnimateWindows.Start(this, 350, Helpers.AnimateWindows.AnimateWindowFlags.AW_ACTIVATE | Helpers.AnimateWindows.AnimateWindowFlags.AW_BLEND);
            this.Invalidate();
        }



        private void AsociarEventos()
        {
            picLogo.MouseDown += delegate { ArrastrarFormulario?.Invoke(this, EventArgs.Empty); };
            this.MouseDown += delegate { ArrastrarFormulario?.Invoke(this, EventArgs.Empty); };
            lblLogin.MouseDown += delegate { ArrastrarFormulario?.Invoke(this, EventArgs.Empty); };

            chkContraseña.CheckedChanged += delegate { MostrarContraseña?.Invoke(this, EventArgs.Empty); };

            btnCerrar.Click += delegate { Cerrar?.Invoke(this, EventArgs.Empty); };
            lblRecuperarContraseña.Click += delegate { RecuperarContraseña?.Invoke(this, EventArgs.Empty); };
            btnEntrar.Click += delegate { IniciarSesion?.Invoke(this, EventArgs.Empty); };
            
        }
      
        public void MoverFormulario()
        {
            Helpers.MoveForm.ReleaseCapture();
            Helpers.MoveForm.SendMessage(this.Handle, 0x112, 0xf012, 0);

        }

        public void MostrarEstatus(string mensaje, Interfaces.TipoMensaje tipo)
        {
            lblEstado.Text = mensaje;

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                lblEstado.Visible = false;
                return;
            }

            lblEstado.Visible = true;


            switch (tipo)
            {
                case Interfaces.TipoMensaje.Normal:
                    lblEstado.ForeColor = Color.Black;
                    break;
                case Interfaces.TipoMensaje.Exito:
                    lblEstado.ForeColor = Color.Green;
                    break;
                case Interfaces.TipoMensaje.Error:
                    lblEstado.ForeColor = Color.Red;
                    break;
            }

        }

        public void MostrarVentanaEmergente(string titulo, string mensaje)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        public event EventHandler? IniciarSesion;
        public event EventHandler? Cerrar;
        public event EventHandler? RecuperarContraseña;
        public event EventHandler? ArrastrarFormulario;
        public event EventHandler? MostrarContraseña;
    }
}
