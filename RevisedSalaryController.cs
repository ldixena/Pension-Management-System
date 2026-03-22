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
using System.Globalization;

namespace PensionCalculate.Controllers
{
    public class RevisedSalaryController : Controller
    {
        //
        // GET: /Document/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        StringBuilder strData = new StringBuilder();
        const int pageSize = 10;

        public ActionResult Index(int page = 1, int sortBy = 1, bool isAsc = true, string search = null)
        {
            string[] itemtype = PE.App_Settings.ToList().Find(x => x.AppKey == "Salary_Revised").Value.ToString().Split(',');

            List<SelectListItem> myitem = new List<SelectListItem>();

            foreach (string ite in itemtype)
            {
                SelectListItem item = new SelectListItem();
                item.Text = ite.Split(':')[1].ToString();
                item.Value = ite.Split(':')[0].ToString();
                myitem.Add(item);
            }

            

            
            List<RevisedModel> _userModel = new List<RevisedModel>();
            var Userlist = from um in PE.tbl_RevisedHistory
                           from rt in PE.tbluserdetails.Where(l => l.PPOID == um.PPONumber).DefaultIfEmpty()
                           select new { 
                           um.AmountRevised,
                           um.AmountRevisedType,
                           um.DocumentName,
                           um.ID,
                           um.ImageUrl,
                           um.Remarks,
                           um.RevisedAmount,
                           um.RevisedDate                           ,
                           rt.Name,
                           um.PPONumber
                           };

            foreach (var item in Userlist)
            {
                RevisedModel _UMM = new RevisedModel();                
                _UMM.DocumentName = item.DocumentName;
                _UMM.RevisedID = item.ID;
                _UMM.Imagename = "../../RevisedDocument/Thumb/" + item.ImageUrl;
                _UMM.PPONumber = item.PPONumber+"-"+item.Name;
                _UMM.RevisedAmount = item.RevisedAmount.ToString();
                _UMM.AmountRevised = item.AmountRevised.ToString();
                _UMM.Remarks = item.Remarks;
                _UMM.RevisedType = myitem.Find(x => x.Value == item.AmountRevisedType).Text;
                _UMM.RevisedDate = Convert.ToDateTime(item.RevisedDate).ToString("dd/MM/yyyy");                
                _userModel.Add(_UMM);
            }


            ViewBag.TotalPages = (int)Math.Ceiling((double)_userModel.Count() / pageSize);
            _userModel = _userModel.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;

            ViewBag.Search = search == "" ? "0" : search;

            ViewBag.SortBy = sortBy;
            ViewBag.IsAsc = isAsc;
            return View(_userModel);

        }

        public ActionResult Create(int? id)
        {
            FillRrvisedType();

            string[] itemtype = PE.App_Settings.ToList().Find(x => x.AppKey == "Salary_Revised").Value.ToString().Split(',');

            List<SelectListItem> myitem = new List<SelectListItem>();

            foreach (string ite in itemtype)
            {
                SelectListItem item = new SelectListItem();
                item.Text = ite.Split(':')[1].ToString();
                item.Value = ite.Split(':')[0].ToString();
                myitem.Add(item);
            }


            if (id != null && id > 0)
            {
                var _userDetail = (from _user in PE.tbl_RevisedHistory
                                                  from rt in PE.tbluserdetails.Where(x => x.PPOID == _user.PPONumber).DefaultIfEmpty()
                                                  where _user.ID == id
                                                  select new { 
                                                  _user.ID,
                                                  _user.AmountRevised,
                                                  _user.AmountRevisedType,
                                                  _user.DocumentName,
                                                  _user.ImageUrl,
                                                  _user.PPONumber,
                                                  _user.Remarks,
                                                  _user.RevisedAmount,
                                                  _user.RevisedDate,
                                                  rt.Name
                                                  }).FirstOrDefault();
                RevisedModel _userUpdate = new RevisedModel();
                _userUpdate.AmountRevised =Convert.ToString(_userDetail.AmountRevised);
                _userUpdate.RevisedType = myitem.Find(x=>x.Value == _userDetail.AmountRevisedType).Text;
                _userUpdate.DocumentName = _userDetail.DocumentName;                
                _userUpdate.PPONumber = _userDetail.PPONumber;
                _userUpdate.Remarks = _userDetail.Remarks;
                _userUpdate.RevisedAmount =Convert.ToString(_userDetail.RevisedAmount);

                _userUpdate.RevisedDate = Convert.ToDateTime(_userDetail.RevisedDate).ToString("dd/MM/yyyy");
                ViewBag.PPONumber = Convert.ToString(_userDetail.PPONumber) + " - " + Convert.ToString(_userDetail.Name);
                return View(_userUpdate);
            }
            return View();
        }
       
