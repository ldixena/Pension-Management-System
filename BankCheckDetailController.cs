using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Globalization;
using System.Configuration;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;

namespace PensionCalculate.Controllers
{
    public class BankCheckDetailController : Controller
    {
        //
        // GET: /BankCheckDetail/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Create(int? id)
        {
            List<BankCheckModel> _Bankcheck = new List<BankCheckModel>();
            var _BankCheckDetail = from List in PE.tblBankCheckDetails                          
                          select List;

            foreach (var item in _BankCheckDetail)
            {
                string BankName=String.Empty;
                BankCheckModel LM = new BankCheckModel();
                LM.BankCheckID = item.BankCheckID;
                switch (item.BankName.ToString())
                { 
                    case "1":
                        BankName = "SBI";
                        break;
                    case "2":
                        BankName = "SBP";
                        break;
                case "3":
                    BankName = "PNB";
                        break;
                    default:
                    BankName = "DIVISION";
                        break;

                }
                
                LM.BankName = BankName;
                LM.CheckAmount = item.CheckAmount.ToString();
                LM.ChequeDate = Convert.ToDateTime(item.CheckDate).ToString("dd/MM/yyyy");
                LM.ChequeNo = item.CheckNo;
                LM.PensionRollDate = Convert.ToDateTime(item.PRD).ToString("dd/MM/yyyy");

                _Bankcheck.Add(LM);
            }
            ViewData["BankCheckDetail"] = _Bankcheck;

            if (id != null && id > 0)
            {
                tblBankCheckDetail BCM = (from _BankCheck in PE.tblBankCheckDetails
                             where _BankCheck.BankCheckID == id
                             select _BankCheck).FirstOrDefault();

                String bankDebitDate = string.Empty;
                BankCheckModel LC = new BankCheckModel();
                LC.BankCheckID = BCM.BankCheckID;
                LC.BankName = BCM.BankName.ToString();
                LC.CheckAmount = BCM.CheckAmount.ToString(); ;
                LC.ChequeDate = Convert.ToDateTime(BCM.CheckDate).ToString("dd/MM/yyyy");
                LC.ChequeNo = BCM.CheckNo.ToString();
                if (Convert.ToDateTime(BCM.DebitDate).ToString("dd/MM/yyyy") != "01/01/1900")                
                    bankDebitDate = Convert.ToDateTime(BCM.DebitDate).ToString("dd/MM/yyyy");
                
                LC.BankDebitDate = bankDebitDate;
                LC.TotalAmount = Convert.ToString(BCM.TotalAmount);
                LC.NetPension = Convert.ToString(BCM.NetPension);
                LC.DCRGAmount = Convert.ToString(BCM.DCRGAmount);
                LC.CommutationAmount = Convert.ToString(BCM.CommutationAmount);
                LC.DCRGDate = Convert.ToString(BCM.DCRGDate);
                LC.PensionRollDate = Convert.ToDateTime(BCM.PRD).ToString("dd/MM/yyyy");

                

                LC.Remarks = BCM.Remarks;                
                return View(LC);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(BankCheckModel BCM)
        {            
            DateTime _BankDebitDate = Convert.ToDateTime(DateTime.ParseExact(BCM.BankDebitDate == null || BCM.BankDebitDate == "" || BCM.BankDebitDate == "01/01/0001" ? "01/01/1900" : BCM.BankDebitDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _PensionRollDate = Convert.ToDateTime(DateTime.ParseExact(BCM.PensionRollDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _ChequeDate = Convert.ToDateTime(DateTime.ParseExact(BCM.ChequeDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            DateTime _DCRGDate = Convert.ToDateTime(DateTime.ParseExact(BCM.DCRGDate == null || BCM.DCRGDate == "" || BCM.DCRGDate == "01/01/0001" ? "01/01/1900" : BCM.DCRGDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            if (BCM.BankCheckID > 0)
            {
                tblBankCheckDetail LC = (from _item in PE.tblBankCheckDetails
                             where _item.BankCheckID == BCM.BankCheckID
                             select _item).FirstOrDefault();

                LC.BankName = Convert.ToInt32(BCM.BankName);
                LC.CheckAmount = Convert.ToDecimal(BCM.CheckAmount);
                LC.CheckDate = _ChequeDate;
                LC.CheckNo = BCM.ChequeNo;
                LC.DebitDate = _BankDebitDate;
                LC.PRD = _PensionRollDate;
                LC.Remarks = BCM.Remarks;
                LC.DCRGDate = _DCRGDate;
                LC.NetPension = BCM.NetPension == null ? 0 : Convert.ToDecimal(BCM.NetPension);
                LC.DCRGAmount = BCM.DCRGAmount == null ? 0 : Convert.ToDecimal(BCM.DCRGAmount);
                LC.CommutationAmount = BCM.CommutationAmount == null ? 0 : Convert.ToDecimal(BCM.CommutationAmount);
                LC.TotalAmount = BCM.TotalAmount == null ? 0 : Convert.ToDecimal(BCM.TotalAmount);
                PE.SaveChanges();

            }
            else
            {

                tblBankCheckDetail LC = new tblBankCheckDetail();
                LC.BankName = Convert.ToInt32(BCM.BankName);
                LC.CheckAmount = Convert.ToDecimal(BCM.CheckAmount);
                LC.CheckDate = _ChequeDate;
                LC.CheckNo = BCM.ChequeNo;
                LC.DebitDate = _BankDebitDate;
                LC.PRD = _PensionRollDate;
                LC.Remarks = BCM.Remarks;
                LC.CreatedDate = DateTime.Today;
                LC.createdby = User.Identity.Name;
                LC.DCRGDate = _DCRGDate;
                LC.NetPension = BCM.NetPension == null ? 0 : Convert.ToDecimal(BCM.NetPension);
                LC.DCRGAmount = BCM.DCRGAmount == null ? 0 : Convert.ToDecimal(BCM.DCRGAmount);
                LC.CommutationAmount = BCM.CommutationAmount == null ? 0 : Convert.ToDecimal(BCM.CommutationAmount);
                LC.TotalAmount = BCM.TotalAmount==null?0: Convert.ToDecimal(BCM.TotalAmount);

                PE.AddTotblBankCheckDetails(LC);
                PE.SaveChanges();
            }
            return RedirectPermanent("Create");
        }

        public int Delete(int? ID)
        {
            Int32 DeleteStatus = 0;
            if (ID > 0)
            {
                tblBankCheckDetail LC = (from _item in PE.tblBankCheckDetails
                             where _item.BankCheckID == ID
                             select _item).FirstOrDefault();

                PE.DeleteObject(LC);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

        public String CalculateNetPension(string NetPensionDate, string BankName,string Type)
        {       
            string Amount="0";
            if (!string.IsNullOrEmpty(NetPensionDate) && !string.IsNullOrEmpty(BankName))
            {
                DateTime _date = Convert.ToDateTime(DateTime.ParseExact(NetPensionDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
                if (Type == "1")
                {

                    decimal? amount = (from item in PE.tblPensionRoles
                                       where item.CreatedDate.Value.Day == _date.Day && item.CreatedDate.Value.Month == _date.Month && item.CreatedDate.Value.Year == _date.Year
                                       && item.BankName == BankName
                                       select item).Sum(x => x.TotalAmount);

                    Amount = amount==null?"0": amount.ToString();

                }
                else
                {

                    decimal? amount = (from item in PE.tblDCRGAmounts
                                       where item.PaidDate.Value.Day == _date.Day && item.PaidDate.Value.Month == _date.Month && item.PaidDate.Value.Year == _date.Year
                                       && item.BankName==BankName
                                       select item).Sum(x => x.NetAmountDcrg);

                    decimal? comm_amount = (from item in PE.tblDCRGAmounts
                                            where item.PaidDate.Value.Day == _date.Day && item.PaidDate.Value.Month == _date.Month && item.PaidDate.Value.Year == _date.Year
                                       && item.BankName == BankName
                                            select item).Sum(x => x.CommutationAmount);
                    Amount = Convert.ToString(amount == null ? 0 : amount) + "-" + Convert.ToString(comm_amount==null?0:comm_amount);
                }
            }
            return Amount;
        }        

    }
}
