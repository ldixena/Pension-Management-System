using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using PensionCalculate.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace PensionCalculate.Repository
{
    public class PayScaleRepository
    {
        private SqlConnection con;
        //To Handle connection related activities
        private void connection()
        {
            string constr = ConfigurationManager.ConnectionStrings["PensionConnection"].ToString();
            con = new SqlConnection(constr);
        }

        //To view employee details with generic list 
        public List<tblPayscale> GetAllPayScale(string ppo)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("GetAllPayScale", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PPO", ppo);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            categoryList = (from DataRow dr in dt.Rows
                            select new tblPayscale()
                            {                                
                                PayScale = Convert.ToString(dr["PayScale"]),
                                NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
                                NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"])
                            }).ToList();
            return categoryList;
        }

        public List<CertificateModel> GetAllStopLifeCertificate()
        {
            connection();
            List<CertificateModel> _Certificate = new List<CertificateModel>();
            SqlCommand com = new SqlCommand("Select * from tblPensionStop where isnull(Status,0)=1", con);
            com.CommandType = CommandType.Text;            
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            _Certificate = (from DataRow dr in dt.Rows
                            select new CertificateModel()
                            {
                                PPONumber = Convert.ToString(dr["PPOID"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ToDate = Convert.ToDateTime(dr["StartDate"]).ToString("dd/MM/yyyy"),
                                EndDate = Convert.ToDateTime(dr["EndDate"]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dr["EndDate"]).ToString("dd/MM/yyyy"),
                                Status = Convert.ToInt32(dr["Status"]),
                                PensionID = Convert.ToInt32(dr["pensionStopId"]),
                            }).ToList();
            return _Certificate;
        }

        public List<tblPayscale> GetAveragePayScale( string PayScale,string ppo)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("GetAveragePayScale", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PPO", ppo);
            com.Parameters.AddWithValue("@PayScale", PayScale);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            categoryList = (from DataRow dr in dt.Rows
                            select new tblPayscale()
                            {
                                //PayScale = Convert.ToString(dr["PayScale"]),
                                NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
                                NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"]),
                                LastPay = Convert.ToDecimal(dr["NextSessionValue3"]),
                                PayScale = Convert.ToString(dr["NextSessionValue4"])
                            }).ToList();
            return categoryList;
        }

        //To view employee details with generic list 
        public List<tblPayscale> GetPayScale(string PayScale, string ppo)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("GetPayScale", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PPO", ppo);
            com.Parameters.AddWithValue("@PayScale", PayScale);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            categoryList = (from DataRow dr in dt.Rows
                            select new tblPayscale()
                            {
                                LastPay = Convert.ToDecimal(dr["lastPay"]),
                                PayScale = Convert.ToString(dr["PayScale"]),
                                NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
                                NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"])
                            }).ToList();
            return categoryList;
        }

        //To view employee details with generic list 
        public List<tblPayscale> GetFamilyPayScale(string PayScale, string ppo)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("GetFamilyPayScale", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PPO", ppo);
            com.Parameters.AddWithValue("@PayScale", PayScale);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            categoryList = (from DataRow dr in dt.Rows
                            select new tblPayscale()
                            {
                                LastPay = Convert.ToDecimal(dr["lastPay"]),
                                PayScale = Convert.ToString(dr["PayScale"]),
                                NextSessionValue = Convert.ToDecimal(dr["NextSessionValue"]),
                                NextSessionValue2 = Convert.ToDecimal(dr["NextSessionValue2"])
                            }).ToList();
            return categoryList;
        }

        public string UpdatePayScale(string ppo,string payScale)
        {
            connection();            
            SqlCommand com = new SqlCommand("update tblUserDetail set PayScale='" + payScale + "' where PPOID='" + ppo + "'", con);
            com.CommandType = CommandType.Text;            
            
            con.Open();
            int result= com.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                return "Record UPdate Successfully.";
            }
            else
            {
                return "Error";
            }                        
        }

        public decimal GetACPLFPL(decimal CalculateAmt, string ppo)
        {
            connection();
            List<tblPayscale> categoryList = new List<tblPayscale>();
            SqlCommand com = new SqlCommand("dbo.GetACPLFPL", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@PPO", ppo);
            com.Parameters.AddWithValue("@Amount", CalculateAmt);
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            //Bind EmpModel generic list using LINQ 
            
            return Convert.ToDecimal(dt.Rows[0][0].ToString());
        }

        
    }
}