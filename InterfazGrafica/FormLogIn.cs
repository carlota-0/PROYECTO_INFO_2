using FlightLib;
using System;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormLogin : Form
    {
        private GestionUsuarios gestion = new GestionUsuarios();

        // Inicializa los componentes del formulario de acceso
        public FormLogin()
        {
            InitializeComponent();
        }

        // Comprueba al cargar el formulario que la base de datos de usuarios existe y es accesible
        private void FormLogin_Load(object sender, EventArgs e)
        {
            try
            {
                if (!this.gestion.Iniciar())
                {
                    new FormAviso("Error de base de datos", "No se encuentra el fichero de la base de datos (usuarios.db).").ShowDialog();
                    Application.Exit();
                    return;
                }
                this.gestion.Cerrar();
            }
            catch (Exception ex)
            {
                new FormAviso("Error de base de datos", "Error al abrir la base de datos: " + ex.Message).ShowDialog();
                Application.Exit();
            }
        }

        // Valida si son correctos los datos introducidos y abre el menú principal
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = this.txtUsuario.Text.Trim();
            string pass = this.txtPassword.Text.Trim();

            if (user == "" || pass == "")
            {
                new FormAviso("Campos vacíos", "Por favor, rellena todos los campos.").ShowDialog();
                return;
            }

            try
            {
                if (!this.gestion.Iniciar())
                {
                    new FormAviso("Error de base de datos", "No se encuentra el fichero de la base de datos (usuarios.db).").ShowDialog();
                    return;
                }

                bool correcto = this.gestion.ComprobarLogin(user, pass);
                this.gestion.Cerrar();

                if (correcto)
                {
                    new FormAviso("Acceso correcto", "¡Bienvenid@ " + user + "!").ShowDialog();
                    Form1 menuPrincipal = new Form1();
                    this.Hide();

                    DialogResult resultado = menuPrincipal.ShowDialog();

                    // Si el usuario ha cerrado sesión, volvemos al Login
                    if (resultado == DialogResult.OK)
                    {
                        txtUsuario.Clear();
                        txtPassword.Clear();

                        this.Show();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    new FormAviso("Acceso denegado", "Usuario o contraseña incorrectos.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                this.gestion.Cerrar();
                new FormAviso("Error de base de datos", "Error al acceder a la base de datos: " + ex.Message).ShowDialog();
            }
        }

        // Registra un nuevo usuario en la base de datos comprobando que no esté duplicado
        private void btnRegistro_Click(object sender, EventArgs e)
        {
            string user = this.txtUsuario.Text.Trim();
            string pass = this.txtPassword.Text.Trim();

            if (user == "" || pass == "")
            {
                new FormAviso("Campos vacíos", "Por favor, rellena todos los campos para registrarte.").ShowDialog();
                return;
            }

            try
            {
                if (!this.gestion.Iniciar())
                {
                    new FormAviso("Error de base de datos", "No se encuentra el fichero de la base de datos (usuarios.db).").ShowDialog();
                    return;
                }

                int resultado = this.gestion.RegistrarUsuario(user, pass);
                this.gestion.Cerrar();

                if (resultado == 0)
                {
                    new FormAviso("Registro completado", "Usuario registrado correctamente. Ahora puedes iniciar sesión.").ShowDialog();
                }
                else if (resultado == -1)
                {
                    new FormAviso("Usuario duplicado", "Ese nombre de usuario ya existe. Elige otro.").ShowDialog();
                }
                else
                {
                    new FormAviso("Error de registro", "Error desconocido al registrar.").ShowDialog();
                }
            }
            catch (Exception ex)
            {
                this.gestion.Cerrar();
                new FormAviso("Error de base de datos", "Error al registrar en la base de datos: " + ex.Message).ShowDialog();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRecuperar_Click(object sender, EventArgs e)
        {
            FormRecuperarContrasena f = new FormRecuperarContrasena();
            f.ShowDialog();
        }
    }
}