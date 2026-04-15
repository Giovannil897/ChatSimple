using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
namespace ChatSimple
{

    public partial class Form1 : Form
    {
        private List<TcpClient> listaClientes = new List<TcpClient>();
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;
        public Form1()
        {
            InitializeComponent();

        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Esta aplicacion es el servidor?", "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            try
            {
                if (resultado == DialogResult.Yes)
                {
                    int port = int.Parse(txtPuerto.Text);
                    TcpListener server = new TcpListener(IPAddress.Any, port);
                    server.Start();
                    string ip = getIp();
                    rtxtMensajes.AppendText("servidor iniciado en la ip: " + ip + " puerto: " + port + "\n");
                    //esperar a que un cliente se conecte de manera asincrona
                    while (true)
                    {
                        TcpClient clienteNuevo = await server.AcceptTcpClientAsync();
                        listaClientes.Add(clienteNuevo); 
                        rtxtMensajes.AppendText("Un nuevo usuario se ha unido!\n");
                        configurarStreams(clienteNuevo);
                        _ = RecibirMensajes(clienteNuevo);
                    }
                    
                }
                else
                {
                    try
                    {
                        string ip = txtIP.Text;
                        int port = int.Parse(txtPuerto.Text);
                        client = new TcpClient();
                        rtxtMensajes.AppendText("Intentando conectar al servidor...\n");
                        await client.ConnectAsync(IPAddress.Parse(ip), port);
                        rtxtMensajes.AppendText("¡Conectado con éxito!\n");
                        listaClientes.Add(client);
                        configurarStreams(client);
                        _ = RecibirMensajes(client);
                    }
                    catch (Exception ex)
                    {
                        rtxtMensajes.AppendText("Error: " + ex.Message + "\n");
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void configurarStreams(TcpClient clienteActual)
        {
            NetworkStream Stream = clienteActual.GetStream();
            reader = new StreamReader(Stream);
            writer = new StreamWriter(Stream) { AutoFlush = true };

        }
        private async Task RecibirMensajes(TcpClient clienteActual)
        {
            StreamReader lectorIndividual = new StreamReader(clienteActual.GetStream());
            try
            {
                while (clienteActual != null && clienteActual.Connected)
                {
                    string mensaje = await lectorIndividual.ReadLineAsync();
                    if (mensaje != null)
                    {
                        rtxtMensajes.Invoke((MethodInvoker)delegate
                        {
                            rtxtMensajes.AppendText("Mensaje recibido: " + mensaje + "\n");
                        });
                    }
                }
            }
            catch (Exception)
            {
                
            }
        }
        private async void EnviarATodos(string mensaje)
        {
            foreach (TcpClient c in listaClientes)
            {
                if (c.Connected)
                {
                    StreamWriter sw = new StreamWriter(c.GetStream()) { AutoFlush = true };
                    await sw.WriteLineAsync(mensaje);
                }
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            string mensaje = txtMensaje.Text;
            foreach (TcpClient c in listaClientes.ToList())
            {
                try
                {
                    if (c.Connected)
                    {
                        StreamWriter sw = new StreamWriter(c.GetStream()) { AutoFlush = true };
                        await sw.WriteLineAsync(mensaje);
                    }
                }
                catch
                {
                    listaClientes.Remove(c);
                }
            }

            rtxtMensajes.AppendText("Yo: " + mensaje + "\n");
            txtMensaje.Clear();

        }
        private string getIp()
        {
            string hostname = Dns.GetHostName();
            string myip = "";
            IPHostEntry hostEntry = Dns.GetHostEntry(hostname);
            foreach (IPAddress ip in hostEntry.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    myip = ip.ToString();
                    break;
                }
            }
            return myip;
        }
    }
}
