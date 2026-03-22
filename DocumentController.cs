using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Drawing.Imaging;
using System.Web.Hosting;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using Newtonsoft.Json;
using System.Drawing.Drawing2D;

namespace PensionCalculate.Controllers
{
    public class DocumentController : Controller
    {
        //
        // GET: /Document/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        StringBuilder strData = new StringBuilder();
        public ActionResult Create()
        {                      
            return View();
        }
       


        public string GetImage(string PPOID)
        {
            string ans=string.Empty;
            try
            {
                List<DocumentModel> _DocumentModel = new List<DocumentModel>();
                var Emp = from e in PE.tblPensionerDocuments
                          where e.PPOID == PPOID
                          select e;

                foreach (var item in Emp)
                {
                    DocumentModel DM = new DocumentModel();
                    DM.Imagename = "../../Document/" +item.ImageUrl;
                    DM.ThumbnailImage = "../../Document/Thumb/" + item.ImageUrl;
                    DM.PPONumber = item.PPOID.ToString();
                    DM.DocumentName =item.DocumentName;
                    _DocumentModel.Add(DM);
                }
                ans = JsonConvert.SerializeObject(_DocumentModel, Formatting.Indented);

            }
            catch
            {

            }
            return ans;
        }


        [HttpPost]
        public ActionResult Create(FormCollection fc, HttpPostedFileBase file)
        {
            tblPensionerDocument pd = new tblPensionerDocument();
            var allowedExtensions = new[] {  
            ".Jpg",".JPG",".jpg", ".png", ".PNG", ".Png", "jpeg",".docx",".doc",".pdf"  
        };            
            pd.DocumentName = fc["DocumentName"].ToString();
            //  pd.Image_url = file.ToString(); //getting complete url  
            pd.PPOID = fc["PPONumber"].ToString();
            pd.DocumentType = fc["DocumentType"].ToString();
            pd.FinanicialYear = fc["FinancialYear"].ToString();
            var fileName = Path.GetFileName(file.FileName); //getting only file name(ex-ganesh.jpg)  
            var ext = Path.GetExtension(file.FileName); //getting the extension(ex-.jpg)  
            if (allowedExtensions.Contains(ext)) //check what type of extension  
            {
                string name = Path.GetFileNameWithoutExtension(fileName); //getting file name without extension  
                string myfile = name + "_" + pd.PPOID + ext; //appending the name with id  
                // store the file inside ~/project folder(Img) 
                string Targetpath = string.Empty;
                var path = Path.Combine(Server.MapPath("~/Document"), myfile);
                if (ext == ".Jpg" || ext == ".png" || ext == ".PNG" || ext == ".jpeg" || ext == ".jpg" || ext == ".JPG")
                {
                    Targetpath = Path.Combine(Server.MapPath("~/Document/Thumb"), myfile);
                }

                
                pd.ImageUrl = myfile;
                PE.tblPensionerDocuments.AddObject(pd);
                PE.SaveChanges();
                file.SaveAs(path);
                if (ext == ".Jpg" || ext == ".png" || ext == ".PNG" || ext == ".jpeg" || ext == ".jpg" || ext == ".JPG")
                {
                    Stream strm = file.InputStream;
                    GenerateThumbnails(0.7, strm, Targetpath);
                }
            }
            else
            {
                ViewBag.message = "Please choose only Image file";
            }
            return View();
        }

        private void GenerateThumbnails(double scaleFactor, Stream sourcePath, string targetPath)
        {
            using (var image = Image.FromStream(sourcePath))
            {
                var newWidth = (int)(image.Width * scaleFactor);
                var newHeight = (int)(image.Height * scaleFactor);
                var thumbnailImg = new Bitmap(newWidth, newHeight);
                var thumbGraph = Graphics.FromImage(thumbnailImg);
                thumbGraph.CompositingQuality = CompositingQuality.HighQuality;
                thumbGraph.SmoothingMode = SmoothingMode.HighQuality;
                thumbGraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var imageRectangle = new Rectangle(0, 0, newWidth, newHeight);
                thumbGraph.DrawImage(image, imageRectangle);
                thumbnailImg.Save(targetPath, image.RawFormat);
            }
        }
    }
}
