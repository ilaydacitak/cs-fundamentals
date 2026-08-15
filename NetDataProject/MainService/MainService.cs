using Microsoft.Owin.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static MainService.FileLoger;
using Topshelf;
using MainApi;

namespace MainService
{
    public class MainService
    {
        private bool isStopRequestReceived;

        private IDisposable _server = null;


        // Servis başladığında bu metod tetiklenecektir. 
        // Burada servisin başlatıldığında dair bir log yazarak, asenkron olarak sürekli çalışacak olan metodu tetikliyoruz.
        private IDisposable _webapp;



        public void OnStart()
        {
            string message = $"Servis başladı.";
            FileLogger.WriteLog(message);
            Task.Run(() => InitService());

            string baseAddress = "http://localhost:9001/";

            _server = WebApp.Start<Startup>(url: baseAddress);
        }

        // Servise stop isteği geldiğinde, InitService() metodundaki while döngüsünden çıkmak üzere isStopRequestReceived değerini true olarak set ediyoruz.
        public void OnStop()
        {
            isStopRequestReceived = true;
            string message = $"Servis durdu.";
            FileLogger.WriteLog(message);

            _webapp?.Dispose();
        }

        // Servisin durdurulma isteği geldiğinde, bu da bizim için bir stop durumudur. Stop isteği ile aynı işlemleri yapıyoruz.
        public void OnPause()
        {
            isStopRequestReceived = true;
            string message = $"Servis duraklatıldı.";
            FileLogger.WriteLog(message);
        }

        // Pause sonrası devam etmesi için isStopRequestReceived false yapılarak while döngüsünü tekrar aktifleştiriyoruz
        public void OnContinue()
        {
            isStopRequestReceived = false;
            string message = $"Servis devam ettirildi.";
            FileLogger.WriteLog(message);
        }

        // Bizim servisimizin business kısmı burası. Sürekli çalışan bir while döngüsü içerisinde her saniye bir log atıyor.
        private void InitService()
        {
            while (!isStopRequestReceived)
            {
                string message = "Servis çalışıyor.";
                FileLogger.WriteLog(message);
                Thread.Sleep(1000);
            }
        }
    }
}
