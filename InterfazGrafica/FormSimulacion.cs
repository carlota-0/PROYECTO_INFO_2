
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using FlightLib;
using System.Reflection;

namespace InterfazGrafica
{
    public partial class FormSimulacion : Form
    {
        private double distanciaSeg;
        private FlightPlanList listaVuelos;
        private double tiempoCiclo;

        public int EspacioAereoInicial = 0;
        private List<PictureBox> dibujosAviones = new List<PictureBox>();
        private List<Position> cruces = new List<Position>();
        private List<string> textosCruces = new List<string>();
        private bool mostrandoCruces = false;

        //inicializa el formulario de simulación con la lista de vuelos, distancia de seguridad y tiempo de ciclo
        //inicializa el formulario de simulación con la lista de vuelos, distancia de seguridad y tiempo de ciclo
        public FormSimulacion(FlightPlanList listaVuelos, double distancia, double tiempoCiclo)
        {
            this.listaVuelos = listaVuelos;
            this.distanciaSeg = distancia;
            this.tiempoCiclo = tiempoCiclo;

            InitializeComponent();

            // Activamos el doble búfer para evitar el parpadeo
            typeof(Panel).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(panelEspacioAereo, true);

            panelEspacioAereo.MouseClick += new MouseEventHandler(this.panelEspacioAereo_MouseClick);
            ConfigurarAviones();
        }
        private void FormSimulacion_Load(object sender, EventArgs e)
        {
            panelEspacioAereo.BackColor = Color.Black;

            double anchoPanel = panelEspacioAereo.ClientSize.Width - 20;
            double altoPanel = panelEspacioAereo.ClientSize.Height - 20;

            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);
                if (plan != null)
                {
                    plan.PrepararSector(anchoPanel, altoPanel);

                    dibujosAviones[i].Location = new Point(
                        (int)plan.GetCurrentPosition().GetX(),
                        (int)plan.GetCurrentPosition().GetY());

                    dibujosAviones[i].Visible = !plan.EstaDestino();
                }
            }

