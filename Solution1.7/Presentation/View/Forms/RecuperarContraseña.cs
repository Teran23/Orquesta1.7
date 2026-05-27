using Logic;
using Presentation.Presenter;
using Presentation.View.Interfaces;
using System.ComponentModel;
using System.Windows.Forms;


namespace Presentation.View.Forms
{
    public partial class FormRecuperarContrasena : Form, IRecuperarContraseñaView
    {
        private RecuperarContraseñaPresenter _presenter;

        public FormRecuperarContrasena()
        {
            InitializeComponent();
            Inicializar();
        }

 
        private void Inicializar()
        {
            L_Usuarios logica = new L_Usuarios();
            _presenter = new RecuperarContraseñaPresenter(this, logica);

            btnValidar.Click += delegate { ValidarClick?.Invoke(this, EventArgs.Empty); };
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Token { get => txtToken.Text; set => txtToken.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NuevaContrasena { get => txtNuevaContrasena.Text; set => txtNuevaContrasena.Text = value; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ConfirmarContrasena { get => txtConfirmarContrasena.Text; set => txtConfirmarContrasena.Text = value; }

        public event EventHandler ValidarClick;

        public void CerrarConExito()
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public void MostrarMensaje(string mensaje, bool esError = false)
        {
            MessageBox.Show(mensaje, esError ? "Error" : "Información",
                MessageBoxButtons.OK, esError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}