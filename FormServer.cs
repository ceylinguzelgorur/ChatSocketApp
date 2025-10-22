using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatSocketApp
{
    public partial class FormServer : Form
    {
        Socket serverSocket;       // Sunucunun ana soketi
        Socket clientSocket;       // Bağlanan istemci
        Thread listenThread;       // Bağlantı dinleme iş parçacığı

        public FormServer()
        {
            InitializeComponent();
        }

        // 🧠 Form yüklendiğinde çalışır
        private void FormServer_Load(object sender, EventArgs e)
        {
            if (txtPort != null)
                txtPort.Text = "9000"; // Varsayılan port
        }

        // ▶️ "Sunucuyu Başlat" butonuna tıklanınca
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(txtPort.Text);
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, port);

                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(endPoint);
                serverSocket.Listen(5); // Maksimum 5 bekleyen bağlantı

                listenThread = new Thread(ListenClients);
                listenThread.IsBackground = true;
                listenThread.Start();

                lstMessages.Items.Add("✅ Sunucu başlatıldı. Port: " + port);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // 👂 Bağlantı dinleme metodu
        private void ListenClients()
        {
            while (true)
            {
                try
                {
                    clientSocket = serverSocket.Accept(); // Yeni istemci bağlandı
                    lstMessages.Invoke((MethodInvoker)(() =>
                        lstMessages.Items.Add("🔗 Yeni istemci bağlandı!")
                    ));

                    Thread receiveThread = new Thread(ReceiveMessages);
                    receiveThread.IsBackground = true;
                    receiveThread.Start();
                }
                catch
                {
                    break;
                }
            }
        }

        // 💬 Mesajları alma metodu
        private void ReceiveMessages()
        {
            while (true)
            {
                try
                {
                    byte[] buffer = new byte[1024];
                    int received = clientSocket.Receive(buffer);
                    string msg = Encoding.UTF8.GetString(buffer, 0, received);

                    lstMessages.Invoke((MethodInvoker)(() =>
                        lstMessages.Items.Add("💬 " + msg)
                    ));
                }
                catch
                {
                    lstMessages.Invoke((MethodInvoker)(() =>
                        lstMessages.Items.Add("❌ İstemci bağlantısı kesildi.")
                    ));
                    break;
                }
            }
        }

        // 📤 Mesaj gönderme butonu
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                byte[] data = Encoding.UTF8.GetBytes(txtMessage.Text);
                clientSocket.Send(data);
                lstMessages.Items.Add("📤 Sunucu: " + txtMessage.Text);
                txtMessage.Clear();
            }
        }

        // 🧹 Form kapanınca bağlantıyı sonlandır
        private void FormServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                serverSocket?.Close();
                clientSocket?.Close();
            }
            catch { }
        }

       
    }
}
