using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace PensionCalculate.Controllers
{
    public class TaxController : Controller
    {
        //
        // GET: /Tax/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Index()
        {                    
            return View();
        }

        public ActionResult CreateTax(int? id)
        {
            GetSavingLimit();

            List<TAXMODEL> _taxModel = new List<TAXMODEL>();
            var taxlist = from tax in PE.tblTaxes
                          where tax.Status == 1
                          select tax;

            foreach (var item in taxlist)
            {
                TAXMODEL TM = new TAXMODEL();
                TM.TaxID = item.TaxID;
                TM.ToAge =  Convert.ToString(item.FromAge)+"-"+Convert.ToString(item.TOAge);
                TM.ToDate = Convert.ToDateTime(item.ToDatet).ToString("dd/MM/yyyy");
                TM.TaxAmount = Convert.ToString(item.Amount) + "-" + Convert.ToString(item.AmountTo);
                TM.Tax = Convert.ToString(item.Tax);
                //TM.StatusT = item.Status.ToString() == "1" ? "Active" : "InActive";
                TM.Status = Convert.ToString(item.Status);
               // TM.SavingLimit = Convert.ToString(item.SavingAmount);
                TM.FromDate = Convert.ToDateTime(item.FromDate).ToString("dd/MM/yyyy");
               // TM.FromAge = Convert.ToString(item.FromAge);
                _taxModel.Add(TM);
            }
            ViewData["TaxModel"] = _taxModel;

            if (id != null && id > 0)
            {
                tblTax t = (from it in PE.tblTaxes
                           where it.TaxID == id
                           select it).FirstOrDefault();

                TAXMODEL _tMM = new TAXMODEL();
                _tMM.FromAge = Convert.ToString(t.FromAge);
                _tMM.ToAge = Convert.ToString(t.TOAge);
                _tMM.ToDate = Convert.ToDateTime(t.ToDatet).ToString("dd/MM/yyyy");
                _tMM.FromDate = Convert.ToDateTime(t.FromDate).ToString("dd/MM/yyyy");
                _tMM.TaxID = t.TaxID;
                _tMM.TaxAmount = Convert.ToString(t.Amount);                
                _tMM.Status = Convert.ToString(t.Status);              
                _tMM.Tax = Convert.ToString(t.Tax);
                _tMM.TaxToAmount = Convert.ToString(t.AmountTo);
                return View(_tMM);
            }
            return View();
        }

        [HttpPost]
        public ActionResult CreateTax(TAXMODEL TM)
        {
            //if (ModelState.IsValid)
            //{
                 DateTime _FromDate = Convert.ToDateTime(DateTime.ParseExact(TM.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                DateTime _Todate = Convert.ToDateTime(DateTime.ParseExact(TM.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));


                if (TM.TaxID > 0)
                {
                    tblTax t = (from taxitem in PE.tblTaxes
                                where taxitem.TaxID == TM.TaxID
                                select taxitem).FirstOrDefault();
                  
                    t.Tax = Convert.ToInt32(TM.Tax);
                    t.TOAge = Convert.ToInt32(TM.ToAge);
                    t.ToDatet = _Todate;
                    t.Status = Convert.ToInt32(TM.Status);
                    t.SavingAmount = 0;
                    t.FromDate = _FromDate;
                    t.FromAge = Convert.ToInt32(TM.FromAge);                    
                    t.Amount = Convert.ToDecimal(TM.TaxAmount);
                    t.AmountTo = Convert.ToDecimal(TM.TaxToAmount);                    
                    PE.SaveChanges();                  
                }
                else
                {
                    tblTax t = new tblTax();
                    t.Tax = Convert.ToInt32(TM.Tax);
                    t.TOAge = Convert.ToInt32(TM.ToAge);
                    t.ToDatet = _Todate;
                    t.Status=Convert.ToInt32(TM.Status);
                    t.SavingAmount=0;
                    t.FromDate=_FromDate;
                    t.FromAge=Convert.ToInt32(TM.FromAge);
                    t.CreatedDate=DateTime.Now;
                    t.Amount = Convert.ToDecimal(TM.TaxAmount);
                    t.AmountTo = Convert.ToDecimal(TM.TaxToAmount);                    
                    PE.AddTotblTaxes(t);
                    PE.SaveChanges();                   
                }
            //}
                return RedirectPermanent("CreateTax");
        }


        public int DeletePension(int TaxID)
        {
            Int32 DeleteId = 0;
            if (TaxID > 0)
            {
                tblTax t = (from it in PE.tblTaxes
                            where it.TaxID == TaxID
                            select it).FirstOrDefault();

                PE.DeleteObject(t);
                PE.SaveChanges();
                DeleteId = 1;
            }
            return DeleteId;
        }

        public int SavingLimit(Decimal SavingLimit, int CC)
        {
            Int32 DeleteId = 0;
            if (SavingLimit>0)
            {
                SqlConnection con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();


                SqlCommand cmd = new SqlCommand("DeleteSavinglimit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@SavingLimit", SavingLimit);
                cmd.Parameters.AddWithValue("@CC", CC);
                object obj = cmd.ExecuteScalar();
                if (obj == null)
                {
                    DeleteId = 1;
                }
                
            }
            return DeleteId;
        }

        public void GetSavingLimit()
        {
                        
                SqlConnection con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();


                SqlCommand cmd = new SqlCommand("GetSavingLimit", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ViewBag.Savinglimit = ds.Tables[0].Rows[0]["SavingLimit"];
                    ViewBag.CC = ds.Tables[0].Rows[0]["Extratax"];
                }
           
        }

    }
}
