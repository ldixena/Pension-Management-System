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
    public class DCRGController : Controller
    {        
        // GET: /DCRG/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        SqlCommand cmd = null;
        public ActionResult DCRGPensionRoll()
        {
            GetPreviosPPO();
            return View();            
        }

        protected void GetPreviosPPO()
        {
            DateTime _Date = DateTime.Now.AddMonths(1);

            //var _PensionRoll = (from _pension in PE.tbluserdetails
            //                    where _pension.BasicPensionStatus.Value == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < DO
            //                    select _pension).ToList();

            var _PensionRoll = (from _pension in PE.tbluserdetails
            where _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date 
            &&  (_pension.CommutationStatus==1 || _pension.DCRGStatus==1 || (_pension.DCRGStatus==2 && _pension.WithHeld>0 && _pension.ISWithHeldRelease==1))                     
                    || (_pension.DCRGARREAR > 0 && _pension.DCRGARREARSTATUS == 1 && _pension.IsPensionallow == 1)
                    || (_pension.RevisedRecovery > 0 && _pension.RevisedRecoveryStatus==1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.DCRGStatus==2)
                    || (_pension.IsEPF == 1 || _pension.IsPanelRent == 1 || _pension.IsOther == 1 || _pension.IsShortage == 1 && (_pension.DCRGStatus == 2 || _pension.DCRGStatus==4) 
                    )
                                    select _pension
                                    ).ToList();

            if (_PensionRoll != null)
                ViewBag.PreviousPPO = _PensionRoll.Select(N => new SelectListItem { Text = N.PPOID, Value = N.PPOID.ToString() });

        }

        [HttpPost]
        public ActionResult DCRGPensionRoll(string Date,string BankName, string ppono)
        {
            try
            {
                DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                var _PensionRoll = from _pension in PE.tbluserdetails
                                   where _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && (_pension.CommutationStatus == 1 || _pension.DCRGStatus == 1 || (_pension.DCRGStatus == 2 && _pension.WithHeld > 0 && _pension.ISWithHeldRelease == 1))
                                           && _pension.BankName == (BankName == "0" ? _pension.BankName : BankName)
                                           || (_pension.DCRGARREAR > 0 && _pension.DCRGARREARSTATUS == 1 && _pension.IsPensionallow == 1)
                                           || (_pension.RevisedRecovery > 0 && _pension.RevisedRecoveryStatus == 1 && _pension.IsPensionallow == 1 && _pension.DOIPPO < _Date && _pension.DCRGStatus == 2)
                                           || (_pension.IsEPF == 1 || _pension.IsPanelRent == 1 || _pension.IsOther == 1 || _pension.IsShortage == 1 && (_pension.DCRGStatus == 2 || _pension.DCRGStatus == 4))
                                   orderby _pension.PPOID
                                   select new
                                   {
                                       _pension.PPOID,
                                       Name = _pension.Name,
                                       _pension.WifeName,
                                       _pension.Designation,
                                       _pension.DDOConcern,
                                       _pension.DCRG,
                                       _pension.DCRGStatus,
                                       _pension.CumatationPension,
                                       _pension.BankName,
                                       _pension.AccountNo,
                                       _pension.CommutationStatus,
                                       _pension.IFSCCODE,
                                       _pension.POC,
                                       _pension.WithHeld,
                                       _pension.Recovery,
                                       _pension.NetAmountDCRG,
                                       _pension.ISWithHeldRelease,
                                       _pension.DCRGARREARSTATUS,
                                       _pension.DCRGARREAR,
                                       _pension.EPFShare,
                                       _pension.IsEPF,
                                       _pension.PanelRent,
                                       _pension.IsPanelRent,
                                       _pension.Shortageamount,
                                       _pension.IsShortage,
                                       _pension.OtherAmount,
                                       _pension.IsOther,
                                       _pension.RevisedRecovery,
                                       _pension.EPFReleased,
                                       _pension.PanelRentReleased,
                                       _pension.OtherAmountReleased,
                                       _pension.RecoveryReleased,
                                       _pension.SortRentReleased,
                                       _pension.WithHeldReleased,
                                       _pension.CommutationRecovery,
                                       _pension.NetCommutation
                                   };

                List<PensionRollModel> _PensionRollModel = new List<PensionRollModel>();
                foreach (var Item in _PensionRoll)
                {
                    string Errrstrin = string.Empty;
                    Errrstrin = Errrstrin + "Start "; 
                    int matchPPO = 0;
                    if (!string.IsNullOrEmpty(ppono))
                    {
                        if (ppono.Contains(Item.PPOID))
                        {

                            matchPPO = 1;
                            ViewBag.MatchPPO = 1;
                        }
                    }
                    if (matchPPO == 1 || ppono == "")
                    {
                        Errrstrin = Errrstrin + "PPO ID -"+Item.PPOID;                       
                        if ((Convert.ToDecimal(Item.DCRG) > 0))
                        {
                            ViewBag.DCrg = "DCRG";

                            var lis = (from ite in PE.tblDCRGAmounts
                                       where ite.PPONumber == Item.PPOID
                                       orderby ite.PaidDate descending
                                       select ite).Sum(x => x.NetAmountDcrg);


                            PensionRollModel PRM = new PensionRollModel();
                            if (Item.DCRGStatus == 2 && Item.DCRGARREARSTATUS == 2 && Item.ISWithHeldRelease == 0)
                            {
                                PRM.DCRG = "0";
                                PRM.ADAAmount = "0"; // Recovery
                                PRM.MedicalAllowence = "0"; // Already Paid
                            }
                            else if (Item.DCRGARREARSTATUS == 1)
                            {
                                PRM.DCRG = (Convert.ToDecimal(Item.DCRG) + Convert.ToDecimal(Item.DCRGARREAR)).ToString();
                                PRM.MedicalAllowence = Convert.ToString(Convert.ToDecimal(lis)); // Already Paid
                            }
                            else
                            {
                                PRM.DCRG = Convert.ToString(Math.Round(Convert.ToDecimal(Item.DCRG), MidpointRounding.AwayFromZero));
                                PRM.MedicalAllowence = Convert.ToString(Convert.ToDecimal(lis)); // Already Paid
                            }
                            
                            PRM.ADAAmount = Convert.ToString(Item.Recovery); // Recovery
                            if (Item.ISWithHeldRelease == 0)
                                PRM.familyPension = Convert.ToString(Item.WithHeld); // With Held                        
                            else
                                PRM.familyPension = "0"; // With Held                                                   

                          

                            var CommutationAmountSum = (from ite in PE.tblDCRGAmounts
                                                        where ite.PPONumber == Item.PPOID
                                                        select ite).Sum(x => x.CommutationAmount);

                            var Alreadypaid = (from ite in PE.tblDCRGAmounts
                                       where ite.PPONumber == Item.PPOID                                       
                                               select ite).Sum(x => x.NetCommutation); 


                            

                            if (Item.EPFShare > 0)
                                PRM.LTCAmount = (Item.EPFShare).ToString();// EPF Value Store here                        
                            else
                                PRM.LTCAmount = "0";

                            if (Item.PanelRent > 0)
                                PRM.LastDa = (Item.PanelRent).ToString();// Panel Rent Value Store here                        
                            else
                                PRM.LastDa = "0";

                            if (Item.Shortageamount > 0)
                                PRM.Month = Convert.ToInt32(Item.Shortageamount);// EPF Value Store here                        
                            else
                                PRM.Month = 0;
                            
                            if (Item.OtherAmount > 0)
                                PRM.OtherArrear = (Item.OtherAmount).ToString();// EPF Value Store here                        
                            else
                                PRM.OtherArrear = "0";

                            if (Item.CommutationStatus == 2)
                            {
                                PRM.TotalCommutation = "0";
                                PRM.CommutationDiff = "0";                                
                                PRM.CommutationRecovery = "0";
                                PRM.Commutationnet = "0";
                                PRM.CommutationAlreadyPaid = "0";
                            }
                            else
                            {
                                PRM.CommutationDiff = "0";
                                PRM.TotalCommutation = Convert.ToString(Math.Round(Convert.ToDecimal(Item.CumatationPension.Value), MidpointRounding.AwayFromZero));
                                PRM.CommutationRecovery = Convert.ToString(Item.CommutationRecovery);
                                PRM.Commutationnet = Convert.ToString(Item.NetCommutation);
                                PRM.CommutationAlreadyPaid =  Convert.ToString(Alreadypaid);


                            }
                            tbl_CommutationMaster CMU = PE.tbl_CommutationMaster.Where(x => x.PPONumber == Item.PPOID).FirstOrDefault();
                            tblDCRGAmount DCRGAmount = PE.tblDCRGAmounts.Where(x => x.PPONumber == Item.PPOID).FirstOrDefault();
                            if (CMU != null)
                            {
                                PRM.CommutationDiff = Convert.ToString(CMU.CommutationDifference);
                              //  PRM.CommutationRecovery = Convert.ToString(CMU.RevisedRecovAmt);
                              //  PRM.Commutationnet = Convert.ToString(CMU.FinalCommutationAmt);
                              //  PRM.CommutationRemarks = Convert.ToString(CMU.Remarks);
                            }
                            else
                            {
                                PRM.CommutationDiff = "0";
                               // PRM.CommutationRecovery = "0";
                               // PRM.CommutationRemarks = "";
                            }                            

                            //tbl_CommutationMaster CMU = PE.tbl_CommutationMaster.Where(x => x.PPONumber == Item.PPOID).FirstOrDefault();
                            //
                            //if (CMU != null)
                            //{
                            //    PRM.CommutationDiff = Convert.ToString(CMU.CommutationDifference);
                            //    PRM.CommutationRecovery = Convert.ToString(CMU.RevisedRecovAmt);
                            //    PRM.Commutationnet = Convert.ToString(CMU.FinalCommutationAmt);
                            //    PRM.CommutationRemarks = Convert.ToString(CMU.Remarks);
                            //}
                            //else
                            //{
                            //    PRM.CommutationDiff = "0";
                            //    PRM.CommutationRecovery = "0";
                            //    PRM.CommutationRemarks = "";
                            //}
                            PRM.CommutationRemarks = "";                            
                            
                            //PRM.Commutationnet = Convert.ToString(Math.Round(Convert.ToDecimal(PRM.TotalCommutation) - (Convert.ToDecimal(PRM.CommutationAlreadyPaid) + Convert.ToDecimal(PRM.CommutationDiff) + Convert.ToDecimal(PRM.CommutationRecovery)), MidpointRounding.AwayFromZero));

                            decimal DiffRecovery = 0;
                            if (Item.RevisedRecovery > 0)
                            {
                                PRM.Srno = Item.RevisedRecovery.ToString();
                                DiffRecovery = Convert.ToDecimal(Item.Recovery) - Convert.ToDecimal(Item.RevisedRecovery);
                            }
                            PRM.BasicPension = (Convert.ToDecimal(PRM.DCRG) + DiffRecovery - (Convert.ToDecimal(PRM.MedicalAllowence) + Convert.ToDecimal(PRM.familyPension == "" ? "0" : PRM.familyPension) + Convert.ToDecimal(PRM.ADAAmount) + Convert.ToDecimal(PRM.LTCAmount) + Convert.ToDecimal(PRM.LastDa) + Convert.ToDecimal(PRM.Month) + Convert.ToDecimal(PRM.OtherArrear))).ToString();
                            Errrstrin = Errrstrin + ",J";
                            PRM.designation = Item.Designation;
                            PRM.DCOconcern = Item.DDOConcern;
                            PRM.Name = Item.POC == 3 ? Item.WifeName : Item.Name;
                            PRM.PPONumber = Item.PPOID.ToString();
                            PRM.BankName = Item.BankName;
                            PRM.AccountNO = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                            //PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) + Convert.ToDecimal(PRM.TotalCommutation));
                            PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) + Convert.ToDecimal(PRM.Commutationnet));
                            PRM.panNo = Item.ISWithHeldRelease.Value.ToString();
                            PRM.CurrentPPO = Item.DCRGARREARSTATUS.ToString();
                            PRM.IFSCCode = Item.IFSCCODE;
                            if (Item.DCRGStatus > 1 || Item.CommutationStatus > 1)
                            {
                                PRM.BasicPensionEndDate = "1";
                            }
                            else
                            {
                                PRM.BasicPensionEndDate = "0";
                            }
                            Errrstrin = Errrstrin + ",K";
                            ViewBag.message = Errrstrin;
                            _PensionRollModel.Add(PRM);
                        }
                        else if (Convert.ToInt32(Item.CumatationPension) > 0 && Item.CommutationStatus != 2)
                        {
                            ViewBag.DCrg = "Commutation";
                            PensionRollModel PRM = new PensionRollModel();
                            PRM.BasicPension = "0";
                            PRM.familyPension = "0";
                            PRM.MedicalAllowence = "0";
                            PRM.ADAAmount = "0";
                            PRM.LTCAmount = "0";
                            PRM.LastDa = "0";
                            PRM.Month = 0;
                            PRM.OtherArrear = "0";
                            PRM.BasicPensionEndDate = "0";

                            PRM.DCRG = Item.DCRGStatus == 2 ? "0" : Convert.ToString(Math.Round(Convert.ToDecimal(Item.DCRG), MidpointRounding.AwayFromZero));
                            PRM.TotalCommutation = Item.CommutationStatus == 2 ? "0" : Convert.ToString(Math.Round(Convert.ToDecimal(Item.CumatationPension.Value), MidpointRounding.AwayFromZero));

                            var CommutationAmountSum = (from ite in PE.tblDCRGAmounts
                                                        where ite.PPONumber == Item.PPOID
                                                        select ite).Sum(x => x.CommutationAmount);

                            tbl_CommutationMaster CMU = PE.tbl_CommutationMaster.Where(x => x.PPONumber == Item.PPOID).FirstOrDefault();

                            if (CMU != null)
                            {
                                PRM.CommutationDiff = Convert.ToString(CMU.CommutationDifference);
                                PRM.CommutationRecovery = Convert.ToString(CMU.RevisedRecovAmt);
                                PRM.Commutationnet = Convert.ToString(CMU.FinalCommutationAmt);
                                PRM.CommutationRemarks = Convert.ToString(CMU.Remarks);
                            }
                            else
                            {
                                PRM.CommutationDiff = "0";
                                PRM.CommutationRecovery = "0";
                                PRM.Commutationnet = "0";
                                PRM.CommutationRemarks = "";
                            }
                            PRM.CommutationAlreadyPaid = Convert.ToString(Convert.ToDecimal(CommutationAmountSum));
                            PRM.Commutationnet = Convert.ToString(Math.Round(Convert.ToDecimal(PRM.TotalCommutation) - (Convert.ToDecimal(PRM.CommutationAlreadyPaid) + Convert.ToDecimal(PRM.CommutationDiff) + Convert.ToDecimal(PRM.CommutationRecovery)), MidpointRounding.AwayFromZero));

                            PRM.designation = Item.Designation;
                            PRM.DCOconcern = Item.DDOConcern;
                            PRM.Name = Item.POC == 3 ? Item.WifeName : Item.Name;
                            PRM.PPONumber = Item.PPOID.ToString();
                            PRM.BankName = Item.BankName;
                            PRM.AccountNO = Convert.ToString(Item.AccountNo) == "" ? "" : "`" + Item.AccountNo;
                            PRM.TotalAmount = Convert.ToString(Convert.ToDecimal(PRM.BasicPension) + Convert.ToDecimal(PRM.Commutationnet));
                            PRM.IFSCCode = Item.IFSCCODE;
                            if (Item.DCRGStatus > 1 || Item.CommutationStatus > 1)
                                PRM.BasicPensionEndDate = "1";

                            _PensionRollModel.Add(PRM);
                        }
                    }
                }
                ViewData["PensionRoll"] = _PensionRollModel;
                TempData["PensionRoll"] = _PensionRollModel;
                GetPreviosPPO();
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message.ToString();
            }
            return View();
        }

        public int FinalSave(String Date, string BankName)
        {           
            int returnvalue = 0;
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));                       
                var _P = TempData["PensionRoll"] as List<PensionRollModel>;             
                foreach (var Item in _P)
                {
                    tblDCRGAmount DA = new tblDCRGAmount();

                    DA.PaidDate = DateTime.Now;
                    DA.Name = Item.Name;                                     
                    DA.PPONumber = Convert.ToString(Item.PPONumber);                  
                    DA.BankName = Item.BankName;
                    DA.Remarks = Item.Remarks;
                    DA.CommutationAmount = Convert.ToDecimal(Item.TotalCommutation);
                    DA.DCRGAmount = Convert.ToDecimal(Item.DCRG);
                    DA.AccountNO = Item.AccountNO;
                    DA.WithHeld = Convert.ToDecimal(Item.familyPension);
                    DA.Recovery = Convert.ToDecimal(Item.ADAAmount);
                    DA.NetAmountDcrg = Convert.ToDecimal(Item.BasicPension);
                    DA.AlreadyPaid = Convert.ToDecimal(Item.MedicalAllowence);
                    DA.RevisedRecovery = Convert.ToDecimal(Item.Srno);

                    DA.EPFAmount = Convert.ToDecimal(Item.LTCAmount);
                    DA.PanelRent = Convert.ToDecimal(Item.LastDa);
                    DA.ShortageAmount = Convert.ToDecimal(Item.Month);
                    DA.OtherAmount = Convert.ToDecimal(Item.OtherArrear);

                    DA.CommutationRecovery = Convert.ToDecimal(Item.CommutationRecovery);
                    DA.NetCommutation = Convert.ToDecimal(Item.Commutationnet);
                    DA.CommutationDiff = Convert.ToDecimal(Item.CommutationDiff);
                    PE.AddTotblDCRGAmounts(DA);
                    
                    DA.PPOBeforedate = _Date;
                    if ((Convert.ToDecimal(Item.DCRGArrear) > 0 || Convert.ToDecimal(Item.DCRG) > 0) && Convert.ToInt32(Item.panNo) == 0)
                    {
                        UpdatedCRGStatus(Convert.ToString(Item.PPONumber));
                    }
                    if (Convert.ToInt32(Item.CurrentPPO)==1)
                    {
                        UpdatedCRGArrearStatus(Convert.ToString(Item.PPONumber));
                    }

                    if (Convert.ToInt32(Item.panNo)==1)
                    {
                        UpdateWithHeldStatus(Convert.ToString(Item.PPONumber));
                    }

                    if (Convert.ToDecimal(Item.TotalCommutation) > 0)
                    {
                        UpdateCommutationStatus(Convert.ToString(Item.PPONumber));
                    }                                                          

                }
                PE.SaveChanges();
                returnvalue = 1;
            
            return returnvalue;
        }

        protected void UpdatedCRGArrearStatus(String PPONumber)
        {
            tbluserdetail tu = (from dcrgupdate in PE.tbluserdetails
                                where dcrgupdate.PPOID == PPONumber
                                select dcrgupdate).FirstOrDefault();
            tu.DCRGARREARSTATUS = 2;
            PE.SaveChanges();
        }

        protected void UpdatedCRGStatus(String PPONumber)
        {
            tbluserdetail tu = (from dcrgupdate in PE.tbluserdetails
                                where dcrgupdate.PPOID == PPONumber
                                select dcrgupdate).FirstOrDefault();
            tu.DCRGStatus = 2;
            PE.SaveChanges();
        }

        protected void UpdateWithHeldStatus(String PPONumber)
        {
            // Status update will be of DCRG but it only personel use
            tbluserdetail tu = (from dcrgupdate in PE.tbluserdetails
                                where dcrgupdate.PPOID == PPONumber
                                select dcrgupdate).FirstOrDefault();
            tu.DCRGStatus = 4;
            tu.ISWithHeldRelease = 2;
            PE.SaveChanges();
        }

        protected void UpdateCommutationStatus(String PPONumber)
        {
            tbluserdetail tu = (from dcrgupdate in PE.tbluserdetails
                                where dcrgupdate.PPOID == PPONumber
                                select dcrgupdate).FirstOrDefault();
            tu.CommutationStatus = 2;
            PE.SaveChanges();
        }

        public ActionResult EditDcrgRoll()
        {
            return View();
        }

        [HttpPost]
        public ActionResult EditDcrgRoll(string Date, string BankName)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            var _PensionRoll = from _pension in PE.tblDCRGAmounts
                               where (_pension.PaidDate.Value).Month == _Date.Month && (_pension.PaidDate.Value).Year == _Date.Year && (_pension.PaidDate.Value).Day == _Date.Day
                               && _pension.BankName == (BankName == "0" ? _pension.BankName : BankName)                               
                               orderby _pension.PPONumber
                               select new
                               {
                                   _pension.PPONumber,
                                   Name = _pension.Name,
                                   _pension.AccountNO,
                                   _pension.AlreadyPaid,
                                   _pension.BankName,
                                   _pension.CommutationAmount,
                                   _pension.DCRGAmount,
                                   _pension.DCRGID,
                                   _pension.EPFAmount,                                   
                                   _pension.NetAmountDcrg,
                                   _pension.OtherAmount,
                                   _pension.PaidDate,
                                   _pension.PanelRent,
                                   _pension.PPOBeforedate,
                                   _pension.Recovery,
                                   _pension.Remarks,
                                   _pension.RevisedRecovery,
                                   _pension.ShortageAmount,
                                   _pension.WithHeld                                   
                               };

            List<DCRGAmountS> _tblDCRGAmount = new List<DCRGAmountS>();
            foreach (var Item in _PensionRoll)
            {
                DCRGAmountS _da = new DCRGAmountS();
                _da.WithHeld = Item.WithHeld == null ? "0" : Convert.ToString(Item.WithHeld);
                _da.ShortageAmount = Item.ShortageAmount == null ? "0" : Convert.ToString(Item.ShortageAmount);
                _da.RevisedRecovery = Item.RevisedRecovery == null ? "0" : Convert.ToString(Item.RevisedRecovery);
                _da.Remarks = Item.Remarks;
                _da.Recovery = Item.Recovery == null ? "0" : Convert.ToString(Item.Recovery);
                _da.PPONumber = Item.PPONumber.ToString();
                _da.PPOBeforedate = Convert.ToDateTime(Item.PPOBeforedate).ToString("dd/MM/yyyy");
                _da.PanelRent = Item.PanelRent == null ? "0" : Convert.ToString(Item.PanelRent);
                _da.PaidDate = Convert.ToDateTime(Item.PaidDate).ToString("dd/MM/yyyy");
                _da.OtherAmount = Item.OtherAmount == null ?"0" : Convert.ToString(Item.OtherAmount);
                _da.NetAmountdCRG = Item.NetAmountDcrg == null ? "0" : Convert.ToString(Item.NetAmountDcrg); 
                _da.Name = Item.Name;
                _da.EPFRent = Item.EPFAmount == null ? "0" : Convert.ToString(Item.EPFAmount);
                _da.DCRGID = Item.DCRGID;
                _da.DCRGAmount = Item.DCRGAmount == null ? "0" : Convert.ToString(Item.DCRGAmount);
                _da.CommutationAmount = Item.CommutationAmount == null ? "0" : Convert.ToString(Item.CommutationAmount);
                _da.BankName = Item.BankName;
                _da.AlreadyPaid = Item.AlreadyPaid == null ? "0" : Convert.ToString(Item.AlreadyPaid);
                _da.Account = Item.AccountNO;
                _tblDCRGAmount.Add(_da);
            }
            ViewData["DCRGAmount"] = _tblDCRGAmount;
            
            return View();
        }
        public int Save(String PPONUMBER, string Name, string DCRGAmount, string Commutation, string Alreadypaid, string WithHeld, string Recovery, string RevisedRecovery, string PanelRent, string EPFRent, string ShortageAmount, string NetAmountDCRG, String AccountNo, String BankName, string Remarks, String PaidDate, int DCRGID)
        {
            DateTime _Date = Convert.ToDateTime(DateTime.ParseExact(PaidDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            int returnvalue = 0;
            if (DCRGID > 0)
            {
                tblDCRGAmount PRM = (from item in PE.tblDCRGAmounts
                                        where item.DCRGID == DCRGID
                                        select item).FirstOrDefault();

                PRM.PPONumber = PPONUMBER;
                PRM.Name = Name;
                PRM.DCRGAmount = Convert.ToDecimal(DCRGAmount == "" ? "0" : DCRGAmount);
                PRM.CommutationAmount = Convert.ToDecimal(Commutation == "" ? "0" : Commutation);
                PRM.AlreadyPaid = Convert.ToDecimal(Alreadypaid == "" ? "0" : Alreadypaid);
                PRM.WithHeld = Convert.ToDecimal(WithHeld == "" ? "0" : WithHeld);
                PRM.Recovery = Convert.ToDecimal(Recovery == "" ? "0" : Recovery);
                PRM.RevisedRecovery = Convert.ToDecimal(RevisedRecovery == "" ? "0" : RevisedRecovery);
                PRM.PanelRent = Convert.ToDecimal(PanelRent == "" ? "0" : PanelRent);
                PRM.EPFAmount = Convert.ToDecimal(EPFRent == "" ? "0" : EPFRent);
                PRM.ShortageAmount = Convert.ToDecimal(ShortageAmount == "" ? "0" : ShortageAmount);
                PRM.NetAmountDcrg = Convert.ToDecimal(NetAmountDCRG == "" ? "0" : NetAmountDCRG);
                
                PRM.AccountNO = AccountNo;
                PRM.PaidDate = _Date;
                PRM.BankName = BankName;
                PRM.Remarks = Remarks;                                 
                PE.SaveChanges();
                returnvalue = 1;
            }
            else
            {
                tblDCRGAmount PRM = new tblDCRGAmount();
                PRM.PPONumber = PPONUMBER;
                PRM.Name = Name;
                PRM.DCRGAmount = Convert.ToDecimal(DCRGAmount == "" ? "0" : DCRGAmount);
                PRM.CommutationAmount = Convert.ToDecimal(Commutation == "" ? "0" : Commutation);
                PRM.AlreadyPaid = Convert.ToDecimal(Alreadypaid == "" ? "0" : Alreadypaid);
                PRM.WithHeld = Convert.ToDecimal(WithHeld == "" ? "0" : WithHeld);
                PRM.Recovery = Convert.ToDecimal(Recovery == "" ? "0" : Recovery);
                PRM.RevisedRecovery = Convert.ToDecimal(RevisedRecovery == "" ? "0" : RevisedRecovery);
                PRM.PanelRent = Convert.ToDecimal(PanelRent == "" ? "0" : PanelRent);
                PRM.EPFAmount = Convert.ToDecimal(EPFRent == "" ? "0" : EPFRent);
                PRM.ShortageAmount = Convert.ToDecimal(ShortageAmount == "" ? "0" : ShortageAmount);
                PRM.NetAmountDcrg = Convert.ToDecimal(NetAmountDCRG == "" ? "0" : NetAmountDCRG);
                PRM.AccountNO = AccountNo;
                PRM.PaidDate = _Date;
                PRM.BankName = BankName;
                PRM.Remarks = Remarks;                
                PE.AddTotblDCRGAmounts(PRM);
                PE.SaveChanges();
                returnvalue = 1;
            }
            return returnvalue;
        }

        public ActionResult Create(int? id)
        {

            if (TempData["message"] != null)
            {
                if (TempData["message"].ToString() == "Added")
                {
                    ViewBag.Message = "Record Save Successfully";
                }
            }

            tbluserdetail ud = (from item in PE.tbluserdetails
                                where item.UserId == id
                                select item).FirstOrDefault();

            TempData["Id"] = id;

            List<tblDCRGAmount> _tblDCRGAmount = (from dcrg in PE.tblDCRGAmounts
                                                  where dcrg.PPONumber == ud.PPOID
                                                  select dcrg).ToList();

            ViewData["DCRG"] = _tblDCRGAmount;

            decimal NetDCRGAmount = 0;
            decimal Withheld = 0;
            decimal Recovery = 0;
            decimal EPFRent = 0;
            decimal PanelRent = 0;
            decimal ShortAmount = 0;
            decimal OtherAmount = 0;

            decimal DCRGAmount = 0;

            con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            cmd = new SqlCommand("GetlastDcrgDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@PPONumber", ud.PPOID);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    NetDCRGAmount =Convert.ToDecimal(ds.Tables[0].Rows[0]["AlreadyPaid"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[0]["NetAmountDcrg"]);
                    Withheld = Convert.ToDecimal(ds.Tables[0].Rows[0]["WithHeld"].ToString());
                    Recovery = Convert.ToDecimal(ds.Tables[0].Rows[0]["Recovery"].ToString());
                    EPFRent = Convert.ToDecimal(ds.Tables[0].Rows[0]["EPFAmount"].ToString());
                    PanelRent = Convert.ToDecimal(ds.Tables[0].Rows[0]["PanelRent"].ToString());
                    ShortAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["ShortageAmount"].ToString());
                    OtherAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["OtherAmount"]);
                    DCRGAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["DCRGAmount"].ToString());          
                }
            }
            RevisedDCRGModel UM = new RevisedDCRGModel();
            UM.PPONumber = ud.PPOID;

            UM.DCRG = DCRGAmount.ToString();
            UM.EPFRent = Convert.ToString(EPFRent);
            UM.ShorRent = Convert.ToString(ShortAmount);
            UM.OtherAmt = Convert.ToString(OtherAmount);                        
            UM.Net = NetDCRGAmount.ToString();
            UM.PanelRent = PanelRent.ToString();
            UM.Recovery = Recovery.ToString();
            UM.WithHeld = Withheld.ToString();



            return View(UM);
        }

        [HttpPost]
        public ActionResult Create(RevisedDCRGModel RCM)
        {
            try
            {            
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("SaveDCRGDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;                
                cmd.Parameters.AddWithValue("@PPONumber", RCM.PPONumber);
                cmd.Parameters.AddWithValue("@DCRGAmt", Convert.ToDecimal(RCM.DCRG == null ? "0" : RCM.DCRG));                
                cmd.Parameters.AddWithValue("@Withheld", Convert.ToDecimal(RCM.WithHeld == null ? "0" : RCM.WithHeld));
                cmd.Parameters.AddWithValue("@Recovery", Convert.ToDecimal(RCM.Recovery == null ? "0" : RCM.Recovery));
                cmd.Parameters.AddWithValue("@net", RCM.Net);
                cmd.Parameters.AddWithValue("@RevisedDCRGAmt", Convert.ToDecimal(RCM.RevisedDCRGAmt == null ? "0" : RCM.RevisedDCRGAmt));
                cmd.Parameters.AddWithValue("@PanelRent", Convert.ToDecimal(RCM.PanelRent == null ? "0" : RCM.PanelRent));
                cmd.Parameters.AddWithValue("@EPFRent", Convert.ToDecimal(RCM.EPFRent == null ? "0" : RCM.EPFRent));
                cmd.Parameters.AddWithValue("@ShortRent", Convert.ToDecimal(RCM.ShorRent == null ? "0" : RCM.ShorRent));
                cmd.Parameters.AddWithValue("@OtherAmt", Convert.ToDecimal(RCM.OtherAmt == null ? "0" : RCM.OtherAmt));
                cmd.Parameters.AddWithValue("@RevisedRecovery", Convert.ToDecimal(RCM.RevisedRecovery == null ? "0" : RCM.RevisedRecovery));
                cmd.Parameters.AddWithValue("@FinalAmt", Convert.ToDecimal(RCM.FinalAmount == null ? "0" : RCM.FinalAmount));
                cmd.Parameters.AddWithValue("@ReleasedAmt", Convert.ToDecimal(RCM.ReleaseAmount == null ? "0" : RCM.ReleaseAmount));

                cmd.Parameters.AddWithValue("@WithHeldReleasedAmt", Convert.ToDecimal(RCM.WithheldAmountRelease == null ? "0" : RCM.WithheldAmountRelease));
                cmd.Parameters.AddWithValue("@ShortAmountRelease", Convert.ToDecimal(RCM.ShortAmountRelease == null ? "0" : RCM.ShortAmountRelease));
                cmd.Parameters.AddWithValue("@RecoveryAmountRelease", Convert.ToDecimal(RCM.RecoveryAmountRelease == null ? "0" : RCM.RecoveryAmountRelease));
                cmd.Parameters.AddWithValue("@PanelAmountRelease", Convert.ToDecimal(RCM.PanelAmountRelease == null ? "0" : RCM.PanelAmountRelease));
                cmd.Parameters.AddWithValue("@OtherAmountRelease", Convert.ToDecimal(RCM.OtherAmountRelease == null ? "0" : RCM.OtherAmountRelease));
                cmd.Parameters.AddWithValue("@EPFAmountRelease", Convert.ToDecimal(RCM.EPFAmountRelease == null ? "0" : RCM.EPFAmountRelease));
                cmd.Parameters.AddWithValue("@Remarks", RCM.Remarks == null ? "" : RCM.Remarks);
                
                object obj = cmd.ExecuteScalar();
                ModelState.Clear();
                TempData["message"] = "Added";
                return RedirectToAction("Create","DCRG", new { id = TempData["Id"].ToString() });
            }
            catch (Exception ex)
            {
                return RedirectToAction("Create", new { id = TempData["Id"].ToString() });
            }

            return View();
        }


    }
}
