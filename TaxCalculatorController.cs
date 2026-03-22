using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Globalization;
using PensionCalculate.Models;

namespace PensionCalculate.Controllers
{
    public class TaxCalculatorController : Controller
    {
        //
        // GET: /TaxCalculator/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Index(){
            PensionRole();    
            return View();
                
        }

        
        public void PensionRole()
        {            
            int CCTax = GetccValue();
            string Remarks = string.Empty;
            string RemarksNew = string.Empty;
            decimal savingLimit = GetSavingLimit();

            DateTime _Date = DateTime.Now;// Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));                        

            DateTime currentdadateRevised = DateTime.MinValue;
            int currentdaRevised = 0;

            var _CurrentDARevised = (from daitem in PE.tblDaReviseds
                                     // where daitem.DateOfRate.Value.Year == DateTime.Now.Year
                                     orderby daitem.DateOfRate descending
                                     select daitem).Take(1);

            foreach (var item in _CurrentDARevised)
            {
                currentdaRevised = Convert.ToInt32(item.DaRate);
                currentdadateRevised = Convert.ToDateTime(item.DateOfRate);
            }

            // For Both Type Previous and current
                    var _PensionRoll = from _pension in PE.tbluserdetails                                                                                                                    
                                       from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()                                                                              
                                       where _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.BasicPensionStatus==2
                                       orderby _pension.PPOID.Length, _pension.PPOID
                                       select new
                                       {
                                           _pension.PPOID,
                                           Name = _pension.Name,
                                           _pension.WifeName,
                                           _pension.Designation,
                                           _pension.DDOConcern,
                                           _pension.NetPension,
                                           _pension.LastDa,
                                           _pension.LastDADate,
                                           _pension.MedicalAllowence,
                                           _pension.DCRG,
                                           _pension.DCRGStatus,                                       
                                           _pension.LastPay,
                                           _pension.Halfyearly,
                                           _pension.DOB,
                                           _pension.IsSavingAllow,
                                           _pension.SavingAmount,
                                           _pension.SavingTodate,
                                           _pension.DOR,
                                           _pension.CurrentDa,                                           
                                           _pension.DOE,
                                           _pension.VoluntaryRetirementdate,
                                           _pension.RetirementTypedate,
                                           _pension.CommutationPensionMonthly,
                                           _pension.CumatationPension,
                                           _pension.POC,
                                           _pension.BasicPensionEndDate,
                                           _pension.NetFamilyPension,
                                           _pension.DOIPPO,
                                           _pension.BasicPensionStatus,
                                           _pension.RetireButNotPPoIssue,
                                           _pension.CommutationStartDate,
                                           _pension.DateOfRestoration,
                                           _pension.BankName,
                                           _pension.AccountNo,
                                           _pension.CommutationStatus,
                                           _pension.IFSCCODE,
                                           _pension.PanNo,
                                           t.Tax,
                                           t.TaxDate,
                                           t.NetAmount,
                                           _pension.ISBankPPO,                                                                                      
                                           _pension.IsCumatationPension,                                           
                                           _pension.IsRevised
                                       };

                    List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                    PensionNewSystemEntities PR = new PensionNewSystemEntities();
                    int srno = 1;
                    foreach (var Item in _PensionRoll)
                    {
                        int lastda = Convert.ToInt32(Item.LastDa);
                        decimal calculatedAmount = 0;
                            if (Item.POC == 3 && _Date > Item.BasicPensionEndDate)
                            {
                                calculatedAmount = Item.NetFamilyPension.Value;                                
                            }
                            else
                            {
                                calculatedAmount = Item.NetPension.Value;                                
                            }
                            int _adadiff = currentdaRevised - lastda;
                           
                            decimal AdaArrear = 0;
                            int AdaMonth = 0;
                            int monthdiffAda = ((currentdadateRevised.Year - Item.LastDADate.Value.Year) * 12 + currentdadateRevised.Month - Item.LastDADate.Value.Month);
                            int monthdifftakepension = 0;

                            if (Item.BasicPensionStatus == 2 && _Date.Month > 2 && _Date.Month <= 12)
                            {
                                monthdifftakepension = _Date.Month - 3;
                                AdaMonth = 12 - monthdifftakepension;
                            }
                            AdaArrear = Math.Round(Convert.ToDecimal((calculatedAmount * _adadiff) / 100), MidpointRounding.AwayFromZero) * monthdiffAda;
                            decimal AdaAmountNextMonth = Math.Round(Convert.ToDecimal((calculatedAmount * _adadiff) / 100), MidpointRounding.AwayFromZero) * AdaMonth;
                            decimal LastNetPensionAmount = Item.NetAmount.Value;
                            Decimal YearlyPension = LastNetPensionAmount + AdaAmountNextMonth + AdaArrear;
                                                                                                   
                                    int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                            decimal _tax = 0;                                                


                        String NetPen = string.Empty;                        
                        decimal Amount = 0;
                        int NextMonthTaxstatus = 0;                        
                                                    
                            // Da Portion                            
                            if (Item.IsSavingAllow == 1 && Item.SavingTodate > _Date)
                            {
                                if (Item.SavingAmount > savingLimit)
                                {
                                    YearlyPension = YearlyPension - savingLimit;
                                }
                                else
                                {
                                    YearlyPension = YearlyPension - Item.SavingAmount.Value;
                                }
                            }

                            Amount = YearlyPension;
                            _tax = 0;
                            var TaxListAgeWise = from tax in PE.tblTaxes
                                                 where Age >= tax.FromAge && Age < tax.TOAge && tax.Status == 1
                                                 orderby tax.AmountTo descending
                                                 select new { tax.Amount, tax.AmountTo, tax.Tax };
                            if (Amount > 250000)
                            {
                                foreach (var item in TaxListAgeWise)
                                {
                                    decimal taxableAmount = 0;

                                    if (Amount > item.Amount && Amount <= item.AmountTo)
                                    {
                                        taxableAmount = Amount - item.Amount.Value;
                                        Amount = Amount - taxableAmount;
                                        if (item.Tax.Value > 0)
                                        {
                                            _tax = _tax + (taxableAmount * item.Tax.Value) / 100;
                                        }
                                    }
                                }
                            }
                            
                            if (YearlyPension <= 350000)
                            {
                                _tax = _tax - 2500;
                            }
                            //_tax = _tax + _tax * CCTax / 100; // cctax Education sas tax
                            _tax = _tax - Item.Tax.Value * monthdifftakepension;


                            if (_tax > 0)
                                _tax = _tax / AdaMonth;
                            else
                                _tax = 0;
                        
                       

                    }                    
                        
            //return View();
        }



        public int GetccValue()
        {
            int limit = 0;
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
                limit = Convert.ToInt32(ds.Tables[0].Rows[0]["Extratax"].ToString());
            }
            return limit;
        }

        public decimal GetSavingLimit()
        {
            decimal limit = 0;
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
                limit = Convert.ToDecimal(ds.Tables[0].Rows[0]["SavingLimit"].ToString());
            }
            return limit;

        }

    }
}
