using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatSocketApp
{
    public partial class FormClient : Form
    {
        TcpClient client;         // Server’a bağlanacak istemci
        NetworkStream stream;     // Veri akışı
        Thread receiveThread;     // Mesaj alma thread’i

        public FormClient()
        {
            InitializeComponent();
        }

        // Form yüklendiğinde varsayılan değerler
        private void FormClient_Load(object sender, EventArgs e)
        {
            txtIP.Text = "127.0.0.1";  // Default localhost
            txtPort.Text = "9000";     // Default port
        }

        // ▶️ "Bağlan" butonuna tıklanınca
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string ip = txtIP.Text;
                int port = int.Parse(txtPort.Text);

                client = new TcpClient();
                client.Connect(ip, port);
                stream = client.GetStream();

                lstMessages.Items.Add("✅ Sunucuya bağlanıldı.");

                // Mesajları dinleyecek thread
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        // 💬 Sunucudan gelen mesajları alma
        private void ReceiveMessages()
        {
            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    lstMessages.Invoke((MethodInvoker)(() =>
                        lstMessages.Items.Add("Sunucu: " + message)
                    ));
                }
            }
            catch
            {
                lstMessages.Invoke((MethodInvoker)(() =>
                    lstMessages.Items.Add("❌ Sunucu bağlantısı kesildi.")
                ));
            }
        }

        // 📤 Mesaj gönderme butonu
        private void btnSend_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gönder butonu çalıştı!");


            try
            {
                if (stream != null && stream.CanWrite)
                {
                    string message = txtMessage.Text;
                    byte[] data = Encoding.UTF8.GetBytes(message);
                    stream.Write(data, 0, data.Length);

                    lstMessages.Items.Add("Ben: " + message);
                    txtMessage.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
            }


        }

        // 🔌 Form kapanınca bağlantıyı kapat
        private void FormClient_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                stream?.Close();
                client?.Close();
            }
            catch { }
        }

      
    }
}

