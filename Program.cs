using System;
using System.Threading;
using System.Windows.Forms;

namespace ChatSocketApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Server formunu oluştur
            FormServer serverForm = new FormServer();

            // İstediğin kadar client açabilirsin, örnek: 2 client
            Thread clientThread1 = new Thread(() => Application.Run(new FormClient()));
            Thread clientThread2 = new Thread(() => Application.Run(new FormClient()));

            clientThread1.SetApartmentState(ApartmentState.STA);
            clientThread2.SetApartmentState(ApartmentState.STA);

            clientThread1.Start();
            clientThread2.Start();

            // Server'ı ana thread'de çalıştır
            Application.Run(serverForm);
        }
    }
}