            panelEspacioAereo.Invalidate();
            ActualizarCombosRumbo();
            CargarEspacioAereo(EspacioAereoInicial);
        }

        //Crea un PictureBox por cada vuelo de la lista y lo añade al panel del espacio aéreo
        private void ConfigurarAviones()
        {
            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);

                if (plan != null)
                {
                    PictureBox pb = new PictureBox();
                    pb.Width = 20;
                    pb.Height = 20;
                    pb.BackColor = Color.Transparent;
                    pb.BorderStyle = BorderStyle.None;
                    pb.Location = new Point((int)plan.GetInitialPosition().GetX(), (int)plan.GetInitialPosition().GetY());
                    pb.Tag = plan;
                    pb.Click += new EventHandler(this.avion_Click);

                    panelEspacioAereo.Controls.Add(pb);
                    dibujosAviones.Add(pb);
                }
            }
        }

        //Avanza un ciclo a toda la lista de aviones a la vez 
        private void AvanzarCiclo()
        {
            listaVuelos.Mover(tiempoCiclo);

            bool todosHanLlegado = true;

            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);
                PictureBox pb = dibujosAviones[i];

                if (plan != null)
                {
                    double x = plan.GetCurrentPosition().GetX();
                    double y = plan.GetCurrentPosition().GetY();
                    pb.Location = new Point((int)x, (int)y);

                    bool fueraDePanel = x < -20 || x > panelEspacioAereo.Width + 20 ||
                                        y < -20 || y > panelEspacioAereo.Height + 20;

                    // Oculta el avión cuando llega al destino o sale del panel
                    if (plan.EstaDestino() || fueraDePanel)
                    {
                        pb.Visible = false;
                    }
                    else
                    {
                        pb.Visible = true;
                    }

                    if (!plan.EstaDestino() && !fueraDePanel)
                    {
                        todosHanLlegado = false;
                    }
                }
            }

            ActualizarEstadoAlarma();
            panelEspacioAereo.Invalidate();

            if (timerSimulador.Enabled && todosHanLlegado)
            {
                PararAutomatica();
                new FormAviso("Aviso", "Todos los vuelos han llegado a su destino. Simulación terminada.").ShowDialog();
            }
        }

        // Comprueba si existe pérdida de separación actual entre algún par de vuelos y actualiza la etiqueta de alarma
        private void ActualizarEstadoAlarma()
        {
            bool hayConflicto = false;

            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);
                if (plan != null && !plan.EstaDestino())
                {
                    for (int j = i + 1; j < listaVuelos.GetCount(); j++)
                    {
                        FlightPlan otroPlan = listaVuelos.GetFlightPlan(j);
                        if (otroPlan != null && !otroPlan.EstaDestino() && plan.Conflicto(otroPlan, distanciaSeg))
                        {
                            hayConflicto = true;
                        }
                    }
                }
            }

            if (hayConflicto)
            {
                lblEstadoAlarma.Text = "¡ALARMA: PÉRDIDA DE SEPARACIÓN ENTRE VUELOS!";
                lblEstadoAlarma.BackColor = Color.Red;
            }
            else
            {
                lblEstadoAlarma.Text = "ESTADO: SECTOR SEGURO";
                lblEstadoAlarma.BackColor = Color.Green;
            }
        }

        //Detiene temporizador automático
        private void PararAutomatica()
        {
            timerSimulador.Stop();
            btnAuto.Enabled = true;
            btnDetener.Enabled = false;
            btnMover.Enabled = true;
        }

        // Devuelve todos los aviones a su posición inicial y actualiza el panel y el estado de alarma
        // Devuelve todos los aviones a su posición inicial y actualiza el panel y el estado de alarma
        private void ReiniciarSimulacion()
        {
            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);
                if (plan != null)
                {
                    plan.Restart();
                    dibujosAviones[i].Location = new Point((int)plan.GetCurrentPosition().GetX(), (int)plan.GetCurrentPosition().GetY());

                    // Vuelve a mostrar el avión
                    dibujosAviones[i].Visible = true;
                }
            }

            panelEspacioAereo.Invalidate();
            lblEstadoAlarma.Text = "ESTADO: SECTOR SEGURO";
            lblEstadoAlarma.BackColor = Color.Green;
        }

        //Avanza un paso manual en la simulación al pulsar el botón
        private void btnMover_Click(object sender, EventArgs e)
        {
            AvanzarCiclo();
        }

        //Comprueba conflictos futuros antes de arrancar la simulación automática y activa el temporizador
        private void btnAuto_Click(object sender, EventArgs e)
        {
            List<string> conflictos = listaVuelos.DetectarConflictos(distanciaSeg);

            if (conflictos.Count > 0)
            {
                bool resuelto;
                double[] propuestas = listaVuelos.ProponerVelocidades(distanciaSeg, out resuelto);

                if (!resuelto)
                {
                    MessageBox.Show("Aviso: el sistema no ha podido resolver todos los conflictos automáticamente.\n" +
                                    "Aun aplicando las velocidades propuestas quedarán conflictos sin resolver.",
                                    "Conflicto sin resolver", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                FormProponerVelocidades f = new FormProponerVelocidades(listaVuelos, propuestas, conflictos, distanciaSeg);
                f.ShowDialog();
            }

            timerSimulador.Start();
            btnAuto.Enabled = false;
            btnDetener.Enabled = true;
            btnMover.Enabled = false;
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            PararAutomatica();
        }

        private void timerSimulador_Tick(object sender, EventArgs e)
        {
            AvanzarCiclo();
        }

        //Retrocede un paso en el historial de posiciones de todos los vuelos 
        private void btn_Deshacer_Click(object sender, EventArgs e)
        {
            PararAutomatica();
            bool seDeshizo = listaVuelos.DeshacerPaso();

            if (seDeshizo)
            {
                int i = 0;
                while (i < listaVuelos.GetCount())
                {
                    FlightPlan plan = listaVuelos.GetFlightPlan(i);
                    if (plan != null)
                    {
                        double x = plan.GetCurrentPosition().GetX();
                        double y = plan.GetCurrentPosition().GetY();
                        dibujosAviones[i].Location = new Point((int)x, (int)y);
                        dibujosAviones[i].Visible = (!plan.EstaDestino() &&
                             x >= -20 && x <= panelEspacioAereo.Width + 20 &&
                             y >= -20 && y <= panelEspacioAereo.Height + 20);
                    }
                    i++;
                }
                ActualizarEstadoAlarma();
                panelEspacioAereo.Invalidate();
            }
            else
            {
                new FormAviso("Aviso", "No hay pasos anteriores para deshacer.").ShowDialog();
            }

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ReiniciarSimulacion();
        }

        // Predice los conflictos futuros, muestra qué parejas de vuelos entrarán en conflicto 
        //y las velocidades que se proponen para evitarlo (sin aplicarlas)
        private void btnPredecir_Click(object sender, EventArgs e)
        {
            // Si las cruces ya están visibles, las quitamos.
            if (mostrandoCruces)
            {
                mostrandoCruces = false;
                cruces.Clear();
                textosCruces.Clear();
                panelEspacioAereo.Invalidate();
                return;
            }

            cruces = listaVuelos.PuntosConflicto(distanciaSeg, out textosCruces);

            if (cruces.Count == 0)
            {
                new FormAviso("Predicción de conflictos",
                              "No se prevén conflictos.").ShowDialog(this);
                return;
            }

            mostrandoCruces = true;
            panelEspacioAereo.Refresh();

            string mensaje = "";

            for (int i = 0; i < cruces.Count; i++)
            {
                Position punto = cruces[i];

                mensaje += "Conflicto entre " + textosCruces[i] +
                           ". Punto (" + punto.GetX().ToString("F0") +
                           ", " + punto.GetY().ToString("F0") + ")\n";
            }

            bool resuelto;
            double[] propuestas = listaVuelos.ProponerVelocidades(distanciaSeg, out resuelto);

            mensaje += "\nVelocidades propuestas:\n";
            bool hayCambios = false;

            for (int i = 0; i < listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = listaVuelos.GetFlightPlan(i);

                if (Math.Abs(propuestas[i] - plan.GetVelocidad()) > 0.001)
                {
                    mensaje += "• " + plan.GetId() + ": " + propuestas[i].ToString("F2") + "\n";
                    hayCambios = true;
                }
            }

            if (!hayCambios)
            {
                mensaje += "(No se ha encontrado ninguna solución)\n";
            }
            else if (!resuelto)
            {
                mensaje += "\nAviso: Aun con estas velocidades quedarían conflictos sin resolver.\n";
            }

            new FormAviso("Predicción de conflictos", mensaje).ShowDialog(this);
        }

        private void btnAplicarVel_Click(object sender, EventArgs e)
        {
            cruces.Clear();
            textosCruces.Clear();
            mostrandoCruces = false;
            PararAutomatica();

            FormVelocidades f = new FormVelocidades(listaVuelos);
            f.ShowDialog();

            if (f.HaAplicado())
            {
                ReiniciarSimulacion();
            }
        }

        // Abre el formulario que muestra el listado completo de vuelos y sus datos
        private void btnListaVuelos_Click(object sender, EventArgs e)
        {
            PararAutomatica();

            FormListaVuelos f = new FormListaVuelos(listaVuelos);
            f.ShowDialog();
        }

        // Indica al usuario cómo consultar los datos de los vuelos mediante la lista o haciendo clic en un avión
        private void btnDatos_Click(object sender, EventArgs e)
        {
            new FormAviso("Aviso", "Funcionalidad deshabilitada para listas en V2.").ShowDialog();
        }

        //Muestra los datos del vuelo clicado (ID, compañía, velocidad, posición) y la distancia con todos los demás
        private void avion_Click(object sender, EventArgs e)
        {
            PictureBox avionClicado = (PictureBox)sender;
            FlightPlan planSeleccionado = (FlightPlan)avionClicado.Tag;

            Compania? datos = BuscarCompania(planSeleccionado.GetCompany());
            string contacto;
            if (datos == null)
            {
                contacto = "Contacto: compañía no registrada\n";
            }
            else
            {
                contacto = "Teléfono: " + datos.GetTelefono() + "\n" +
                           "Email: " + datos.GetEmail() + "\n";
            }

            string info = "DATOS DEL VUELO\n" +
                  "----------------------------------------\n" +
                  "Identificador: " + planSeleccionado.GetId() + "\n" +
                  "Compañía: " + planSeleccionado.GetCompany() + "\n" +
                  contacto +
                  "Velocidad: " + planSeleccionado.GetVelocidad().ToString("F2") + "\n" +
                  "Posición actual: (" + planSeleccionado.GetCurrentPosition().GetX().ToString("F2") + ", " +
                                         planSeleccionado.GetCurrentPosition().GetY().ToString("F2") + ")\n\n" +
                  "DISTANCIA CON OTROS VUELOS\n" +
                  "----------------------------------------\n";

            int i = 0;
            int otrosVuelos = 0;
            while (i < listaVuelos.GetCount())
            {
                FlightPlan otroPlan = listaVuelos.GetFlightPlan(i);
                if (otroPlan != null && otroPlan != planSeleccionado)
                {
                    double d = planSeleccionado.Distancia(otroPlan);
                    info = info + "• " + otroPlan.GetId() + " (" + otroPlan.GetCompany() + "): " + d.ToString("F2") + "\n";
                    otrosVuelos++;
                }
                i++;
            }
            if (otrosVuelos == 0)
            {
                info = info + "No hay otros vuelos en el sector.";
            }

            // Mostramos el cuadro con toda la información
            new FormAviso("Información y Distancias - " + planSeleccionado.GetId(), info).ShowDialog();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Paramos el modo automático y reactivamos los botones manuales
            PararAutomatica();

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos de texto (*.txt)|*.txt";
            sfd.Title = "Guardar estado de la simulación";
            sfd.FileName = "Vuelos_Guardados.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    listaVuelos.GuardarEnArchivo(sfd.FileName);
                    new FormAviso("Aviso", "Simulación guardada correctamente.").ShowDialog();
                }
                catch (Exception ex)
                {
                    new FormAviso("Aviso", "Error al guardar el archivo: " + ex.Message).ShowDialog();
                }
            }
        }

        // Detiene el temporizador al cerrar el formulario de simulación
        private void FormSimulacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerSimulador.Stop();
        }

        // Dibuja las trayectorias, círculos de seguridad, aviones e identificadores en el panel
        private void panelEspacioAereo_Paint(object sender, PaintEventArgs e)
        {
            if (this.listaVuelos == null || this.listaVuelos.GetCount() == 0) return;

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Línea discontinua para la trayectoria pendiente
            Pen penTrayectoria = new Pen(Color.LimeGreen, 2);
            penTrayectoria.DashStyle = DashStyle.Custom;
            penTrayectoria.DashPattern = new float[] { 10, 6 };

            // Línea continua para la trayectoria recorrida
            Pen penRecorrida = new Pen(Color.LimeGreen, 2);

            Font fontID = new Font("Arial", 9, FontStyle.Bold);
            Brush brushID = Brushes.White;

            int centro = 10;
            int radioSeguridad = (int)this.distanciaSeg;
            int mitadAvion = 10;

            // Dibujar trayectorias
            for (int i = 0; i < this.listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = this.listaVuelos.GetFlightPlan(i);

                if (plan != null && !plan.EstaDestino())
                {
                    float curX = (float)plan.GetCurrentPosition().GetX() + centro;
                    float curY = (float)plan.GetCurrentPosition().GetY() + centro;

                    float finX = (float)plan.GetFinalPosition().GetX() + centro;
                    float finY = (float)plan.GetFinalPosition().GetY() + centro;

                    // Dibujar la trayectoria pendiente con línea discontinua
                    graphics.DrawLine(penTrayectoria, curX, curY, finX, finY);

                    // Obtener las posiciones anteriores del avión
                    Position[] historial = plan.GetHistorialPosiciones();

                    float anteriorX = curX;
                    float anteriorY = curY;

                    // Dibujar la trayectoria recorrida con línea continua
                    foreach (Position posicion in historial)
                    {
                        float x = (float)posicion.GetX() + centro;
                        float y = (float)posicion.GetY() + centro;

                        graphics.DrawLine(penRecorrida, anteriorX, anteriorY, x, y);

                        anteriorX = x;
                        anteriorY = y;
                    }
                }
            }

            penTrayectoria.Dispose();
            penRecorrida.Dispose();

            // Dibujar waypoints pasivos (si existen)
            List<Waypoint> waypoints = this.listaVuelos.GetWaypoints();
            if (waypoints != null && waypoints.Count > 0)
            {
                using (Pen penWp = new Pen(Color.Cyan, 2))
                using (SolidBrush brushWp = new SolidBrush(Color.Cyan))
                using (Font fontWp = new Font("Arial", 8, FontStyle.Bold))
                {
                    int radioWp = 6;
                    for (int w = 0; w < waypoints.Count; w++)
                    {
                        Waypoint wp = waypoints[w];
                        if (wp == null) continue;

                        int wx = (int)Math.Round(wp.GetX()) + centro;
                        int wy = (int)Math.Round(wp.GetY()) + centro;

                        Point[] rombo = new Point[]
                        {
                    new Point(wx, wy - radioWp),
                    new Point(wx + radioWp, wy),
                    new Point(wx, wy + radioWp),
                    new Point(wx - radioWp, wy)
                        };

                        graphics.DrawPolygon(penWp, rombo);
                        string textoWp = wp.GetNombre();

                        if (!string.IsNullOrEmpty(textoWp))
                        {
                            graphics.DrawString(textoWp, fontWp, brushWp, wx + 8, wy - 6);
                        }
                    }
                }
            }

            // Dibujar círculos de seguridad, aviones y comprobar conflictos
            for (int i = 0; i < this.listaVuelos.GetCount(); i++)
            {
                FlightPlan plan = this.listaVuelos.GetFlightPlan(i);
                PictureBox pb = this.dibujosAviones[i];

                if (plan != null && !plan.EstaDestino())
                {


                    int centroX = pb.Location.X + mitadAvion;
                    int centroY = pb.Location.Y + mitadAvion;
                    float destinoX = (float)(plan.GetFinalPosition().GetX() + centro);
                    float destinoY = (float)(plan.GetFinalPosition().GetY() + centro);

                    Color colorAvion = Color.DeepSkyBlue;

                    if (!plan.EstaDestino())
                    {
                        bool enConflicto = false;
                        for (int j = 0; j < this.listaVuelos.GetCount(); j++)
                        {
                            if (i != j)
                            {
                                FlightPlan otroPlan = this.listaVuelos.GetFlightPlan(j);
                                if (otroPlan != null && !otroPlan.EstaDestino() && plan.Conflicto(otroPlan, this.distanciaSeg))
                                {
                                    enConflicto = true;
                                    break;
                                }
                            }
                        }

                        Color colorCirculo;
                        int grosor;

                        if (enConflicto)
                        {
                            colorCirculo = Color.Red;
                            grosor = 3;
                            colorAvion = Color.Red;
                        }
                        else
                        {
                            colorCirculo = Color.Green;
                            grosor = 2;
                            colorAvion = Color.DeepSkyBlue;
                        }

                        using (Pen penSeguridad = new Pen(colorCirculo, grosor))
                        {
                            graphics.DrawEllipse(penSeguridad, centroX - radioSeguridad, centroY - radioSeguridad, radioSeguridad * 2, radioSeguridad * 2);
                        }
                    }
                    else
                    {
                        colorAvion = Color.Silver;
                    }

                    using (SolidBrush brushAvion = new SolidBrush(colorAvion))
                    {
                        DibujarAvion(graphics, brushAvion, centroX, centroY, destinoX, destinoY);
                    }

                    graphics.DrawString(plan.GetId(), fontID, brushID, pb.Location.X + 22, pb.Location.Y - 5);
                }
            }

            // Cruces rojas en los puntos de conflicto predichos
            if (this.mostrandoCruces)
            {
                using (Pen penCruz = new Pen(Color.Red, 3))
                {
                    int tam = 8;
                    for (int k = 0; k < this.cruces.Count; k++)
                    {
                        int cx = (int)Math.Round(this.cruces[k].GetX()) + centro;
                        int cy = (int)Math.Round(this.cruces[k].GetY()) + centro;

                        graphics.DrawLine(penCruz, cx - tam, cy - tam, cx + tam, cy + tam);
                        graphics.DrawLine(penCruz, cx - tam, cy + tam, cx + tam, cy - tam);
                    }
                }
            }
        }

        // Dibuja la silueta de un avión centrada en (x, y) y orientada hacia su destino
        private void DibujarAvion(Graphics g, Brush brocha, float x, float y, float destinoX, float destinoY)
        {
            float dx = destinoX - x;
            float dy = destinoY - y;
            float angulo = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);

            PointF[] silueta = new PointF[]
            {
        new PointF(11, 0),
        new PointF(3, 2),
        new PointF(-2, 10),
        new PointF(-5, 10),
        new PointF(-2, 2),
        new PointF(-9, 5),
        new PointF(-7, 0),
        new PointF(-9, -5),
        new PointF(-2, -2),
        new PointF(-5, -10),
        new PointF(-2, -10),
        new PointF(3, -2)
            };

            System.Drawing.Drawing2D.GraphicsState estado = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angulo);
            g.FillPolygon(brocha, silueta);
            g.Restore(estado);
        }


        // Si se hace clic sobre una cruz de conflicto, muestra entre qué vuelos es el conflicto
        private void panelEspacioAereo_MouseClick(object sender, MouseEventArgs e)
        {
            if (!mostrandoCruces)
            {
                return;
            }

            int centro = 10;        // mismo desplazamiento que usa el Paint
            double tolerancia = 12; // radio en píxeles alrededor de la cruz donde se acepta el clic

            for (int k = 0; k < cruces.Count; k++)
            {
                double cx = cruces[k].GetX() + centro;
                double cy = cruces[k].GetY() + centro;
                double distancia = Math.Sqrt((e.X - cx) * (e.X - cx) + (e.Y - cy) * (e.Y - cy));

                if (distancia <= tolerancia)
                {
                    MessageBox.Show("En este punto hay conflicto entre los vuelos " + textosCruces[k] + ".",
                                    "Conflicto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        // Busca en la base de datos los datos de contacto de una compañía; devuelve null si no está registrada
        private Compania BuscarCompania(string nombre)
        {
            GestionCompanias gc = new GestionCompanias();
            try
            {
                if (!gc.Iniciar())
                {
                    return null;
                }
                return gc.Buscar(nombre);
            }
            catch
            {
                return null;
            }
            finally
            {
                gc.Cerrar();
            }


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void rbWaypoint_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAplicarRumbo_Click(object sender, EventArgs e)
        {
            // Aseguramos que la simulación esté pausada antes de cambiar el rumbo
            PararAutomatica();

            if (listaVuelos == null || cmbAvionRumbo.SelectedIndex < 0)
            {
                new FormAviso("Aviso", "Selecciona un avión primero.").ShowDialog();
                return;
            }

            FlightPlan avion = listaVuelos.GetFlightPlan(cmbAvionRumbo.SelectedIndex);
            if (avion == null) return;

            // Comprueba que el avión sigue en el espacio aéreo
            if (avion.EstaDestino())
            {
                new FormAviso("Aviso", "El avión ya ha salido del sector.").ShowDialog();
                return;
            }

            if (rbGrados.Checked)
            {
                if (double.TryParse(txtGrados.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double grados))
                {
                    avion.CambiarRumboGrados(grados);
                    avion.ExtenderHastaBordeSector(panelEspacioAereo.ClientSize.Width - 20,
                                    panelEspacioAereo.ClientSize.Height - 20);
                }
                else
                {
                    new FormAviso("Aviso", "Introduce un valor numérico válido en grados.").ShowDialog();
                    return;
                }
            }
            else if (rbWaypoint.Checked)
            {
                if (cmbWaypoint.SelectedIndex < 0)
                {
                    new FormAviso("Aviso", "No hay ningún waypoint seleccionado.").ShowDialog();
                    return;
                }

                Waypoint wp = listaVuelos.GetWaypoint(cmbWaypoint.SelectedIndex);
                if (wp != null)
                {
                    avion.DirigirAWaypoint(wp);
                    avion.ExtenderHastaBordeSector(panelEspacioAereo.ClientSize.Width - 20,
                              panelEspacioAereo.ClientSize.Height - 20);
                }
            }
            else
            {
                new FormAviso("Aviso", "Marca si quieres cambiar el rumbo por grados o hacia un waypoint.").ShowDialog();
                return;
            }
            dibujosAviones[cmbAvionRumbo.SelectedIndex].Visible = !avion.EstaDestino();
            panelEspacioAereo.Invalidate();
        }

        private void ActualizarCombosRumbo()
        {
            cmbAvionRumbo.Items.Clear();
            if (listaVuelos != null)
            {
                for (int i = 0; i < listaVuelos.GetCount(); i++)
                {
                    FlightPlan p = listaVuelos.GetFlightPlan(i);
                    if (p != null)
                    {
                        cmbAvionRumbo.Items.Add(p.GetId());
                    }
                }
            }
            if (cmbAvionRumbo.Items.Count > 0)
                cmbAvionRumbo.SelectedIndex = 0;

            cmbWaypoint.Items.Clear();
            if (listaVuelos != null && listaVuelos.GetWaypoints() != null)
            {
                foreach (Waypoint wp in listaVuelos.GetWaypoints())
                {
                    if (wp != null)
                    {
                        cmbWaypoint.Items.Add(wp.GetNombre());
                    }
                }
            }
            if (cmbWaypoint.Items.Count > 0)
                cmbWaypoint.SelectedIndex = 0;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        // Carga uno de los 3 espacios aéreos predefinidos con su red de waypoints

        private void CargarEspacioAereo(int indiceEspacio)
        {
            if (listaVuelos == null) return;

            listaVuelos.LimpiarWaypoints();

            switch (indiceEspacio)
            {
                case 0:
                    listaVuelos.AddWaypoint("WP_N1", 220, 90);
                    listaVuelos.AddWaypoint("WP_C1", 500, 280);
                    listaVuelos.AddWaypoint("WP_S1", 780, 460);
                    break;

                case 1:
                    listaVuelos.AddWaypoint("WP_O2", 140, 320);
                    listaVuelos.AddWaypoint("WP_M2", 480, 140);
                    listaVuelos.AddWaypoint("WP_E2", 860, 300);
                    break;

                case 2:
                    listaVuelos.AddWaypoint("WP_A3", 260, 430);
                    listaVuelos.AddWaypoint("WP_B3", 540, 390);
                    listaVuelos.AddWaypoint("WP_C3", 760, 150);
                    break;
            }

            ActualizarCombosRumbo();
            panelEspacioAereo.Invalidate();
        }

        private void btnGuardarCambiosVuelo_Click(object sender, EventArgs e)
        {
            CambiosVelocidad cambios = CambiosVelocidad.CrearDesdeVuelos(listaVuelos);

            if (cambios.GetCount() == 0)
            {
                MessageBox.Show(this,
                                "No hay cambios de velocidad ni de trayectoria para guardar.",
                                "Cambios de vuelo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                this,
                "Se guardarán los cambios definitivos de " + cambios.GetCount() +
                " vuelo(s).\n¿Quieres generar el fichero?",
                "Confirmar guardado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Guardar cambios de vuelo";
                dialogo.Filter = "Archivos de texto (*.txt)|*.txt";
                dialogo.FileName = "Cambios_Vuelo.txt";
                dialogo.OverwritePrompt = true;
                dialogo.RestoreDirectory = true;

                if (dialogo.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    cambios.GuardarEnArchivo(dialogo.FileName);
                    MessageBox.Show(this,
                                    "Fichero guardado en:\n" + dialogo.FileName,
                                    "Cambios de vuelo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                                    "No se pudo guardar el fichero.\n" + ex.Message,
                                    "Error al guardar",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }

        private void btnCompanias_Click(object sender, EventArgs e)
        {
            PararAutomatica();

            using (FormCompanias formulario = new FormCompanias())
            {
                formulario.ShowDialog(this);
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}