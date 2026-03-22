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
using PensionCalculate.Repository;
using OfficeOpenXml;

using WebFormsTest;

namespace PensionCalculate.Controllers
{
    public class LIfePensionCertificateController : Controller
    {
        //
        // GET: /LIfePensionCertificate/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        DataSet ds = new DataSet();
        SqlCommand cmd = null;
        SqlConnection con = null;
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        [HttpGet]
        public ActionResult Creat(int? id)
        {
            try
            {
                List<CertificateModel> _Certificate = new PayScaleRepository().GetAllStopLifeCertificate();
                //var Pension = from List in PE.tblPensionStops
                //              where List.Status == 1
                //              select List;
                
                //foreach (var item in Pension)
                //{
                //    CertificateModel CM = new CertificateModel();
                //    CM.PPONumber = item.PPOID.ToString();
                //    CM.Remarks = item.Remarks;
                //    CM.ToDate = Convert.ToDateTime(item.StartDate).ToString("dd/MM/yyyy");
                //    CM.EndDate = Convert.ToDateTime(item.EndDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(item.EndDate).ToString("dd/MM/yyyy");
                //    CM.Status = 1;
                //    CM.PensionID = item.pensionStopId;
                //    _Certificate.Add(CM);
                //}
                ViewData["Certificate"] = _Certificate;

                FillStartLifeCertificatestart();
                FillStartLifeCertificateStop();
                
                if (id != null && id > 0)
                {
                    var PSlist = from _ps in PE.tblPensionStops
                             from rt in PE.tbluserdetails.Where(x => x.PPOID == _ps.PPOID).DefaultIfEmpty()
                             where _ps.pensionStopId == id
                             select new { 
                              _ps.CreatedDate,
                              _ps.EndDate,
                              _ps.pensionStopId,
                              _ps.PPOID,
                              _ps.Remarks,
                              _ps.StartDate,
                              _ps.Status,                              
                             rt.Name
                         
                             };
                
                    CertificateModel CM = new CertificateModel();
                    foreach (var PS in PSlist)
                    {
                        CM.Status = PS.Status.Value;
                        CM.Remarks = PS.Remarks;
                        CM.ToDate = Convert.ToDateTime(PS.StartDate).ToString("dd/MM/yyyy");
                        CM.EndDate = Convert.ToDateTime(PS.EndDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(PS.EndDate).ToString("dd/MM/yyyy");
                        CM.PPONumber = PS.PPOID.ToString();
                        CM.PensionID = PS.pensionStopId;
                        ViewBag.PPONumber = Convert.ToString(PS.PPOID) + " - " + Convert.ToString(PS.Name);
                    }
                    return View(CM);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = ex.Message.ToString();            
            }
            return View();
        }

        protected void FillStartLifeCertificatestart()
        {
            try
            {
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetLifePensionCertificateStart", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds != null)
                {
                    List<CertificateModel> _Certificate = new List<CertificateModel>();

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        CertificateModel CM = new CertificateModel();
                        CM.PPONumber = ds.Tables[0].Rows[i]["PPOID"].ToString();
                        CM.Remarks = ds.Tables[0].Rows[i]["Remarks"].ToString();
                        CM.EndDate = ds.Tables[0].Rows[i]["EndDate"].ToString();
                        CM.Status = ds.Tables[0].Rows[i]["Status"].ToString() == "Start" ? 1 : 0;
                        _Certificate.Add(CM);
                    }
                    ViewData["StartPension"] = _Certificate;
                    ViewBag.RecordCount = _Certificate.Count();
                }
            }
            catch (Exception ex)
            { 
            
            }
        }

        protected void FillStartLifeCertificateStop()
        {
            try
            {
                DataSet dsStop = new DataSet();
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetLifePensionCertificateStop", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dsStop);
                if (dsStop != null)
                {
                    List<CertificateModel> _Certificate = new List<CertificateModel>();

                    for (int i = 0; i < dsStop.Tables[0].Rows.Count; i++)
                    {
                        CertificateModel CM = new CertificateModel();
                        CM.PPONumber = dsStop.Tables[0].Rows[i]["PPOID"].ToString();
                        CM.Remarks = dsStop.Tables[0].Rows[i]["Remarks"].ToString();
                        CM.ToDate = dsStop.Tables[0].Rows[i]["Start"].ToString();
                        CM.Status = dsStop.Tables[0].Rows[i]["Status"].ToString() == "Start" ? 1 : 0;
                        _Certificate.Add(CM);
                    }
                    ViewData["StopPension"] = _Certificate;
                }
            }
            catch (Exception ex)
            { 
            
            }
        }





        [HttpPost]
        public ActionResult Creat(CertificateModel CM)
        {
            try
            {
                DateTime _StartDate = Convert.ToDateTime(DateTime.ParseExact(CM.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                String ppo = Convert.ToString(CM.PPONumber);
                if (CM.PensionID > 0)
                {
                    tblPensionStop PS = (from _TBLPEn in PE.tblPensionStops
                                         where _TBLPEn.pensionStopId == CM.PensionID
                                         select _TBLPEn).FirstOrDefault();


                    DateTime _ENDDate = Convert.ToDateTime(DateTime.ParseExact(CM.EndDate == "" ? "01-01-1900" : CM.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                    DateTime _ValidDate = Convert.ToDateTime(DateTime.ParseExact(CM.ValidDate == "" ? "01-01-1900" : CM.ValidDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

                    PS.PPOID = Convert.ToString(CM.PPONumber);
                    PS.EndDate = _ENDDate;
                    PS.Remarks = CM.Remarks;
                    PS.Status = CM.Status;
                    PS.ValidUpto = _ValidDate;
                    if (PS.Status == 0)
                    {
                        tbluserdetail Ud = (from u in PE.tbluserdetails
                                            where u.PPOID == ppo
                                            select u).FirstOrDefault();
                        Ud.IsPensionallow = 1;
                    }
                    PE.SaveChanges();
                }
                else
                {
                    DateTime _ENDDate = Convert.ToDateTime("01-01-1900");
                    

                    tblPensionStop TBS = new tblPensionStop();
                    TBS.Status = Convert.ToInt32(CM.Status.ToString());
                    TBS.StartDate = _StartDate;
                    TBS.Remarks = CM.Remarks;
                    TBS.EndDate = _ENDDate;
                    TBS.PPOID = ppo;
                    PE.AddTotblPensionStops(TBS);

                    tbluserdetail Ud = (from u in PE.tbluserdetails
                                        where u.PPOID == ppo
                                        select u).FirstOrDefault();

                    Ud.IsPensionallow = 2;
                    PE.SaveChanges();
                }
            }
            catch (Exception ex)
            { 
            
            }
            return RedirectPermanent("Creat");
        }       

        public ActionResult PensionRoll()
        {
            return View();
        }

        [HttpPost]
        public ActionResult PensionRoll(string Bankname)
        {
           // ViewBag.Date = Date;
            int month = 0;
            int year2 = 0;
            string Remarks = string.Empty;
            string RemarksNew = string.Empty;
            decimal savingLimit = GetSavingLimit();
          
            DateTime currentdadate = DateTime.MinValue;
            int currentda = 0;

            var CurrentDA = (from daitem in PE.tblDas
                             where daitem.DateOfRate.Value.Year == DateTime.Now.Year
                             orderby daitem.DateOfRate descending
                             select daitem).Take(1);

            foreach (var item in CurrentDA)
            {
                currentda = (item.DaRate.Value);
                currentdadate = Convert.ToDateTime(item.DateOfRate);
                ViewBag.Currentda = currentda + "%";
            }

                var _PensionRoll = from _pension in PE.tbluserdetails
                                   from rt in PE.tblLtcs.Where(x => x.LTCDate.Value.Month + 1 == month && x.LTCDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from OT in PE.tblOtherArrears.Where(x => x.ArrearDate.Value.Month + 1 == month && x.ArrearDate.Value.Year == year2 && x.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from R in PE.tblRecoveries.Where(y => y.RecoveryStatus == 1 && (y.RecoveryAmount.Value - y.BalanceAmount) > 0 && y.PPONumber == _pension.PPOID).DefaultIfEmpty()
                                   from t in PE.tblNextmonthTaxes.Where(m => m.PPONUMBER == _pension.PPOID).DefaultIfEmpty()
                                   from S in PE.tblPensionStops.Where(n=>n.PPOID == _pension.PPOID && n.Status==1 ).DefaultIfEmpty()
                                   where _pension.IsPensionallow == 2 && _pension.BankName == (Bankname == "0" ? _pension.BankName : Bankname)
                                   orderby _pension.PPOID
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
                                       LTCStatus = rt.Status,
                                       LTCDate = rt.CreatedDate,
                                       _pension.LastPay,
                                       _pension.Halfyearly,
                                       _pension.DOB,
                                       _pension.IsSavingAllow,
                                       _pension.SavingAmount,
                                       _pension.SavingTodate,
                                       _pension.DOR,
                                       _pension.CurrentDa,
                                       OtherArrearstatus = OT.Status,
                                       Otherarrear = OT.ArrearAmount,
                                       OtherArrearDate = OT.ArrearDate,
                                       RecoveryAmount = R.InstallmentAmount,
                                       RecoveryStatus = R.RecoveryStatus,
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
                                       S.StartDate,
                                       S.EndDate
                                   };

                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                PensionNewSystemEntities PR = new PensionNewSystemEntities();
                foreach (var Item in _PensionRoll)
                {
                    decimal calculatedAmount;
                    int familypension = 0;
                    string PensionerName = string.Empty;
                    if (Item.POC == 3 && Item.EndDate.Value > Item.BasicPensionEndDate)
                    {
                        calculatedAmount = Item.NetFamilyPension.Value;
                        PensionerName = Item.WifeName;
                        familypension = 1;
                    }
                    else
                    {
                        calculatedAmount = Item.NetPension.Value;
                        PensionerName = Item.Name;
                    }

                        PensionerName =Item.POC == 3? Item.WifeName:Item.Name;
                    
                    
                    int Age = DateTime.Today.Year - Item.DOB.Value.Year;
                    decimal _tax = 0;
                    
                    String NetPen = string.Empty;
                    decimal YearlyPension = 0;
                    decimal Amount = 0;
                    
                    if (_tax == 0 && (Item.BasicPensionStatus == 0 || Item.BasicPensionStatus == 2))
                    {
                        NetPen = Convert.ToString((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence);
                        YearlyPension = (Convert.ToDecimal(NetPen) * 12);
                        if (Item.IsSavingAllow == 1 && Item.SavingTodate > Item.EndDate.Value)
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
                        }
                        _tax = _tax / 12;
                    }

                    DateTime PensionStartDate = Item.StartDate.Value;
                    
                    
                    if (Item.LastDa == currentda)
                    {
                        int Stopmonth = Item.EndDate.Value.Month - Item.StartDate.Value.Month;    
                        for (int k = 0; k < Stopmonth; k++)
                        {
                            #region
                            PensionRollModel PRM = new PensionRollModel();
                            PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * Item.LastDa) / 100), MidpointRounding.AwayFromZero));
                            PRM.ADAArrear = "0";
                            if (Item.POC == 3)
                            {
                                PRM.BasicPension = "0";
                                PRM.familyPension = calculatedAmount.ToString();
                            }
                            else
                            {
                                PRM.BasicPension = calculatedAmount.ToString();
                                PRM.familyPension = "0";
                            }

                            PRM.DCRGArrear = "0";
                            PRM.DCRG = "0";
                            PRM.designation = Item.Designation;

                            PRM.TotalCommutation = "0";

                            PRM.DCOconcern = Item.DDOConcern;
                            if (Item.LTCStatus == 1)
                            {
                                PRM.LTCAmount = Convert.ToString(Math.Round(Convert.ToDecimal(calculatedAmount * Item.LastDa) / 100, MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.LTCAmount = "0";
                            }
                            PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(Item.MedicalAllowence), MidpointRounding.AwayFromZero));
                            PRM.Name = PensionerName;
                            PRM.Netpension = Convert.ToString(Math.Round(Convert.ToDecimal(((calculatedAmount + (calculatedAmount * Item.LastDa) / 100) + Item.MedicalAllowence + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear))), MidpointRounding.AwayFromZero));

                            PRM.PPONumber = Item.PPOID.ToString();
                            PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                            PRM.Taxamount = (Math.Round(_tax, MidpointRounding.AwayFromZero)).ToString();
                            if (PensionStartDate > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2))
                            {
                                PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.commutationAmount = "0";
                            }
                            PRM.DOR = Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                            PRM.DOE = Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                            PRM.VoluntaryDate = Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                            PRM.Compulsorydate = Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                            if (Item.OtherArrearstatus == 1)
                            {
                                PRM.OtherArrear = Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.OtherArrear = "0";
                            }

                            PRM.BankName = Item.BankName;
                            PRM.AccountNO = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                            PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                            PRM.Remarks = PensionStartDate.ToString("MMM") + " - " + PensionStartDate.Year + " Pension provided with " + Item.LastDa + " DA";
                            PRM.Month = PensionStartDate.Month;
                            PRM.year = PensionStartDate.Year;
                            PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                            PRM.IFSCCode = Item.IFSCCODE;
                            PRM.panNo = Item.PanNo;
                            PRM.PensionStatus = 1;
                            _PensionRollModel.Add(PRM);
                            PensionStartDate = PensionStartDate.AddMonths(1);
                            #endregion
                        }
                    }
                    else
                    {
                        int Stopmonth = Item.EndDate.Value.Month - Item.StartDate.Value.Month;
                        for (int k = 0; k < Stopmonth; k++)
                        {
                            PensionRollModel PRM = new PensionRollModel();
                            int Adadiff = 0;
                            decimal AdaArrear = 0;
                            int monthdiff = currentdadate.Month - Item.LastDADate.Value.Month;
                            if (monthdiff > 0)
                            {
                                Adadiff = currentda - Item.LastDa.Value;
                                AdaArrear = Convert.ToDecimal((calculatedAmount * Adadiff) / 100) * monthdiff;
                            }

                            PRM.ADAAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero));
                            PRM.ADAArrear = Math.Round(AdaArrear, MidpointRounding.AwayFromZero).ToString();
                            if (Item.POC == 3)
                            {
                                PRM.BasicPension = "0";
                                PRM.familyPension = calculatedAmount.ToString();
                            }
                            else
                            {
                                PRM.BasicPension = calculatedAmount.ToString();
                                PRM.familyPension = "0";
                            }

                            PRM.designation = Item.Designation;
                            PRM.TotalCommutation = "0";
                            PRM.DCOconcern = Item.DDOConcern;
                            
                            PRM.DCRGArrear = "0";
                            PRM.DCRG = "0";                            
                            if (Item.LTCStatus == 1)
                            {
                                PRM.LTCAmount = Convert.ToString(Math.Round(Convert.ToDecimal((calculatedAmount * Item.LastDa) / 100), MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.LTCAmount = "0";
                            }
                            if (Item.OtherArrearstatus == 1)
                            {
                                PRM.OtherArrear = Convert.ToString(Math.Round(Convert.ToDecimal(Item.Otherarrear), MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.OtherArrear = "0";
                            }
                            PRM.MedicalAllowence = Convert.ToString(Math.Round(Convert.ToDecimal(Item.MedicalAllowence), MidpointRounding.AwayFromZero));
                            PRM.Name = PensionerName;
                            PRM.Netpension = Convert.ToString(Math.Round((calculatedAmount + (calculatedAmount * currentda) / 100), MidpointRounding.AwayFromZero) + Item.MedicalAllowence + Convert.ToDecimal(PRM.DCRG) + Convert.ToDecimal(PRM.TotalCommutation) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.OtherArrear) + Convert.ToDecimal(PRM.DCRGArrear) + Convert.ToDecimal(PRM.ADAArrear));
                            PRM.PPONumber = Item.PPOID.ToString();
                            PRM.RecoveryAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.RecoveryAmount == null ? 0 : Item.RecoveryAmount), MidpointRounding.AwayFromZero));
                            PRM.Taxamount = Math.Round(_tax, MidpointRounding.AwayFromZero).ToString();

                            PRM.LastDa = currentda.ToString();
                            PRM.LastDadate = Convert.ToString(currentdadate);
                            if (PensionStartDate > Item.CommutationStartDate && (Item.CommutationStatus == 0 || Item.CommutationStatus == 2))
                            {
                                PRM.commutationAmount = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CommutationPensionMonthly), MidpointRounding.AwayFromZero));
                            }
                            else
                            {
                                PRM.commutationAmount = "0";
                            }
                            PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.Netpension) - (Convert.ToDecimal(PRM.Taxamount) + Convert.ToDecimal(PRM.RecoveryAmount) + Convert.ToDecimal(PRM.commutationAmount)));
                            PRM.DOR = Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOR).ToString("dd/MM/yyyy");
                            PRM.DOE = Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.DOE).ToString("dd/MM/yyyy");
                            PRM.VoluntaryDate = Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.VoluntaryRetirementdate).ToString("dd/MM/yyyy");
                            PRM.Compulsorydate = Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(Item.RetirementTypedate).ToString("dd/MM/yyyy");
                            PRM.Remarks = PensionStartDate.ToString("MMM") + " - " + PensionStartDate.Year + " Pension provided with " + currentda + " DA";

                            PRM.BasicPensionStatus = Item.BasicPensionStatus.Value;
                            PRM.BankName = Item.BankName;
                            PRM.Month = PensionStartDate.Month;
                            PRM.year = PensionStartDate.Year;
                            PRM.AccountNO = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                            PRM.IFSCCode = Item.IFSCCODE;
                            PRM.panNo = Item.PanNo;
                            PRM.PensionStatus = 1;
                            _PensionRollModel.Add(PRM);
                            PensionStartDate = PensionStartDate.AddMonths(1);
                        }
                    }


                }
                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
            


            return View();
        }

        protected Decimal GetTaxValue(decimal NetPension, decimal Medicalamount, int Age, int Month, DateTime RetireButNotPPOIssue, DateTime PPOISSUEDate, decimal nextmonthcommutation, decimal nextmonthTotalPension, int PPO)
        {
            int ADANEW = 0;
            decimal taxableamount = 0;
            DateTime _dor2 = RetireButNotPPOIssue;

            int PBmonth = PPOISSUEDate.AddMonths(-1).Month - _dor2.Month + 12 * (PPOISSUEDate.Year - _dor2.Year);
            DateTime firstDayOfTheMonth = new DateTime(_dor2.Year, _dor2.Month, 1);
            _dor2 = Convert.ToDateTime(firstDayOfTheMonth).AddMonths(1);
            if (PBmonth > 0)
            {
                for (int j = 0; j < PBmonth; j++)
                {


                    string dastartdate = "01/01/" + _dor2.Year;
                    string dasMiddate = "07/01/" + _dor2.Year;
                    DateTime _dastartdate = Convert.ToDateTime(dastartdate);
                    DateTime _dasMiddate = Convert.ToDateTime(dasMiddate);
                    DateTime ADADate = DateTime.MinValue;

                    var DA = from daitem in PE.tblDas
                             where daitem.DateOfRate.Value.Year == _dor2.Year
                             select daitem;

                    int i = 0;
                    int _DaCount = DA.Count();
                    if (_DaCount > 0)
                    {
                        foreach (var item in DA)
                        {
                            if (_DaCount > 1)
                            {
                                if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                                if (i == 1)
                                {
                                    if (_dor2 >= _dasMiddate)
                                    {
                                        ADANEW = item.DaRate.Value;
                                        break;
                                    }
                                }
                                i = 1;
                            }
                            else
                            {
                                if (_dor2 >= _dastartdate && _dor2 < _dasMiddate)
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                                else
                                {
                                    ADANEW = item.DaRate.Value;
                                    break;
                                }
                            }
                        }
                    }
                    _dor2 = _dor2.AddMonths(1);
                    taxableamount = taxableamount + NetPension + (NetPension * ADANEW) / 100 + Medicalamount;
                    // taxableamount=taxableamount+
                }
            }



            decimal Amount = taxableamount + nextmonthTotalPension - nextmonthcommutation;
            decimal _tax = 0;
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
                if (_tax > 0)
                {
                    _tax = _tax / Month;
                }
            }
            return _tax;
        }

        public decimal GetSavingLimit()
        {
            decimal limit = 0;
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();


            cmd = new SqlCommand("GetSavingLimit", con);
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

        public int FinalSave(string BankName)
        {                        
                int returnvalue = 0;                     
                var _P = TempData["PensionRoll"] as List<PensionRollModel>;
                string PPOnumber = string.Empty;
                foreach (var Item in _P)
                {                    
                    tblStopPensionRollList PRM = new tblStopPensionRollList();
                    PRM.AdaAmount = Convert.ToDecimal(Item.ADAAmount);
                    PRM.AdaArrear = Convert.ToDecimal(Item.ADAArrear);
                    PRM.BasicPension = Convert.ToDecimal(Item.BasicPension == "0" ? Item.familyPension : Item.BasicPension);
                    PRM.CreatedDate = DateTime.Now;
                    PRM.DCRGArrear = Convert.ToDecimal(Item.DCRGArrear);
                 
                    PRM.LTCAMOUNT = Convert.ToDecimal(Item.LTCAmount);
                    PRM.MedicalAllowence = Convert.ToDecimal(Item.MedicalAllowence);
                    PRM.Name = Item.Name;
                    PRM.NetPension = Convert.ToDecimal(Item.Netpension);
                    PRM.OtherArrear = Convert.ToDecimal(Item.OtherArrear);
                    PRM.CreatedDate = DateTime.Today;
                    PRM.PaidMonth = Item.Month;
                    PRM.PaidYear = Item.year;
                    PRM.PPONumber = Item.PPONumber;
                    PRM.RecoveryAmount = Convert.ToDecimal(Item.RecoveryAmount);
                    PRM.CommutationMonthly = Convert.ToDecimal(Item.commutationAmount);
                    PRM.TaxAmount = Convert.ToDecimal(Item.Taxamount);
                    PRM.Total = Convert.ToDecimal(Item.TotalAmount);
                    PRM.PensionStatus = Item.PensionStatus;

                    PRM.Remarks = Item.Remarks;
                    
                    PRM.DCRGArrear = Convert.ToDecimal(Item.DCRG);
                    
                    PRM.PensionStatus = Item.PensionStatus;
                    PE.AddTotblStopPensionRollLists(PRM);                    
                    
                    if (Convert.ToDecimal(Item.RecoveryAmount) > 0)
                    {
                        UPdateRecovery(Convert.ToString(Item.PPONumber), Convert.ToDecimal(Item.RecoveryAmount));
                    }
                    if (PPOnumber != Item.PPONumber)
                    {
                        UpdateStatus(Convert.ToInt32(Item.PPONumber));
                        PPOnumber = Item.PPONumber;
                    }
                }
               
                PE.SaveChanges();
                returnvalue = 1;            
            return returnvalue;
        }

        protected void UPdateRecovery(String PPONumber, decimal RecoveryAmount)
        {
            tblRecovery R = (from ra in PE.tblRecoveries
                             where ra.PPONumber == PPONumber
                             select ra).FirstOrDefault();

            R.PPONumber = PPONumber;
            R.BalanceAmount = Convert.ToDecimal(R.BalanceAmount) + RecoveryAmount;
            PE.SaveChanges();
        }

        public void UpdateStatus(int PPONUMBER)
        {
            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("UpdateStatus", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPONumber", PPONUMBER);
            object obj = cmd.ExecuteScalar();            
        }


        public int FinalSaveStart()
        {
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("SaveLifePensionCertificateStart", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;            
            object obj = cmd.ExecuteScalar();            
            

            return 1;
        }

        public int FinalSaveStop()
        {
            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("SaveLifePensionCertificateStop", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;            
            object obj = cmd.ExecuteScalar();
            return 1;
        }


        [HttpGet]
        public ActionResult Report()
        {
            try
            {
                List<CertificateModel> _Certificate = new List<CertificateModel>();
                var Pension = from List in PE.tblPensionStops
                              where List.EndDate != null
                              select List;
                foreach (var item in Pension)
                {
                    CertificateModel CM = new CertificateModel();
                    CM.PPONumber = item.PPOID.ToString();
                    CM.Remarks = item.Remarks;
                    CM.ToDate = Convert.ToDateTime(item.StartDate).ToString("dd/MM/yyyy");
                    CM.EndDate = Convert.ToDateTime(item.EndDate).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(item.EndDate).ToString("dd/MM/yyyy");
                    CM.Status = item.Status.Value;
                    CM.PensionID = item.pensionStopId;
                    _Certificate.Add(CM);
                }
                ViewData["Certificate"] = _Certificate;
            }
            catch (Exception ex)
            { 
            
            }
            return View();
        }

        [HttpPost]
        [HandleError()]
        public ActionResult StopPensionexcel()
        {
            try
            {
                string strerr = string.Empty;
                if (Request.Files["StopUpload"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["StopUpload"].FileName);
                    DataTable dtExcelData = new DataTable();

                    if (extension == ".xlsx")
                    {
                        ExcelPackage package = new ExcelPackage(Request.Files["StopUpload"].InputStream);
                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                        if (workSheet != null)
                        {
                            dtExcelData = package.ToDataTable();
                            string consString = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    //Set the database table name
                                    sqlBulkCopy.DestinationTableName = "dbo.tblPensionStop";

                                    //[OPTIONAL]: Map the Excel columns with that of the database table  tblPensionStopTemp

                                    sqlBulkCopy.ColumnMappings.Add("PPOID", "PPOID");
                                    sqlBulkCopy.ColumnMappings.Add("StartDate", "StartDate");
                                    sqlBulkCopy.ColumnMappings.Add("Remarks", "Remarks");
                                    sqlBulkCopy.ColumnMappings.Add("Status", "Status");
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
            return RedirectToAction("Creat");
        }



        [HttpPost]
        [HandleError()]
        public ActionResult StartPensionexcel()
        {
            try
            {
                string strerr = string.Empty;
                if (Request.Files["StartUpload"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["StartUpload"].FileName);
                    DataTable dtExcelData = new DataTable();

                    if (extension == ".xlsx")
                    {
                        ExcelPackage package = new ExcelPackage(Request.Files["StartUpload"].InputStream);
                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                        if (workSheet != null)
                        {
                            dtExcelData = package.ToDataTable();
                            string consString = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
                            using (SqlConnection con = new SqlConnection(consString))
                            {
                                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                                {
                                    //Set the database table name
                                    sqlBulkCopy.DestinationTableName = "dbo.tblPensionStop";

                                    //[OPTIONAL]: Map the Excel columns with that of the database table tblPensionStopTemp

                                    sqlBulkCopy.ColumnMappings.Add("PPOID", "PPOID");
                                    sqlBulkCopy.ColumnMappings.Add("EndDate", "EndDate");
                                    sqlBulkCopy.ColumnMappings.Add("Remarks", "Remarks");
                                    sqlBulkCopy.ColumnMappings.Add("Status", "Status");
                                    sqlBulkCopy.ColumnMappings.Add("ValidUpto", "ValidUpto");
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
                TempData["Error"] = ex.Message.ToString();
            }
            finally
            {                
            }            
            return RedirectToAction("Creat");
        }

        public int DeleteLifeCertificateData()
        {            
            Int32 DeleteStatus = 0;
            try
            {                
                    SqlConnection con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    SqlCommand cmd = new SqlCommand("Proc_DeleteLifeCertificateTempData", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;

                    object obj = cmd.ExecuteScalar();

                    if (obj == null)
                    {
                        DeleteStatus = 1;
                    }              
            }
            catch (Exception ex)
            {
                DeleteStatus = 0;
            }
            return DeleteStatus;
        }

    }
    
}
