using Microsoft.Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MainApi
{
    internal class OwinCrossMiddleware : OwinMiddleware
    {
        public OwinCrossMiddleware(OwinMiddleware next) : base(next)
        { 
        }

        public override async Task Invoke(IOwinContext context)
        {
            var request = context.Request;
            var response = context.Response;

            response.OnSendingHeaders(state =>
            {
                var resp = (IOwinResponse)state;

                // without this headers -> client apps will be blocked to consume data from this api
                if (!resp.Headers.ContainsKey("Access-Control-Allow-Origin"))
                    resp.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });
                if (!resp.Headers.ContainsKey("Access-Control-Allow-Headers"))
                    resp.Headers.Add("Access-Control-Allow-Headers", new[] { "*" });
                if (!resp.Headers.ContainsKey("Access-Control-Allow-Methods"))
                    resp.Headers.Add("Access-Control-Allow-Methods", new[] { "*" });


                // by default owin is blocking options not from same origin with MethodNotAllowed
                if (resp.StatusCode == (int)HttpStatusCode.MethodNotAllowed && HttpMethod.Options == new HttpMethod(request.Method))
                {
                    resp.StatusCode = (int)HttpStatusCode.OK;
                    resp.ReasonPhrase = HttpStatusCode.OK.ToString();
                }
            }, response);

            await Next.Invoke(context);
        }
    }
}
