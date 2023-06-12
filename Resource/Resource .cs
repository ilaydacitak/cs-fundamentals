using MainDAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;

namespace MainResource
{
    public class Resource
    {

        public static HttpResponseMessage BasicIndexHtml()
        {
            var response = new HttpResponseMessage();
            response.Content = new StringContent("<div>Hello World</div>");
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/html");
            return response;

            
        }

        public static HttpResponseMessage IndexHtml()
        { 

            var fileContents = File.ReadAllText(@"C:\\Users\\ilayda.citak\\source\\repos\\MainService\\Resource\\Index.html");
            HttpResponseMessage response = new HttpResponseMessage();
            response.Content = new StringContent(fileContents, Encoding.UTF8, "text/html");
            return response;


        }
    }
}