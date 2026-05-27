using System;
using System.Reflection;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Entities;
using Presentation.View.Interfaces;
using Presentation.View.UserControls;

namespace Presentation.View.Forms
{
    public partial class MenuPrincipal : Form, Interfaces.IMenuPrincipalView
    {
        [DllImport("dwmapi.dll")]

        private static extern int DwmSetWindowAttribute(IntPtr hmnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern int ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public MenuPrincipal()
        {
            InitializeComponent();
            DiseñoOriginal();
            Eventos();
            AbrirFormulario(new Inicio());
            EnabledDoubleBuffered(pnlContenedor);
            EnabledDoubleBuffered(pnlSubMenuGestionGeneral);
            EnabledDoubleBuffered(pnlInformacion);
            EnabledDoubleBuffered(pnlSubMenuInventario);
            EnabledDoubleBuffered(pnlSubMenuUsuario);
            EnabledDoubleBuffered(pnlSubMenuSistema);
            EnabledDoubleBuffered(pnlMenu);
            EnabledDoubleBuffered(pnlContenedor);
        }

        private void EnabledDoubleBuffered(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
        ?.SetValue(control, true);
        }


        //cambio, creamos un constructor adicional para recibir los datos del usuario logueado y mostrarlos en la interfaz
        public MenuPrincipal(Usuarios usuario) : this()
        {
            if (usuario != null)
            {
                lblNombreUsuario.Text = usuario.Usuario;
                lblRol.Text = usuario.IdRol;
            }
        }

        private void DiseñoOriginal()
        {
            pnlSubMenuUsuario.Visible = false;
            pnlSubMenuGestionGeneral.Visible = false;
            pnlSubMenuInventario.Visible = false;
            pnlSubMenuSistema.Visible = false;
        }

        private void HideSubMenu()
        {
            if (pnlSubMenuUsuario.Visible)
                pnlSubMenuUsuario.Visible = false;
            if (pnlSubMenuGestionGeneral.Visible)
                pnlSubMenuGestionGeneral.Visible = false;
            if (pnlSubMenuInventario.Visible)
                pnlSubMenuInventario.Visible = false;
            if (pnlSubMenuSistema.Visible)
                pnlSubMenuSistema.Visible = false;

        }
        private void Eventos()
        {
            //Botones Principales

            picUsuario.Click += (s, e) => showSubMenu(pnlSubMenuUsuario);
            btnGestion.Click += (s, e) => showSubMenu(pnlSubMenuGestionGeneral);
            btnInventario.Click += (s, e) => showSubMenu(pnlSubMenuInventario);
            btnSistema.Click += (s, e) => showSubMenu(pnlSubMenuSistema);

            //Botones Segundarios

            btnInicio.Click += (s, e) => { HideSubMenu(); HomeClick?.Invoke(this, EventArgs.Empty); };
            btnCambiarContraseña.Click += (s, e) => { HideSubMenu(); CambiarContraseñaClick?.Invoke(this, EventArgs.Empty); };
            btnCerrarSesion.Click += (s, e) => { HideSubMenu(); CerrarSesionClick?.Invoke(this, EventArgs.Empty); };
            btnPersonal.Click += (s, e) => { HideSubMenu(); PersonalClick?.Invoke(this, EventArgs.Empty); };
            btnAlumnos.Click += (s, e) => { HideSubMenu(); AlumnosClick?.Invoke(this, EventArgs.Empty); };
            btnAcademico.Click += (s, e) => { HideSubMenu(); };
            btnInstrumentos.Click += (s, e) => { HideSubMenu(); AbrirFormulario(new UserControls.FrmInstrumentos()); };
            btnPrestamos.Click += (s, e) => { HideSubMenu(); };
            btnReportes.Click += (s, e) => { HideSubMenu(); };
            btnRespaldoBD.Click += (s, e) => { HideSubMenu(); };
            btnAcercaDe.Click += (s, e) => { HideSubMenu(); };

            pnlSuperior.MouseDown += (s, e) => MoverFormulario();
        }

        public void MoverFormulario()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }


        private void showSubMenu(Panel panel)
        {
            if (panel.Visible == false)
            {
                HideSubMenu(); // Cierra los Demás
                panel.Visible = true;
            }
            else
            {
                panel.Visible = false;
            }
        }

        public async void AbrirFormulario(UserControl formulario)
        {
            formulario.Visible = false;
            pnlContenedor.Controls.Clear();
            pnlContenedor.SuspendLayout();
            formulario.Dock = DockStyle.Fill;
            pnlContenedor.Controls.Add(formulario);
            pnlContenedor.ResumeLayout();
            await Task.Delay(100); // Pequeña pausa para asegurar que el formulario se haya agregado antes de mostrarlo
            formulario.Visible = true;
            formulario.BringToFront();
            formulario.Focus();

        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            int activo = 1, negro = 0;

            DwmSetWindowAttribute(this.Handle, 20, ref activo, 4);
            DwmSetWindowAttribute(this.Handle, 35, ref negro, 4);
        }



        public event EventHandler? HomeClick;
        public event EventHandler? PersonalClick;
        public event EventHandler? AlumnosClick;
        public event EventHandler? AcademicoClick;
        public event EventHandler? CerrarSesionClick;
        public event EventHandler? CambiarContraseñaClick;
    }
}
