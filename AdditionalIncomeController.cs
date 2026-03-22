using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
namespace PensionCalculate.Controllers
{
    public class AdditionalIncomeController : Controller
    {
        //
        // GET: /AdditionalIncome/

        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;        
        void FillFinYear()
        {            
            List<tblFinyear> _Finyear = PE.tblFinyears.ToList();
            ViewBag.FinYear = _Finyear;
        }

        public ActionResult Create(int? id)
        {            
            FillFinYear();

            List<AdditionalIncomeModel> _AIM = new List<AdditionalIncomeModel>();
            var AIMList = from List in PE.tblAdditionalIncomes                          
                          select List;

            foreach (var item in AIMList)
            {
                AdditionalIncomeModel AM = new AdditionalIncomeModel();
                AM.AdditionalId = item.AdditionalId;
                AM.AdditionalIncome = item.AdditionalIncome.ToString();
                AM.DepartmentIncome = Convert.ToString(item.DepartmentIncome);
                AM.PPONumber = Convert.ToString(item.PPONumber);
                AM.FinancialYear = Convert.ToString(item.FinancialYear);
                AM.IsTaxableDepartment = Convert.ToBoolean(item.IsTaxableDepartment);
                AM.IsTaxableIncome = Convert.ToBoolean(item.IsTaxableIncome);
                AM.Remarks = item.Remarks;
                AM.TaxEndDate = item.TaxEndDate.ToString();
                AM.TaxStartDate = item.TaxStartDate.ToString();
                AM.TaxType = item.TaxType.ToString();
                _AIM.Add(AM);
            }
            ViewData["AIM"] = _AIM;

            if (id != null && id > 0)
            {
                var additionalincome = from _AIMITEM in PE.tblAdditionalIncomes
                                           from rt in PE.tbluserdetails.Where(x => x.PPOID == _AIMITEM.PPONumber).DefaultIfEmpty()
                                          where _AIMITEM.AdditionalId == id
                                          select new {
                                          _AIMITEM.AdditionalId,
                                          _AIMITEM.Remarks,
                                          _AIMITEM.PPONumber,
                                          _AIMITEM.IsTaxableIncome,
                                          _AIMITEM.IsTaxableDepartment,
                                          _AIMITEM.FinancialYear,
                                          _AIMITEM.DepartmentIncome,
                                          _AIMITEM.CreatedDate,
                                          _AIMITEM.AdditionalIncome,
                                          _AIMITEM.TaxEndDate,
                                          _AIMITEM.TaxRate,
                                          _AIMITEM.TaxStartDate, 
                                          _AIMITEM.Rate,
                                          _AIMITEM.TaxType,
                                          rt.Name
                                          };

                foreach(var tAI in additionalincome)
                {
                AdditionalIncomeModel _AIMUPdate = new AdditionalIncomeModel();
                _AIMUPdate.AdditionalId = tAI.AdditionalId;
                _AIMUPdate.AdditionalIncome = tAI.AdditionalIncome.ToString();
                _AIMUPdate.DepartmentIncome = Convert.ToString(tAI.DepartmentIncome);
                _AIMUPdate.PPONumber = Convert.ToString(tAI.PPONumber);
                _AIMUPdate.FinancialYear = Convert.ToString(tAI.FinancialYear);
                _AIMUPdate.IsTaxableDepartment = Convert.ToBoolean(tAI.IsTaxableDepartment);
                _AIMUPdate.IsTaxableIncome = Convert.ToBoolean(tAI.IsTaxableIncome);
                _AIMUPdate.Remarks = tAI.Remarks;
                _AIMUPdate.TaxEndDate = Convert.ToDateTime(tAI.TaxEndDate).ToString("dd/MM/yyyy");
                _AIMUPdate.TaxStartDate = Convert.ToDateTime(tAI.TaxStartDate).ToString("dd/MM/yyyy");
                _AIMUPdate.TaxType = tAI.TaxType.ToString();
                _AIMUPdate.Rate = Convert.ToString(tAI.Rate);
                _AIMUPdate.TaxRate = Convert.ToString(tAI.TaxRate);
                ViewBag.PPONumber = tAI.PPONumber + " " + tAI.Name;

                return View(_AIMUPdate);
                }                
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(AdditionalIncomeModel ADM)
        {
            DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(ADM.TaxStartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _EndDate = Convert.ToDateTime(DateTime.ParseExact(ADM.TaxEndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            decimal TotalIncome = 0;
            if (Convert.ToInt32(ADM.IsTaxableIncome) == 1)
            {
                TotalIncome = ADM.AdditionalIncome == "" ? 0 : Convert.ToDecimal(ADM.AdditionalIncome);
            }
            if (Convert.ToInt32(ADM.IsTaxableDepartment) == 1)
            {
                TotalIncome = TotalIncome + Convert.ToDecimal(ADM.DepartmentIncome);
            }

            if (ADM.AdditionalId > 0)
            {
                tblAdditionalIncome TAIM = (from _item in PE.tblAdditionalIncomes
                             where _item.AdditionalId == ADM.AdditionalId
                             select _item).FirstOrDefault();

                TAIM.AdditionalIncome = ADM.AdditionalIncome == "" ? 0 : Convert.ToDecimal(ADM.AdditionalIncome);
                TAIM.DepartmentIncome = ADM.DepartmentIncome == "" ? 0 : Convert.ToDecimal(ADM.DepartmentIncome);
                TAIM.FinancialYear = Convert.ToInt32(ADM.FinancialYear);
                TAIM.IsTaxableDepartment = Convert.ToInt32(ADM.IsTaxableDepartment);
                TAIM.IsTaxableIncome = Convert.ToInt32(ADM.IsTaxableIncome);
                TAIM.PPONumber = ADM.PPONumber;
                TAIM.Remarks = ADM.Remarks;
                TAIM.TaxEndDate = _EndDate;
                TAIM.TaxRate = Convert.ToDecimal(ADM.TaxRate);
                TAIM.TaxStartDate = _StartDate;
                TAIM.TaxType = Convert.ToInt32(ADM.TaxType);
                TAIM.FinancialYear = Convert.ToInt32(ADM.FinancialYear);
                PE.SaveChanges();                                
            }
            else
            {
                tbluserdetail User = (from item in PE.tbluserdetails
                                          where item.PPOID == ADM.PPONumber
                                          select item
                                            ).FirstOrDefault();

                int Age = DateTime.Today.Year - User.DOB.Value.Year;

                tblAdditionalIncome TAIM = new tblAdditionalIncome();
                TAIM.AdditionalIncome = ADM.AdditionalIncome == "" ? 0 : Convert.ToDecimal(ADM.AdditionalIncome);
                TAIM.DepartmentIncome = ADM.DepartmentIncome == "" ? 0 : Convert.ToDecimal(ADM.DepartmentIncome);
                TAIM.FinancialYear = Convert.ToInt32(ADM.FinancialYear);
                TAIM.IsTaxableDepartment = Convert.ToInt32(ADM.IsTaxableDepartment);
                TAIM.IsTaxableIncome = Convert.ToInt32(ADM.IsTaxableIncome);
                TAIM.PPONumber = ADM.PPONumber;
                TAIM.Remarks = ADM.Remarks;
                TAIM.TaxEndDate = _EndDate;
                TAIM.TaxStartDate = _StartDate;
                TAIM.TaxType = Convert.ToInt32(ADM.TaxType);
                if (Convert.ToInt32(ADM.TaxType) == 1)                
                    TAIM.TaxRate = User.BasicPensionStatus == 2 ? CalculateTaxForRegularPPO(ADM.PPONumber, TotalIncome, Age) : Convert.ToDecimal(ADM.TaxRate);
                else if (Convert.ToInt32(ADM.TaxType) == 2)
                    TAIM.TaxRate = Convert.ToDecimal(ADM.TaxRate);
                else if (Convert.ToInt32(ADM.TaxType) == 3)
                {
                    TAIM.TaxRate = User.BasicPensionStatus == 2 ? CalculateTaxRateforRegularPPO(ADM.PPONumber,Convert.ToDecimal(ADM.Rate)) : Convert.ToDecimal(ADM.TaxRate);
                    TAIM.Rate = Convert.ToDecimal(ADM.Rate);
                }

                PE.AddTotblAdditionalIncomes(TAIM);
                PE.SaveChanges();                
            }
            return RedirectPermanent("Create");
        }

        protected decimal CalculateTaxForRegularPPO(string PPO,decimal AdditionIncome,int Age)
        {
            decimal _tax = 0, TotalNetpension = 0, TotalTax = 0, NextRemaingPension = 0, NextRemaingTax = 0, NextremaingMonth = 0;
            decimal _taxAmount = 0;

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            SqlCommand cmd = new SqlCommand("GetTaxValueusingAdditionalIncome", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@ppoid", PPO);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TotalNetpension = Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalNetPension"].ToString());
                TotalTax = Convert.ToDecimal(ds.Tables[0].Rows[0]["TotalTax"].ToString());
                NextRemaingPension = Convert.ToDecimal(ds.Tables[0].Rows[0]["NetMonthRemainingNetPension"].ToString());
                NextRemaingTax = Convert.ToDecimal(ds.Tables[0].Rows[0]["Tax"].ToString());
                NextremaingMonth = Convert.ToInt32(ds.Tables[0].Rows[0]["NextPensionMonth"].ToString()); 
            }            

             decimal ActualAmount = 0;
             int CCTax = CommanFunction.GetccValue();
             decimal Amount = AdditionIncome + TotalNetpension + NextRemaingPension;
                _taxAmount = Amount;
                ActualAmount = Amount;
            
                var TaxListAgeWise = from tax in PE.tblTaxes
                                     where Age >= tax.FromAge && Age < tax.TOAge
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
                    _tax = _tax + NextRemaingTax + TotalTax;
                    if (_tax > 0)
                    {
                        _tax = _tax + _tax * CCTax / 100;
                        if (ActualAmount <= 350000)
                        {
                            _tax = _tax - 2500;
                        }
                        if (_tax > 0)
                        {
                            _tax = _tax / NextremaingMonth;
                        }
                        else
                        {
                            _tax = 0;
                        }
                    }
                }
                return _tax;
        }


        protected decimal CalculateTaxRateforRegularPPO(string PPO, decimal Rate)
        {
            decimal _NetPension = 0;
            try
            {
            
                SqlConnection con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();


                SqlCommand cmd = new SqlCommand("GetLastNetPensionusingRate", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@ppoid", PPO);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    _NetPension = Convert.ToDecimal(ds.Tables[0].Rows[0]["NetPension"].ToString());
                }
                _NetPension = (_NetPension * Rate) / 100;
            }
            catch (Exception Ex)
            { 
            
            }

            return _NetPension;
        }

        public int Delete(int? AdditionIncomeID)
        {
            Int32 DeleteStatus = 0;
            if (AdditionIncomeID > 0)
            {
                tblAdditionalIncome AI = (from _item in PE.tblAdditionalIncomes
                             where _item.AdditionalId == AdditionIncomeID
                             select _item).FirstOrDefault();

                PE.DeleteObject(AI);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

    }
}
