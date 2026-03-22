using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Data;
using PensionCalculate.Models;
using System.Configuration;
using OfficeOpenXml;
using System.Globalization;
using WebFormsTest;

namespace PensionCalculate.Controllers
{
    public class OtherArrearController : Controller
    {

        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlCommand cmd = null;
        SqlConnection con = null;

        //
        // GET: /OtherArrear/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Index()
        {
            
            return View();
        }
      
        public ActionResult CreateOtherArrear(int? id)
        {

            FillArrear();

            List<OtherArrearModel> _OtherArrearModel = new List<OtherArrearModel>();
            var OtherArrearList = from List in PE.tblOtherArrears                                  
                                  where List.Status == 1
                                  orderby List.OtherID descending
                                  select List;

            foreach (var item in OtherArrearList)
            {
                OtherArrearModel OAM = new OtherArrearModel();
                OAM.ArrearAmount = Convert.ToString(item.ArrearAmount);
                OAM.ArrearTax = Convert.ToString(item.ArrearTax);
                OAM.ArrearDate = Convert.ToDateTime(item.ArrearDate).ToString("dd/MM/yyyy");
                OAM.OtherArrearID = item.OtherID;
                OAM.PPONumber = Convert.ToString(item.PPONumber);
                OAM.Status = Convert.ToString(item.Status.Value);                
                _OtherArrearModel.Add(OAM);
            }
            ViewData["OtherArrear"] = _OtherArrearModel;

            if (id != null && id > 0)
            {
                var OA = from _OAITEm in PE.tblOtherArrears
                                    from rt in PE.tbluserdetails.Where(x => x.PPOID == _OAITEm.PPONumber).DefaultIfEmpty()
                                     where _OAITEm.OtherID == id
                                     select new {
                                         _OAITEm.ArrearAmount,
                                         _OAITEm.ArrearTax,
                                         _OAITEm.ArrearDate,
                                         _OAITEm.Createddate,
                                         _OAITEm.OtherID,
                                         _OAITEm.PPONumber,
                                         _OAITEm.Status,
                                  rt.Name
                                  };

                OtherArrearModel _OAM = new OtherArrearModel();
                foreach (var item in OA)
                {
                    
                    _OAM.ArrearAmount = Convert.ToString(item.ArrearAmount);
                    _OAM.ArrearTax = Convert.ToString(item.ArrearTax);
                    _OAM.ArrearDate = Convert.ToDateTime(item.ArrearDate).ToString("dd/MM/yyyy");
                    _OAM.OtherArrearID = item.OtherID;
                    _OAM.PPONumber = Convert.ToString(item.PPONumber);
                    _OAM.Status = Convert.ToString(item.Status.Value);
                    ViewBag.PPONumber = Convert.ToString(item.PPONumber) + " - " + Convert.ToString(item.Name);
                }
                return View(_OAM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult CreateOtherArrear(OtherArrearModel OR)
        {
            if (OR.OtherArrearID > 0)
            {
                tblOtherArrear OA = (from _OAITEm in PE.tblOtherArrears
                                     where _OAITEm.Status == 1 && _OAITEm.OtherID == OR.OtherArrearID
                                     select _OAITEm).FirstOrDefault();

                DateTime _ArrearDate = Convert.ToDateTime(DateTime.ParseExact(OR.ArrearDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                
                OA.PPONumber = Convert.ToString(OR.PPONumber);
                OA.Status = Convert.ToInt32(OR.Status);
                OA.ArrearAmount = Convert.ToDecimal(OR.ArrearAmount);
                OA.ArrearTax = Convert.ToDecimal(OR.ArrearTax);
                OA.Createddate = DateTime.Now;
                OA.ArrearDate = Convert.ToDateTime(_ArrearDate);
                PE.SaveChanges();
            }
            else
            {
                DateTime _ArrearDate = Convert.ToDateTime(DateTime.ParseExact(OR.ArrearDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

                tblOtherArrear OA = new tblOtherArrear();
                OA.PPONumber = OR.PPONumber;
                OA.Status = Convert.ToInt32(OR.Status);
                OA.ArrearAmount = Convert.ToDecimal(OR.ArrearAmount);
                OA.Createddate = DateTime.Now;
                OA.ArrearDate = Convert.ToDateTime(_ArrearDate);
                OA.ArrearTax = Convert.ToDecimal(OR.ArrearTax);
                PE.AddTotblOtherArrears(OA);
                PE.SaveChanges();
            }
            return RedirectPermanent("CreateOtherArrear");
        }

        public int DeleteArrear(int? ArrearId)
        {
            Int32 DeleteStatus = 0;
            if (ArrearId > 0)
            {
                tblOtherArrear OA = (from _OAITEm in PE.tblOtherArrears
                                     where _OAITEm.OtherID == ArrearId
                                     select _OAITEm).FirstOrDefault();

                PE.DeleteObject(OA);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

        #region Upload Pension Roll Arrear file

        [HttpPost]
        [HandleError()]
        public ActionResult ArrearExcel()
        {
            try
            {
                string strerr = string.Empty;
                if (Request.Files["ArrearFileExcel"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["ArrearFileExcel"].FileName);
                    DataTable dtExcelData = new DataTable();

                    if (extension == ".xlsx")
                    {
                        ExcelPackage package = new ExcelPackage(Request.Files["ArrearFileExcel"].InputStream);
                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                        if (workSheet != null)
                        {
                            dtExcelData = package.ToDataTable();
                            using (SqlConnection con = new SqlConnection(str))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    //Set the database table name
                                    sqlBulkCopy.DestinationTableName = "dbo.tblOtherArrearsTemp";
                                    //[OPTIONAL]: Map the Excel columns with that of the database table

                                    sqlBulkCopy.ColumnMappings.Add("PPO", "PPONumber");
                                    sqlBulkCopy.ColumnMappings.Add("Amount", "ArrearAmount");
                                    sqlBulkCopy.ColumnMappings.Add("Arrear_date", "ArrearDate");
                                    sqlBulkCopy.ColumnMappings.Add("Tax", "ArrearTax");                                    
                                    con.Open();
                                    sqlBulkCopy.WriteToServer(dtExcelData);
                                    con.Close();
                                }
                            }
                        }
                        else
                        {
                            TempData["Error"] = "Your File not Upload properly please check File Name and Sheet Name. Space not allowed in Sheet Name";
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //  strerr = strerr + "Error " + ex.Message + ",";
            }
            finally
            {
            }
            //TempData["Error"] = strerr.TrimEnd(',');
            return RedirectToAction("CreateOtherArrear");
        }

        protected void FillArrear()
        {
            try
            {
                DataSet dsRecon = new DataSet();
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetOtherArrearList", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsRecon);
                if (dsRecon != null)
                {
                    List<OtherArrearTempModel> _ReconcileModel = new List<OtherArrearTempModel>();

                    for (int i = 0; i < dsRecon.Tables[0].Rows.Count; i++)
                    {
                        OtherArrearTempModel CM = new OtherArrearTempModel();
                        CM.PPONumber = dsRecon.Tables[0].Rows[i]["PPONumber"].ToString();
                        CM.ArrearAmount = dsRecon.Tables[0].Rows[i]["ArrearAmount"].ToString();
                        CM.ArrearDate = dsRecon.Tables[0].Rows[i]["ArrearDate"].ToString();
                        CM.ArrearTax = dsRecon.Tables[0].Rows[i]["ArrearTax"].ToString();                        
                        _ReconcileModel.Add(CM);
                    }
                    ViewData["OtherArrearModel"] = _ReconcileModel;
                }
            }
            catch (Exception ex)
            {

            }
        }

        public int RemoveOtherArrear()
        {
            int i = 0;
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("Delete from tblOtherArrearsTemp", con);
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = Int32.MaxValue;
            object obj = cmd.ExecuteScalar();
            if (obj == null)
            {
                i = 1;
            }
            return i;
        }

        public int SaveOtherArrear()
        {
            int i = 0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("SaveOtherArrear", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;            
            object obj = cmd.ExecuteScalar();
            if (obj == null)
            {
                i = 1;
            }
            return i;
        }

        #endregion


    }
}
