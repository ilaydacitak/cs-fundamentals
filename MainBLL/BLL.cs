using MainDAL;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.IO;
using System.Data;
using ClosedXML.Excel;
using System.Reflection;
using System.Net.Http.Headers;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using iTextSharp.tool.xml;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Data.Entity;
using System;
using System.Threading;
using System.Diagnostics;

namespace BLL
{
    public class Bll
    {
        private Dal dal;

        public Bll()
        {
            dal = new Dal();
        }

        LogoDBEntities sbtEntity = new LogoDBEntities();

        public class MyDbContext : DbContext
        {
            public MyDbContext() : base("name=MyDbContext") { }
            public DbSet<TBLKRTMAS> TBLKRTMAS { get; set; }
            // diğer DbSet tanımları
        }

        public void checkINCKEYNO(TBLKRTMAS newList)
        {
            if (newList.KAYITYAPANKUL != null)
            {
                dal.Add(newList);
            }
        }


        public TBLKRTMAS GetSpec(int id)
        {
            TBLKRTMAS certain = sbtEntity.TBLKRTMAS.Where(s => s.INCKEYNO == id)
                                                .FirstOrDefault<TBLKRTMAS>();


            return dal.speList(certain);

        }

        public List<TBLKRTMAS> GetBll()
        {
            if (dal.List().Count != 0)
            {

                return dal.List();

            }
            return null;


        }

        public void CheckDel(int id)
        {
            dal.Delete(id);
        }

        public void CheckUpdate(int id, TBLKRTMAS tbl)
        {
            dal.Update(id, tbl);
        }

        public HttpResponseMessage connectHtml()
        {
            return MainResource.Resource.BasicIndexHtml();

        }

        public HttpResponseMessage IndextHtml()
        {
            return MainResource.Resource.IndexHtml();

        }

        public MyResult QuerySearchNew(string query)
        {

            MyResult myResult = new MyResult();
            Stopwatch stopwatch = new Stopwatch();

            try
            {
                using (var db = new LogoDBEntities())
                {
                    var result = new List<Dictionary<string, object>>();

                    using (var command = db.Database.Connection.CreateCommand())
                    {
                        command.CommandText = query;
                        db.Database.Connection.Open();
                        
                        stopwatch.Start();

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i).GetValue();
                                }

                                result.Add(row);
                            }
                        }
                        stopwatch.Stop();

                        
                    }

                    TimeSpan timeSpan = stopwatch.Elapsed;

                    myResult.IsSuccess = true;
                    myResult.Data= result;
                    myResult.timeSpan = timeSpan;
                    return myResult;
                }
            }
            catch(Exception e)
            {

                myResult.IsSuccess= false;
                myResult.ErrorDescription = e.Message;
                return myResult;
            }
        }
        public List<Dictionary<string, object>> QuerySearch(string query)
        {
            using (var db = new LogoDBEntities())
            {
                var result = new List<Dictionary<string, object>> ();

                using (var command = db.Database.Connection.CreateCommand())
                {
                    command.CommandText = query;
                    db.Database.Connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                            }

                            result.Add(row);
                        }
                    }
                }

                return result;
            }
        }

        public HttpResponseMessage GetExcel(List<TBLKRTMAS> itemList)
        {
            DataTable table = new DataTable();
            PropertyInfo[] props = typeof(TBLKRTMAS).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in props)
            {
                if (prop.Name == "INCKEYNO" || prop.Name == "KRTKODU" || prop.Name == "ACIKLAMA")
                {
                    table.Columns.Add(prop.Name, prop.PropertyType);
                }
            }

            foreach (TBLKRTMAS item in itemList)
            {
                DataRow row = table.NewRow();

                foreach (PropertyInfo prop in props)
                {
                    if (prop.Name == "INCKEYNO" || prop.Name == "KRTKODU" || prop.Name == "ACIKLAMA")
                    {
                        row[prop.Name] = prop.GetValue(item, null);
                    }
                }

                table.Rows.Add(row);
            }


            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(table, "Veriler");


                HttpResponseMessage response = new HttpResponseMessage();
                MemoryStream memoryStream = new MemoryStream();
                wb.SaveAs(memoryStream);
                response.Content = new ByteArrayContent(memoryStream.ToArray());
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "veriler.xlsx"
                };
                response.StatusCode = HttpStatusCode.OK;
                return response;
            }

        }

        public HttpResponseMessage GetPDF(List<TBLKRTMAS> itemList)
        {
            DataTable table = new DataTable();
            PropertyInfo[] props = typeof(TBLKRTMAS).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in props)
            {
                if (prop.Name == "INCKEYNO" || prop.Name == "KRTKODU" || prop.Name == "ACIKLAMA")
                {
                    table.Columns.Add(prop.Name, prop.PropertyType);
                }
            }

            foreach (TBLKRTMAS item in itemList)
            {
                DataRow row = table.NewRow();

                foreach (PropertyInfo prop in props)
                {
                    if (prop.Name == "INCKEYNO" || prop.Name == "KRTKODU" || prop.Name == "ACIKLAMA")
                    {
                        row[prop.Name] = prop.GetValue(item, null);
                    }
                }

                table.Rows.Add(row);
            }

            GridView gridView = new GridView();
            gridView.DataSource = table;
            gridView.DataBind();

            StringWriter stringWriter = new StringWriter();
            HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
            gridView.RenderControl(htmlTextWriter);

            string html = stringWriter.ToString();


            MemoryStream outputStream = new MemoryStream();
            Document document = new Document();
            PdfWriter writer = PdfWriter.GetInstance(document, outputStream);


            document.Open();
            StringReader htmlReader = new StringReader(html);
            XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, htmlReader);
            document.Close();

            HttpResponseMessage response = new HttpResponseMessage();
            response.Content = new ByteArrayContent(outputStream.ToArray());
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
            response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
            {
                FileName = "datatable.pdf"
            };

            return response;
        }

    }


}




