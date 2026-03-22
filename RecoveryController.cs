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
    public class RecoveryController : Controller
    {
        //
        // GET: /Recovery/
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult FillPPONUMBER(string query = "")
        {
            try
            {
                var _PPONumber = (from c in PE.tbluserdetails
                                 where c.PPOID.Contains(query) || c.Name.Contains(query)
                                 orderby c.PPOID ascending
                              select new { 
                              c.PPOID,
                              c.Name

                              }).Take(10);

                return Json(new SelectList(_PPONumber.ToArray(), "PPOID", "Name"), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
            }
            return Json(null);
        }        
        public ActionResult Create(int? id)
        {         
            List<RecoveryModel> _RecoveryModel = new List<RecoveryModel>();
            var _list = from it in PE.tblRecoveries
                        where it.RecoveryStatus == 1
                        select it;

            foreach (var item in _list)
            {
                RecoveryModel RM = new RecoveryModel();
                RM.InstallmentType = Convert.ToString(item.InstallmentType);
                RM.InstallMentAmount = Convert.ToString(item.InstallmentAmount);
                RM.PPONumber = Convert.ToString(item.PPONumber);
                RM.RecoveryAmount = Convert.ToString(item.RecoveryAmount);
                RM.Recoverydate = Convert.ToDateTime(item.RecoveryDate).ToString("dd/MM/yyyy");
                RM.RecoveryID = item.RecoveryID;
                _RecoveryModel.Add(RM);
            }
            ViewData["Recovery"] = _RecoveryModel;
            if (id != null && id > 0)
            {
                var Recoveritem = from _LTCITEm in PE.tblRecoveries
                         from rt in PE.tbluserdetails.Where(x => x.PPOID == _LTCITEm.PPONumber).DefaultIfEmpty()
                         where _LTCITEm.RecoveryID == id
                         select new
                         {
                             _LTCITEm.BalanceAmount,
                             _LTCITEm.CreatedDate,
                             _LTCITEm.InstallmentAmount,
                             _LTCITEm.InstallmentType,
                             _LTCITEm.PPONumber,
                             _LTCITEm.RecoveryAmount,
                             _LTCITEm.RecoveryDate,
                             _LTCITEm.RecoveryID,
                             _LTCITEm.RecoveryStatus,
                             _LTCITEm.Remarks,
                             _LTCITEm.RecoveryType,
                             _LTCITEm.lastMonthRecovery,
                             _LTCITEm.RecoveryMode,
                             _LTCITEm.CustomisedRecovery,
                             rt.Name
                         };
                RecoveryModel LM = new RecoveryModel();
                foreach (var OA in Recoveritem)
                {
                    LM.BalanceAmount = OA.BalanceAmount.ToString(); //Convert.ToDateTime(OA.FromDate).ToString("dd/MM/yyyy");
                    LM.InstallMentAmount = OA.InstallmentAmount.ToString();
                    LM.InstallmentType = OA.InstallmentType.ToString();
                    LM.PPONumber = Convert.ToString(OA.PPONumber);
                    LM.RecoveryAmount = Convert.ToString(OA.RecoveryAmount);
                    LM.Recoverydate = Convert.ToDateTime(OA.RecoveryDate).ToString("dd/MM/yyyy");
                    LM.RecoveryID = OA.RecoveryID;
                    ViewBag.PPONumber = Convert.ToString(OA.PPONumber) + " - " + Convert.ToString(OA.Name);
                    LM.RecoveryType = Convert.ToString(OA.RecoveryType.Value);
                    LM.CustomiseRegularRecovery = OA.CustomisedRecovery.ToString();
                    LM.LastMonthRecovery = OA.lastMonthRecovery.ToString();
                    LM.RecoveryMode = OA.RecoveryMode.ToString();
                    LM.RecoveryStatus = OA.RecoveryStatus.ToString();
                    LM.Remarks = OA.Remarks;
                    
                }
                return View(LM);
            }            
            return View();
        }

        [HttpPost]
        public ActionResult Create(RecoveryModel RM)
        {
            DateTime _RecoveryDate = Convert.ToDateTime(DateTime.ParseExact(RM.Recoverydate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            if (RM.RecoveryID > 0)
            {
                tblRecovery R = (from item in PE.tblRecoveries
                                 where item.RecoveryID == RM.RecoveryID
                                 select item
                                     ).FirstOrDefault();
                R.BalanceAmount = 0;
                R.CreatedDate = DateTime.Now;
                R.InstallmentAmount = Convert.ToDecimal(RM.InstallMentAmount);
                R.InstallmentType = Convert.ToInt32(RM.InstallmentType);
                R.PPONumber = RM.PPONumber;
                R.RecoveryAmount = Convert.ToDecimal(RM.RecoveryAmount);
                R.RecoveryDate = _RecoveryDate;
                R.RecoveryStatus = Convert.ToInt32(RM.RecoveryStatus);
                R.Remarks = RM.Remarks;
                R.CustomisedRecovery = Convert.ToDecimal(RM.CustomiseRegularRecovery);
                R.lastMonthRecovery = Convert.ToDecimal(RM.LastMonthRecovery);
                R.RecoveryMode = Convert.ToInt32(RM.RecoveryMode);
                R.RecoveryType = Convert.ToInt32(RM.RecoveryType);
                PE.SaveChanges();
            }
            else
            {
                String ppono = Convert.ToString(RM.PPONumber);
                tblRecovery rec = (from record in PE.tblRecoveries
                                   where record.PPONumber == ppono && record.RecoveryStatus == 1
                                   select record).FirstOrDefault();
                if (rec==null)
                {
                    tblRecovery R = new tblRecovery();
                    R.BalanceAmount = 0;
                    R.CreatedDate = DateTime.Now;
                    R.InstallmentAmount = Convert.ToDecimal(RM.InstallMentAmount);
                    R.InstallmentType = Convert.ToInt32(RM.InstallmentType);
                    R.PPONumber = ppono;
                    R.RecoveryAmount = Convert.ToDecimal(RM.RecoveryAmount);
                    R.RecoveryDate = _RecoveryDate;
                    R.RecoveryStatus = Convert.ToInt32(RM.RecoveryStatus);
                    R.Remarks = RM.Remarks;

                    R.CustomisedRecovery = Convert.ToDecimal(RM.CustomiseRegularRecovery);
                    R.lastMonthRecovery = Convert.ToDecimal(RM.LastMonthRecovery);
                    R.RecoveryType = Convert.ToInt32(RM.RecoveryType);
                    R.RecoveryMode = Convert.ToInt32(RM.RecoveryMode);

                    PE.AddTotblRecoveries(R);
                    PE.SaveChanges();
                }
                else
                {
                    ViewBag.Message = "This PPo already exist in Record please check your current recovery.";
                }
            }
            return RedirectPermanent("Create");
        }

        public int Delete(int? RecoveryID)
        {
            Int32 DeleteStatus = 0;
            if (RecoveryID > 0)
            {
                tblRecovery DA = (from _item in PE.tblRecoveries
                            where _item.RecoveryID == RecoveryID
                            select _item).FirstOrDefault();

                PE.DeleteObject(DA);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

        public ViewResult RecoveryReport()
        {
            return View();
        }

        [HttpPost]
        public ViewResult RecoveryReport(string Type, string PPO)
        {
            List<AllUserDetailWithBank> _AllUserDetailWithBank = new List<AllUserDetailWithBank>();

            SqlConnection con = new SqlConnection(str);
            if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand("GetRecoveryDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = Int32.MaxValue;
            cmd.Parameters.AddWithValue("@Type", Type);
            cmd.Parameters.AddWithValue("@PPONo", PPO);            
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AllUserDetailWithBank BM = new AllUserDetailWithBank();
                    BM.Bankname = ds.Tables[0].Rows[i]["PPONumber"].ToString();
                    BM.BankNameT = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    BM.BankPension = ds.Tables[0].Rows[i]["RecoveryAmount"].ToString();
                    BM.BankPPOID = ds.Tables[0].Rows[i]["InstallmentAmount"].ToString();                    
                    BM.FileNo = ds.Tables[0].Rows[i]["BalanceAmount"].ToString();
                    BM.DOB = Convert.ToDateTime(ds.Tables[0].Rows[i]["RecoveryDate"].ToString()).ToString("dd/MM/yyyy");
                    BM.DOR = Convert.ToDateTime(ds.Tables[0].Rows[i]["Recorvery_End_Date"].ToString()).ToString("dd/MM/yyyy");                    
                    BM.Name = ds.Tables[0].Rows[i]["No_Of_installment"].ToString();
                    BM.WifeName = ds.Tables[0].Rows[i]["RecoveryStatus"].ToString();
                    if(Type=="4")
                    BM.LTC = ds.Tables[0].Rows[i]["Paid_Month"].ToString();   // Paid Month


                    ViewBag.Type = "4";

                    _AllUserDetailWithBank.Add(BM);
                }
            }
            ViewData["AllUserDetailWithBank"] = _AllUserDetailWithBank;
            return View();
        }
    }
}
