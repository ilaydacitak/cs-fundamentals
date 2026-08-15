using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace MainService
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var hostRun = HostFactory.Run(
                x => {
                    x.Service<MainService>(service =>
                    {
                        service.ConstructUsing(() => new MainService());
                        service.WhenStarted(s => s.OnStart());
                        service.WhenStopped(s => s.OnStop());
                        service.WhenPaused(s => s.OnPause());
                        service.WhenContinued(s => s.OnContinue());
                    });
                    x.RunAsLocalSystem();
                    x.StartAutomatically();
                    x.SetServiceName("MainService");
                    x.SetDisplayName("MainService");
                    x.SetDescription(@"MainService description.");
                });
            var exitCode = (int)Convert.ChangeType(hostRun, hostRun.GetTypeCode());
            Environment.ExitCode = exitCode;
        }
    }
}