        public string GetImage(string PPOID)
        {
            
            string ans=string.Empty;
            try
            {
                List<RevisedModel> _RevisedModel = new List<RevisedModel>();
                var Emp = from e in PE.tbl_RevisedHistory
                          where e.PPONumber == PPOID
                          select e;

                foreach (var item in Emp)
                {
                    
                    RevisedModel DM = new RevisedModel();
                    DM.Imagename = "../../RevisedDocument/" + item.ImageUrl;
                    DM.ThumbnailImage = "../../RevisedDocument/Thumb/" + item.ImageUrl;
                    DM.PPONumber = item.PPONumber.ToString();
                    DM.AmountRevised = item.AmountRevised.ToString();
                    DM.RevisedAmount = item.RevisedAmount.ToString();
                    DM.DocumentName =item.DocumentName;
                    DM.RevisedDate = Convert.ToDateTime(item.RevisedDate).ToString("dd/MM/yyyy");
                    _RevisedModel.Add(DM);
                }
                ans = JsonConvert.SerializeObject(_RevisedModel, Formatting.Indented);

            }
            catch
            {

            }
            return ans;
        }

        public string GetCurrentValueFromTable(string PPOID,string RevisedType)
        {
            string ans = string.Empty;
            try
            {                
                tbluserdetail Emp = (from e in PE.tbluserdetails
                          where e.PPOID == PPOID
                          select e).FirstOrDefault();

                if (Emp != null)
                {
                    if (RevisedType == "Basic")
                        ans = Emp.BasicPension.ToString();
                    else if (RevisedType == "LastPay")
                        ans = Emp.LastPay.ToString();
                    else if (RevisedType == "FamilyPension")
                        ans = Emp.FamilyPension.ToString();
                    else if (RevisedType == "BasicPensionRevised")
                        ans = Emp.RevisedPension.ToString();
                    else if (RevisedType == "BasicPensionRevised")
                        ans = Emp.RevisedPension.ToString();
                    else if(RevisedType=="FamilyPensionRevised")
                        ans = Emp.FamilyPensionRevised.ToString();
                    else if (RevisedType == "FamilyPensionRevised")
                        ans = Emp.FamilyPensionRevised.ToString();
                    else if (RevisedType == "LastPayRevised")
                        ans = Emp.AverageLastPay.ToString();
                    else if (RevisedType == "PanNo")
                        ans = Emp.PanNo.ToString();
                    else if (RevisedType == "WifePanNo")
                        ans = Emp.WifePanNumber.ToString();
                    else if (RevisedType == "BankName")
                        ans = Emp.BankName.ToString();
                    else if (RevisedType == "BankNameAccNO")
                        ans = Emp.AccountNo.ToString();                    
                }
                

            }
            catch
            {

            }
            return ans;
        }

        void FillRrvisedType()
        {
            string[] itemtype = PE.App_Settings.ToList().Find(x => x.AppKey == "Salary_Revised").Value.ToString().Split(',');
            List<SelectListItem> myitem = new List<SelectListItem>();
            
            foreach (string ite in itemtype)
            {
                SelectListItem item = new SelectListItem();
                item.Text = ite.Split(':')[1].ToString();
                item.Value = ite.Split(':')[0].ToString();
                myitem.Add(item);
            }
            ViewBag.Revised = myitem;
        }

