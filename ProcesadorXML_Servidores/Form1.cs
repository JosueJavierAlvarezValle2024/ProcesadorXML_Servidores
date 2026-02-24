using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ProcesadorXML_Servidores
{
    public partial class Form1 : Form
    {

        Dictionary<string, ServidorInfo> baseDatosServidores = new Dictionary<string, ServidorInfo>();
        public Form1()
        {
            InitializeComponent();
            lstServidores.SelectedIndexChanged += LstServidores_SelectedIndexChanged;
        }

        private void btnCargarXML_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Archivos XML (*.xml)|*.xml";
            dialog.Title = "Selecciona el archivo de configuración";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ProcesarXML(dialog.FileName);
            }
        }

        private void ProcesarXML(string ruta)
        {
            try
            {
                lstServidores.Items.Clear();
                baseDatosServidores.Clear();
                txtDetalles.Clear();


                XDocument documento = XDocument.Load(ruta);


                IEnumerable<XElement> nodosServidores = documento.Root.Elements("Servidor");

                foreach (XElement nodo in nodosServidores)
                {

                    ServidorInfo nuevoServer = new ServidorInfo();


                    nuevoServer.ID = nodo.Attribute("ID")?.Value;


                    nuevoServer.Nombre = nodo.Element("Nombre")?.Value;
                    nuevoServer.IP = nodo.Element("IP")?.Value;
                    nuevoServer.SistemaOperativo = nodo.Element("OS")?.Value;


                    var servicios = nodo.Element("Servicios")?.Elements("Servicio");
                    if (servicios != null)
                    {
                        foreach (XElement srv in servicios)
                        {
                            nuevoServer.ServiciosInstalados.Add(srv.Value);
                        }
                    }

                    baseDatosServidores.Add(nuevoServer.Nombre, nuevoServer);
                    lstServidores.Items.Add(nuevoServer.Nombre);
                }

                MessageBox.Show($"¡Se encontraron {lstServidores.Items.Count} servidores en el XML!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar el XML. Revisa el formato.\n" + ex.Message);
            }
        }

        private void LstServidores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstServidores.SelectedItem == null) return;

            string nombreSeleccionado = lstServidores.SelectedItem.ToString();
            ServidorInfo info = baseDatosServidores[nombreSeleccionado];

            
            txtDetalles.Text = $"--- DETALLES DEL EQUIPO ---\r\n";
            txtDetalles.Text += $"ID de Hardware: {info.ID}\r\n";
            txtDetalles.Text += $"Sistema Operativo: {info.SistemaOperativo}\r\n";
            txtDetalles.Text += $"Dirección IP: {info.IP}\r\n\r\n";
            txtDetalles.Text += $"--- SERVICIOS ACTIVOS ---\r\n";

            foreach (string servicio in info.ServiciosInstalados)
            {
                txtDetalles.Text += $"- {servicio}\r\n";
            }
        }

        
        public class ServidorInfo
        {
            public string ID { get; set; }
            public string Nombre { get; set; }
            public string IP { get; set; }
            public string SistemaOperativo { get; set; }
            public List<string> ServiciosInstalados { get; set; } = new List<string>();
        }



    }
}
