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
    public class BankStatementController : Controller
    {
        //
        // GET: /BankStatement/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        SqlCommand cmd = null;
        SqlConnection con = null;
#region Upload bank Statement

        public ViewResult UPloadstatement()
        {
            FillReconcile();

            List<BankStatement> _BankStatement = new List<BankStatement>();
            var _bank = from list in PE.BankStatementTemps
                        select list;
            foreach (var item in _bank)
            {
                if (item.PPOID != null)
                {
                    BankStatement BS = new BankStatement();
                    BS.AdaAmount = Convert.ToString(item.AdaAmount);
                    BS.ArrearAmount = Convert.ToString(item.ArrearAmount);
                    BS.BasicPension = Convert.ToString(item.BasicPension);
                    BS.CommutateAmount = Convert.ToString(item.CommutateAmount);
                    BS.DPay = Convert.ToString(item.DPay);
                    BS.GrossAmount = Convert.ToString(item.GrossAmount);
                    BS.LTC = Convert.ToString(item.LTC);
                    BS.MedicalAmount = Convert.ToString(item.MedicalAmount);
                    BS.NetAmount = Convert.ToString(item.NetAmount);
                    BS.OldAge = Convert.ToString(item.OldAge);
                    BS.OtherAmount = Convert.ToString(item.OtherAmount);
                    BS.PensionerName = item.PensionerName;
                    BS.PPONumber = Convert.ToString(item.PPOID);
                    BS.RecorveryAmount = Convert.ToString(item.RecorveryAmount);
                    BS.TaxAmount = Convert.ToString(item.TaxAmount);
                    BS.AccountNo = Convert.ToString(item.AccountNo);
                    BS.Narration = Convert.ToString(item.Narration);
                    BS.OtherScheme =Convert.ToString(item.OtherScheme);
                    _BankStatement.Add(BS);
                }
            }
            ViewData["BankStateMent"] = _BankStatement;
            ModelState.AddModelError("", Convert.ToString(TempData["Error"]));
            return View();
        }

        [HttpPost]
        [HandleError()]
        public ActionResult Importexcel()
        {
            string strerr = string.Empty;
            if (Request.Files["FileUpload1"].ContentLength > 0)
            {
                string extension = System.IO.Path.GetExtension(Request.Files["FileUpload1"].FileName);
                DataTable dtExcelData = new DataTable();

                
                
                if (extension == ".xlsx")
                {
                    ExcelPackage package = new ExcelPackage(Request.Files["FileUpload1"].InputStream);
                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                    if (workSheet != null)
                    {
                        dtExcelData = package.ToDataTable();
                        dtExcelData.Columns.Add("CreateDate").DefaultValue = DateTime.Now;

                        IEnumerable<DataRow> rows = dtExcelData.Rows.Cast<DataRow>();
                        rows.ToList().ForEach(r => r.SetField("CreateDate", DateTime.Now));
                        using (SqlConnection con = new SqlConnection(str))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                //Set the database table name
                                sqlBulkCopy.BulkCopyTimeout = 60;

                                sqlBulkCopy.DestinationTableName = "dbo.BankStatementTemp";                                
                                sqlBulkCopy.ColumnMappings.Add("PPONo", "PPOID");
                                sqlBulkCopy.ColumnMappings.Add("Pensioner", "PensionerName");
                                sqlBulkCopy.ColumnMappings.Add("Basic_Pension", "BasicPension");
                                sqlBulkCopy.ColumnMappings.Add("D_PAY", "DPay");
                                sqlBulkCopy.ColumnMappings.Add("Other_Amount", "OtherAmount");
                                sqlBulkCopy.ColumnMappings.Add("Old_Age", "OldAge");
                                sqlBulkCopy.ColumnMappings.Add("LTC", "LTC");
                                sqlBulkCopy.ColumnMappings.Add("Ada_Amount", "AdaAmount");
                                sqlBulkCopy.ColumnMappings.Add("Medical_Amount", "MedicalAmount");
                                sqlBulkCopy.ColumnMappings.Add("Commut_Amount", "CommutateAmount");
                                sqlBulkCopy.ColumnMappings.Add("Recover_Amount", "RecorveryAmount");
                                sqlBulkCopy.ColumnMappings.Add("Arrear_Amount", "ArrearAmount");
                                sqlBulkCopy.ColumnMappings.Add("Gross_Amount", "GrossAmount");
                                sqlBulkCopy.ColumnMappings.Add("I_Tax", "TaxAmount");
                                sqlBulkCopy.ColumnMappings.Add("Net_Amount", "NetAmount");
                                sqlBulkCopy.ColumnMappings.Add("CreateDate", "CreatedDate");
                                sqlBulkCopy.ColumnMappings.Add("Bank_Name", "BankName");
                                sqlBulkCopy.ColumnMappings.Add("AccountNo", "AccountNo");
                                sqlBulkCopy.ColumnMappings.Add("Narration", "Narration");
                                sqlBulkCopy.ColumnMappings.Add("OtherScheme", "OtherScheme");
                                sqlBulkCopy.ColumnMappings.Add("PAIDMONTH", "PAIDMONTH");
                                sqlBulkCopy.ColumnMappings.Add("PAIDYEAR", "PaidYear");
                                sqlBulkCopy.ColumnMappings.Add("CPCC", "CPCC");
                                sqlBulkCopy.ColumnMappings.Add("Remarks", "Remarks");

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
            TempData["Error"] = strerr.TrimEnd(',');
            return RedirectToAction("UPloadstatement");
        }

        public int RemoveAll()
        {
            int i=0;
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("deleteAllBankStatement", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            object obj = cmd.ExecuteScalar();
            if (obj == null){i = 1;}
            return i;
        }

        public int SaveAll(Int32 month, Int32 year)
        {
            int i = 0;
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("SaveBankStatement", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Month", month);
            cmd.Parameters.AddWithValue("@Year", year);                     
            object obj = cmd.ExecuteScalar();
            if (obj == null)            
                i = 1;
            
            return i;
        }

#endregion
#region Upload Pension Roll Reconcile file

        [HttpPost]
        [HandleError()]
        public ActionResult ReconcileExcel()
        {
            try
            {
                string strerr = string.Empty;
                if (Request.Files["ReconcileFileExcel"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["ReconcileFileExcel"].FileName);
                    DataTable dtExcelData = new DataTable();

                    if (extension == ".xlsx")
                    {
                        ExcelPackage package = new ExcelPackage(Request.Files["ReconcileFileExcel"].InputStream);
                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                        if (workSheet != null)
                        {
                            dtExcelData = package.ToDataTable();                            
                            using (SqlConnection con = new SqlConnection(str))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    //Set the database table name
                                    sqlBulkCopy.DestinationTableName = "dbo.tblReconcileTemp";

                                    //[OPTIONAL]: Map the Excel columns with that of the database table

                                    sqlBulkCopy.ColumnMappings.Add("PPO","PPOID");
                                    sqlBulkCopy.ColumnMappings.Add("Name", "Name");
                                    sqlBulkCopy.ColumnMappings.Add("Net_Pension","NetPension");
                                    sqlBulkCopy.ColumnMappings.Add("Account_No","AccountNo");
                                    sqlBulkCopy.ColumnMappings.Add("ch_No","CheckNo");
                                    sqlBulkCopy.ColumnMappings.Add("ch_date","CheckDate");
                                    sqlBulkCopy.ColumnMappings.Add("createdate","CreateDate");
                                    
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
            return RedirectToAction("UPloadstatement");
        }

        protected void FillReconcile()
        {
            try
            {
                DataSet dsRecon = new DataSet();
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetReconcileList", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsRecon);
                if (dsRecon != null)
                {
                    List<ReconcileModel> _ReconcileModel = new List<ReconcileModel>();

                    for (int i = 0; i < dsRecon.Tables[0].Rows.Count; i++)
                    {
                        ReconcileModel CM = new ReconcileModel();
                        CM.PPONumber = dsRecon.Tables[0].Rows[i]["PPOID"].ToString();
                        CM.AccNo = dsRecon.Tables[0].Rows[i]["AccountNo"].ToString();
                        CM.ChNo = dsRecon.Tables[0].Rows[i]["CheckNo"].ToString();
                        CM.ChequeDate = Convert.ToDateTime(dsRecon.Tables[0].Rows[i]["CheckDate"]).ToString("dd/MM/yyyy");
                        CM.CreatedDate = Convert.ToDateTime(dsRecon.Tables[0].Rows[i]["CreateDate"]).ToString("dd/MM/yyyy");
                        CM.Name = dsRecon.Tables[0].Rows[i]["Name"].ToString();
                        CM.NetPension = dsRecon.Tables[0].Rows[i]["NetPension"].ToString();                        
                        _ReconcileModel.Add(CM);
                    }
                    ViewData["ReconcileModel"] = _ReconcileModel;
                }
            }
            catch (Exception ex)
            {

            }
        }

        public int RemoveReconcile()
        {
            int i = 0;
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("Delete from tblReconcileTemp", con);
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = Int32.MaxValue;
            object obj = cmd.ExecuteScalar();
            if (obj == null)
            {
                i = 1;
            }
            return i;
        }

        public int SaveReconcile(string BankName)
        {
            int i = 0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("SaveReconcile", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@BankName", BankName);            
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
