using Microsoft.Owin.FileSystems;
using Microsoft.Owin.StaticFiles;
using Owin;
using System.IO;
using System;
using System.Web.Http;
using Microsoft.Owin.StaticFiles.ContentTypes;
using Swashbuckle.Application;

namespace MainApi
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Configure Web API for self-host. 
            var config = new HttpConfiguration();

            config
            .EnableSwagger(c =>
            {
                c.SingleApiVersion("v1", "MainApi");
            })
            .EnableSwaggerUi();


            //config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            app.Use(typeof(OwinCrossMiddleware));

            app.UseWebApi(config);

            var fileSystem = new PhysicalFileSystem(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebRoot"));
            var tmpFileServeOptions = new FileServerOptions()
            {
                EnableDirectoryBrowsing = true,
                EnableDefaultFiles = true,
                DefaultFilesOptions = { DefaultFileNames = new [] {"Query.html" , "index.html" } },
                FileSystem = fileSystem,
                StaticFileOptions = { ContentTypeProvider = new Provider() },
                RequestPath = new Microsoft.Owin.PathString("/NewHtml")


            };
            app.UseFileServer(tmpFileServeOptions);


        }

        public class Provider : FileExtensionContentTypeProvider
        {
            public Provider()
            {
                Mappings.Add(".json", "application/json");
            }
        }


    }
}

