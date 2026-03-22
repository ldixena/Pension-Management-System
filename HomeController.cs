using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using Newtonsoft.Json;

namespace PensionCalculate.Controllers
{
    public class HomeController : Controller
    {
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        SqlConnection con = null;
        SqlCommand cmd = null;


        public void GetExpireLifeCertificate()
        {
            try
            {
                DataSet ds = new DataSet();
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("ChangeStatusOfPensionStop", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds != null)
                {
                    ViewBag.ExpireLifeCertificate = Convert.ToString(ds.Tables[0].Rows[0][0]);
                }
            }
            catch (Exception ex)
            { }
        }
        



        public void GetPensionType()
        {
            try
            {
                DataSet ds = new DataSet();
                con = new SqlConnection(str);
                if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                    con.Open();

                cmd = new SqlCommand("GetPensionProcessing", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Int32.MaxValue;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["PensionerType"].ToString() == "New Pensioner")                            
                                ViewBag.NewPensioner = Convert.ToString(ds.Tables[0].Rows[i]["Records"]);  
                          
                            if (ds.Tables[0].Rows[i]["PensionerType"].ToString() == "Existing Pensioner")                            
                                ViewBag.Existing = Convert.ToString(ds.Tables[0].Rows[i]["Records"]);

                            if (ds.Tables[0].Rows[i]["PensionerType"].ToString() == "Life")
                                ViewBag.NoOfLifeCertificate = Convert.ToString(ds.Tables[0].Rows[i]["Records"]);
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            { }                       
        }

        public string UpdateRemarksbyPPO(string PPONo,string Remarks)
        {
            string ans = string.Empty;
            try
            {
                tblProcessingPPO po = (from item in PE.tblProcessingPPOes
                                       where item.PPONo == PPONo
                                       select item
                                         ).FirstOrDefault();
                po.RemarksAdmin = Remarks;
                po.IsPayment = 1;
                PE.SaveChanges();    
            }
            catch
            {

            }
            return ans;
        }
        public string GetExistPensionerDetail(int Type)
        {
            string ans = string.Empty;
            try
            {
                try
                {
                    DataSet ds = new DataSet();
                    con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    cmd = new SqlCommand("GetPensionProcessingDetail", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;
                    cmd.Parameters.AddWithValue("@Type", Type);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    List<PpoProcessingModal> _DocumentModel = new List<PpoProcessingModal>();
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                PpoProcessingModal DM = new PpoProcessingModal();
                                DM.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                                DM.PPONumber = Convert.ToString(ds.Tables[0].Rows[i]["PPONo"]);
                                DM.ReceivedDate = CommanFunction.CheckNullDate(Convert.ToDateTime(ds.Tables[0].Rows[i]["ReceivedDate"]));
                                DM.Remarks = Convert.ToString(ds.Tables[0].Rows[i]["Remarks"]);
                                DM.DiaryNo = Convert.ToString(ds.Tables[0].Rows[i]["DiaryNo"]);                                
                                _DocumentModel.Add(DM);
                            }
                        }
                    }
                    ans = JsonConvert.SerializeObject(_DocumentModel, Formatting.Indented);
                }
                catch (Exception ex)
                { }                                                                                                                                                  
            }
            catch
            {

            }
            return ans;
        }


        public string GetStopPensionerList()
        {
            string ans = string.Empty;
            try
            {
                try
                {
                    DataSet ds = new DataSet();
                    con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    cmd = new SqlCommand("GetPensionerStopListLifeCertificate", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;                    
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    List<PpoProcessingModal> _DocumentModel = new List<PpoProcessingModal>();
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                PpoProcessingModal DM = new PpoProcessingModal();
                                DM.Name = Convert.ToString(ds.Tables[0].Rows[i]["Name"]);
                                DM.PPONumber = Convert.ToString(ds.Tables[0].Rows[i]["PPOID"]);
                                DM.Remarks =Convert.ToString(ds.Tables[0].Rows[i]["MobileNo"]);                                
                                _DocumentModel.Add(DM);
                            }
                        }
                    }
                    ans = JsonConvert.SerializeObject(_DocumentModel, Formatting.Indented);
                }
                catch (Exception ex)
                { }
            }
            catch
            {

            }
            return ans;
        }

        public string ChecklifeCertificate(string PPONo)
        {
            string ans = "Not Received";
            try
            {
                try
                {
                    DataSet ds = new DataSet();
                    con = new SqlConnection(str);
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    cmd = new SqlCommand("GetLifeCertificateReceived", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;
                    cmd.Parameters.AddWithValue("@PPONO", PPONo);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);                    
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            ans = "Received";
                        }
                    }                    
                }
                catch (Exception ex)
                { }
            }
            catch
            {

            }
            return ans;
        }

        public ActionResult Index()
        {
            GetPensionType();
            GetExpireLifeCertificate();
            ViewBag.Message = "";
            DateTime D1 = DateTime.Now;
            DateTime D2 = DateTime.Now.AddMonths(4);
            int month = 0;

            if (D2.Year == D1.Year)
            {
                month = D2.Month - D1.Month;
            }
            else if (D2.Year > D1.Year)
            {
                month = D2.Month + (D2.Year - D1.Year) * 12 - D1.Month;
            }

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}
