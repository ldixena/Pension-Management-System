using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PensionCalculate.Models;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;


namespace PensionCalculate.Controllers
{
    public class ReviseddaController : Controller
    {
        //
        // GET: /NewAda/
        PensionNewSystemEntities PE = new PensionNewSystemEntities();
        string str = ConfigurationManager.ConnectionStrings["PensionConnection"].ConnectionString;               

        public ActionResult Create(int? id)
        {
            List<RevisedDAModel> _DAModel = new List<RevisedDAModel>();
            var DAList = (from List in PE.tblDaReviseds
                         orderby List.DateOfRate descending
                         select List).Take(10);

            foreach (var item in DAList)
            {
                RevisedDAModel LM = new RevisedDAModel();
                LM.DA = Convert.ToString(item.DaRate);
                LM.Date = Convert.ToDateTime(item.DateOfRate).ToString("dd/MM/yyyy");
                LM.DAID = Convert.ToInt32(item.DaId);
                _DAModel.Add(LM);
            }
            ViewData["DA"] = _DAModel;

            if (id != null && id > 0)
            {
                tblDaRevised OA = (from _DAITEm in PE.tblDaReviseds
                            where _DAITEm.DaId == id
                            select _DAITEm).FirstOrDefault();

                RevisedDAModel DM = new RevisedDAModel();
                DM.DA = Convert.ToString(OA.DaRate);
                DM.Date = Convert.ToDateTime(OA.DateOfRate).ToString("dd/MM/yyyy");
                DM.DAID = OA.DaId;
                return View(DM);
            }
            return View();           
        }

        [HttpPost]
        public ActionResult Create(RevisedDAModel DM)
        {
            SqlConnection con = new SqlConnection(str);
            DateTime _DADate = Convert.ToDateTime(DateTime.ParseExact(DM.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            try
            {

                if (DM.DAID > 0)
                {
                    tblDaRevised DA = (from _item in PE.tblDaReviseds
                                       where _item.DaId == DM.DAID
                                       select _item).FirstOrDefault();

                    DA.DaRate = Convert.ToInt32(DM.DA);
                    DA.DateOfRate = _DADate;
                    PE.SaveChanges();
                }
                else
                {
                    if (con.State == ConnectionState.Broken || con.State == ConnectionState.Closed)
                        con.Open();

                    SqlCommand cmd = new SqlCommand("AddNewRevisedDA", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = Int32.MaxValue;
                    cmd.Parameters.AddWithValue("@Da", DM.DA);
                    cmd.Parameters.AddWithValue("@dadate", _DADate);
                    object obj = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.ToString());
                con.Close();
                return View(DM);
            }
            finally
            {
                con.Close();
            }
            return RedirectPermanent("Create");            
        }

        public int DeleteDA(int? DAID)
        {
            Int32 DeleteStatus = 0;
            if (DAID > 0)
            {
                tblDaRevised DA = (from _item in PE.tblDaReviseds
                             where _item.DaId == DAID
                             select _item).FirstOrDefault();

                PE.DeleteObject(DA);
                PE.SaveChanges();
            }
            return DeleteStatus;
        }

       


    }
}
