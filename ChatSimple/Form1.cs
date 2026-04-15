using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
namespace ChatSimple
{

    public partial class Form1 : Form
    {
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
                    client = await server.AcceptTcpClientAsync();
                    rtxtMensajes.AppendText("Cliente conectado!\n");
                    configurarStreams();
                    _ = RecibirMensajes();
                    }
                    
                }
                else
                {
                    string ip = txtIP.Text;
                    int port = int.Parse(txtPuerto.Text);
                    client = new TcpClient();
                    rtxtMensajes.AppendText("Intentando conectar al servidor...\n");
                    await client.ConnectAsync(IPAddress.Parse(ip), port);
                    rtxtMensajes.AppendText("Conectado\n");
                    configurarStreams();
                    _ = RecibirMensajes();
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void configurarStreams()
        {
            NetworkStream Stream = client.GetStream();
            reader = new StreamReader(Stream);
            writer = new StreamWriter(Stream) { AutoFlush = true };

        }
        private async Task RecibirMensajes()
        {
            try
            {
                while (client != null && client.Connected)
                {
                    string mensaje = await reader.ReadLineAsync();
                    if (mensaje != null)
                    {
                        rtxtMensajes.Invoke((MethodInvoker)delegate
                        {
                            rtxtMensajes.AppendText("Extraño: " + mensaje + "\n");
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                rtxtMensajes.Invoke((MethodInvoker)delegate
                {
                    rtxtMensajes.AppendText("Cliente Desconectado\n");
                });

            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if(client!=null &&client.Connected && !string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                try
                {
                    string mensaje = txtMensaje.Text;
                    await writer.WriteLineAsync(mensaje);
                    rtxtMensajes.AppendText("Yo: " + mensaje + "\n");
                    txtMensaje.Clear();
                }
                catch (Exception ex)
                {

                }
            }
            else
            {
                MessageBox.Show("No estas conectado a ningun servidor o el mensaje esta vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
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