        [HttpPost]
        public ActionResult Create(FormCollection fc, HttpPostedFileBase file)
        {
            DateTime _RevisedDate = Convert.ToDateTime(DateTime.ParseExact(fc["RevisedDate"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

            tbl_RevisedHistory pd = new tbl_RevisedHistory();
            var allowedExtensions = new[] {  
            ".Jpg",".JPG",".jpg", ".png", ".PNG", ".Png", "jpeg",".docx",".doc",".pdf"  
        };            
            //pd.DocumentName = fc["DocumentName"].ToString();
            pd.RevisedDate = _RevisedDate;
            pd.RevisedAmount = Convert.ToDecimal(fc["RevisedAmount"].ToString());
            pd.Remarks = fc["Remarks"].ToString();
            pd.PPONumber = fc["PPONumber"].ToString();
            pd.DocumentName = fc["DocumentName"].ToString();
            pd.AmountRevisedType = fc["RevisedType"].ToString();
            string RevisedType=fc["RevisedType"].ToString();
            
            pd.AmountRevised = Convert.ToDecimal(fc["AmountRevised"].ToString());
            decimal newvalue=0;
            string PanNo=string.Empty;
            if (Convert.ToBoolean(fc["IsUpdate"].ToString().Split(',')[0]) == true)
            {
                tbluserdetail ud = PE.tbluserdetails.ToList().Find(x => x.PPOID == pd.PPONumber);    
                    if (RevisedType == "Basic")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.BasicPension=newvalue;
                    }
                    else if (RevisedType == "LastPay")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.LastPay=newvalue;
                    }
                    else if (RevisedType == "FamilyPension")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.FamilyPension=newvalue;
                    }
                    else if (RevisedType == "BasicPensionRevised")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.RevisedPension=newvalue;
                    }                    
                    else if(RevisedType=="FamilyPensionRevised")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.FamilyPensionRevised=newvalue;
                    }                    
                    else if (RevisedType == "LastPayRevised")
                    {
                        newvalue=Convert.ToDecimal(fc["AmountRevised"].ToString());
                        ud.AverageLastPay=newvalue;
                    }
                    else if (RevisedType == "PanNo")
                    {
                        PanNo=Convert.ToString(fc["AmountRevised"].ToString());
                        ud.PanNo=PanNo;
                    }
                    else if (RevisedType == "WifePanNo")
                    {
                        PanNo=Convert.ToString(fc["AmountRevised"].ToString());
                        ud.WifePanNumber=PanNo;
                    }
                    else if (RevisedType == "BankName")
                    {
                        PanNo=Convert.ToString(fc["AmountRevised"].ToString());
                        ud.BankName=PanNo;
                    }
                    else if (RevisedType == "BankNameAccNO")
                    {
                        PanNo=Convert.ToString(fc["AmountRevised"].ToString());            
                        ud.AccountNo=PanNo;
                    }                                
            }

            var fileName = Path.GetFileName(file.FileName); //getting only file name(ex-ganesh.jpg)  
            var ext = Path.GetExtension(file.FileName); //getting the extension(ex-.jpg)  
            if (allowedExtensions.Contains(ext)) //check what type of extension  
            {
                string name = Path.GetFileNameWithoutExtension(fileName); //getting file name without extension  
                string myfile = name + "_" + pd.PPONumber + ext; //appending the name with id  
                // store the file inside ~/project folder(Img) 
                string Targetpath = string.Empty;
                var path = Path.Combine(Server.MapPath("~/RevisedDocument"), myfile);
                if (ext == ".Jpg" || ext == ".png" || ext == ".PNG" || ext == ".jpeg" || ext == ".jpg" || ext == ".JPG")
                {
                    Targetpath = Path.Combine(Server.MapPath("~/RevisedDocument/Thumb"), myfile);
                }

                
                //pd.DocumentName = myfile;
                pd.ImageUrl = myfile;
                PE.tbl_RevisedHistory.AddObject(pd);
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
