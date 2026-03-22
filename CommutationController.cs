using PensionCalculate.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PensionCalculate.Controllers
{
    public class CommutationController : Controller
    {
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        SqlConnection con = null;
        SqlCommand cmd = null;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        //
        // GET: /Commutation/

        public ActionResult Create(int? id)
        {
            Session["Id"] = id;

            tbluserdetail ud = (from item in PE.tbluserdetails
                                where item.UserId == id
                                select item).FirstOrDefault();



            List<DCRGAmountS> _RecoveryModel = new List<DCRGAmountS>();
            var _list = from it in PE.tblDCRGAmounts
                        where it.CommutationAmount >0 && it.PPONumber == ud.PPOID
                        select it;

            foreach (var item in _list)
            {
                DCRGAmountS RM = new DCRGAmountS();
                RM.CommutationAmount = Convert.ToString(item.CommutationAmount);
                RM.BankName = Convert.ToString(item.BankName);                
                RM.AlreadyPaid = Convert.ToString(item.NetCommutation);
                RM.PaidDate = Convert.ToDateTime(item.PaidDate).ToString("dd/MM/yyyy");
                RM.Recovery = Convert.ToString(item.CommutationRecovery);
                RM.DCRGAmount = Convert.ToString(item.CommutationDiff);
                _RecoveryModel.Add(RM);
            }
            ViewData["commutationlist"] = _RecoveryModel;            

            RevisedCommutationModel UM = new RevisedCommutationModel();
            UM.PPONumber = ud.PPOID;
            UM.DOR = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.DOR));
            UM.DOV = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.VoluntaryRetirementdate));            
            UM.BasicPension= Convert.ToDecimal(ud.BasicPension);
            UM.DOB =CommanFunction.CheckNullDate(Convert.ToDateTime(ud.DOB));
            UM.CummatativePension = Convert.ToString(Math.Ceiling(ud.CumatationPension.Value));
            UM.CommutaionPension = Convert.ToString(ud.CommutationPensionMonthly.Value);
            UM.Residuary = Convert.ToString(ud.Residuary);
            UM.CommutationPensionCheckNo = ud.CommutationCheckNo;
            UM.CommutationPensionCheckDate = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.CommutationCheckDate));
            UM.DOCommutaion = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.CommutationStartDate));
            UM.RestorationDate = CommanFunction.CheckNullDate(Convert.ToDateTime(ud.DateOfRestoration));
            UM.RevisedCommutationRecovery = Convert.ToString(ud.CommutationRecovery);
            UM.NetCommutation = Convert.ToString(ud.NetCommutation);
            return View(UM);
        }

        [HttpPost]
        public ActionResult Create(RevisedCommutationModel RCM)
        {

            int ID = Convert.ToInt32(Session["Id"].ToString());
            try
            {
                DateTime _CommCheckDate = CommanFunction.ConvertStringToDate(RCM.CommutationPensionCheckDate);
                DateTime _RestorationDate = CommanFunction.ConvertStringToDate(RCM.RestorationDate);
                DateTime _DOComm = CommanFunction.ConvertStringToDate(RCM.DOCommutaion);

                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("SaveCommutationDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                cmd.Parameters.AddWithValue("@Id", RCM.CommutationRevisedId);
                cmd.Parameters.AddWithValue("@PPONumber", RCM.PPONumber);
                cmd.Parameters.AddWithValue("@CummutativePension", Convert.ToDecimal(RCM.CummatativePension == null ? "0" : RCM.CummatativePension));
                cmd.Parameters.AddWithValue("@Residuary", Convert.ToDecimal(RCM.Residuary == null ? "0" : RCM.Residuary));
                cmd.Parameters.AddWithValue("@CommutationPension", Convert.ToDecimal(RCM.CommutaionPension == null ? "0" : RCM.CommutaionPension));
                cmd.Parameters.AddWithValue("@CommChequeNo", RCM.CommutationPensionCheckNo == null ? "0" : RCM.CommutationPensionCheckNo);
                cmd.Parameters.AddWithValue("@ComChequeDate", _CommCheckDate);
                cmd.Parameters.AddWithValue("@CommutationDate", _DOComm);
                cmd.Parameters.AddWithValue("@RestorationDate", _RestorationDate);
                cmd.Parameters.AddWithValue("@RevisedCommutation", Convert.ToDecimal(RCM.RevisedComutation == null ? "0" : RCM.RevisedComutation));
                cmd.Parameters.AddWithValue("@RevisedRecovAmt", Convert.ToDecimal(RCM.RevisedCommutationRecovery == null ? "0" : RCM.RevisedCommutationRecovery));
                cmd.Parameters.AddWithValue("@FinalCommutationAmt", Convert.ToDecimal(RCM.FinalCommutation == null ? "0" : RCM.FinalCommutation));
                cmd.Parameters.AddWithValue("@Remarks", RCM.Remarks == null ? "0" : RCM.Remarks);
                cmd.Parameters.AddWithValue("@CommutationDifference", Convert.ToDecimal(RCM.CommutationDiff == null ? "0" : RCM.CommutationDiff));
                cmd.Parameters.AddWithValue("@RevisedResiduary", Convert.ToDecimal(RCM.ResiduaryRevised == null ? "0" : RCM.ResiduaryRevised));
                cmd.Parameters.AddWithValue("@MonthlyCommutation", Convert.ToDecimal(RCM.MonthlyCommutation == null ? "0" : RCM.MonthlyCommutation));
                object obj = cmd.ExecuteScalar();
                ModelState.Clear();
                TempData["message"] = "Added";

                

                return RedirectToAction("Create", new { id = ID }); ;

            }
            catch (Exception ex)
            {
                return RedirectToAction("Create", new { id = ID }); ;
            }

            return RedirectToAction("Create", new { id = ID }); ;
        }

    }
}
