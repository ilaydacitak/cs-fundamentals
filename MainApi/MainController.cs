using BLL;
using MainDAL;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using System.Web.Http;


namespace MainApi
{
    public class MainController : ApiController
    {
        private BLL.Bll bll;
        public MainController()
        {
            bll = new BLL.Bll();
        }

        [Route("api/Main/GetAll")]
        [HttpGet]
        public List<TBLKRTMAS> GetAll()
        {
            return bll.GetBll();
        }

        // GET api/ef/5
        [HttpGet]
        [Route("api/Main/Get/{*id}")]
        public TBLKRTMAS Get(int id)
        {
            return bll.GetSpec(id);
        }

        // POST api/values 
        [HttpPost]
        public void Post([FromBody] TBLKRTMAS newList)
        {
            bll.checkINCKEYNO(newList);
        }

        [HttpDelete]
        public void Delete(int id)
        {
            bll.CheckDel(id);
        }

        [HttpPut]
        public void Put(int id, [FromBody] TBLKRTMAS tbl)
        {
            bll.CheckUpdate(id, tbl);
        }

        [Route("api/Main/GetHtml")]
        public HttpResponseMessage GetHtml()
        {
            return bll.connectHtml();
        }

        [Route("api/Main/GetIndexHtml")]
        [HttpGet()]
        public List<TBLKRTMAS> GetIndexHtml()
        {
            
            var data = bll.GetBll();
            return data;

        }

        [Route("api/Main/IndexHtml")]
        [HttpGet()]
        public HttpResponseMessage IndexHtml()
        {
            return bll.IndextHtml();
        }

        [HttpGet]
        [Route("api/Main/GetExcel")]
        public HttpResponseMessage GetExcel()
        {
           return bll.GetExcel(GetAll());
        }

        [HttpGet]
        [Route("api/Main/GetPDF")]
        public HttpResponseMessage GetPDF()
        {
            return bll.GetPDF(GetAll());
        }

        [Route("api/Main/QuerySearch/{query}")]
        [HttpGet()]
        public List<Dictionary<string, object>> QuerySearch(string query)
        {

            var data = bll.QuerySearch(query);
            return data;

        }
        [Route("api/Main/QuerySearchNew/{query}")]
        [HttpGet()]
        public MyResult QuerySearchNew(string query)
        {

            var data = bll.QuerySearchNew(query);
            return data;

        }

        /*private MyCustomSearchResult
        {
            List < ColumnInfo > Columns
            List<Dictionary<string, object>> Rows;
        }*/






    }
}
