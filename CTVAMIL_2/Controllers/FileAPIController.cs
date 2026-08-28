using CTVAMIL_2.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace CTVAMIL_2.Controllers
{
    public class FileAPIController : ApiController
    {

        [HttpPost]
        [Route("api/FileAPI/SaveFile")]
        public HttpResponseMessage SaveFile()
        {
            int userid = Convert.ToInt32(HttpContext.Current.Request.Form["hdnUser"]);
            string docName = HttpContext.Current.Request.Form["docName"];
            bool isActive = HttpContext.Current.Request.Form["checkActive"] == "on" ? true : false;
            string description = HttpContext.Current.Request.Form["docDescription"];

            //Create HTTP Response.
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);

            //Insert the File to Database Table.
            CTV_AmilEntities entities = new CTV_AmilEntities();

            //Read the File data from Request.Form collection.
            HttpPostedFile postedFile = HttpContext.Current.Request.Files[0];

            //Convert the File data to Byte Array.
            byte[] bytes;
            using (BinaryReader br = new BinaryReader(postedFile.InputStream))
            {
                bytes = br.ReadBytes(postedFile.ContentLength);
            }

            byte menuSequence;
            menuSequence = Convert.ToByte(HttpContext.Current.Request.Form["menuSequence"]);
            Document file = new Document
            {
                Name = docName, //Path.GetFileNameWithoutExtension(postedFile.FileName),
                ContentType = postedFile.ContentType,
                Data = bytes,
                Filename = Path.GetFileName(postedFile.FileName),
                IsActive = isActive,
                MenuSequence = menuSequence,
                AddBy = userid,
                AddDate = DateTime.Now,
                Description = description,
                UpdateBy = userid,
                UpdateDate = DateTime.Now,
                Divider = false
            };

            entities.Documents.Add(file);
            entities.SaveChanges();
            return Request.CreateResponse(HttpStatusCode.OK, new { id = file.DocumentID, Name = file.Name });


        }

        [HttpPost]
        [Route("api/FileAPI/GetFiles")]
        public HttpResponseMessage GetFiles()
        {
            CTV_AmilEntities entities = new CTV_AmilEntities();
            var files = from file in entities.Documents
                        select new { id = file.DocumentID, Name = file.Name, Filename = file.Filename };
            return Request.CreateResponse(HttpStatusCode.OK, files);
        }

        [HttpPost]
        [Route("api/FileAPI/GetMenu")]
        public HttpResponseMessage GetMenu()
        {
            CTV_AmilEntities entities = new CTV_AmilEntities();
            var files = from file in entities.Documents
                        orderby file.MenuSequence, file.Name
                        where file.IsActive == true && file.MenuSequence > 0
                        select new { id = file.DocumentID, Name = file.Name, Filename = file.Filename, Description = file.Description, Divider = file.Divider };
            return Request.CreateResponse(HttpStatusCode.OK, files);
        }
        
        [HttpGet]
        [Route("api/FileAPI/GetFile")]
        public HttpResponseMessage GetFile(int fileId)
        {
            //Create HTTP Response.
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);

            //Fetch the File data from Database.
            CTV_AmilEntities entities = new CTV_AmilEntities();
            Document file = entities.Documents.ToList().Find(p => p.DocumentID == fileId);

            //Set the Response Content.
            response.Content = new ByteArrayContent(file.Data);

            //Set the Response Content Length.
            response.Content.Headers.ContentLength = file.Data.LongLength;

            //Set the Content Disposition Header Value and FileName.
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline");
            response.Content.Headers.ContentDisposition.FileName = file.Filename;

            //Set the File Content Type.
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            return response;
        }

    }
}
