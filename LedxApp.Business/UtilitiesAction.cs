using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace LedxApp.Business
{
    public class UtilitiesAction : AbstractAction
    {

        public List<string> FiiListFromCsv(string filepath)
        {
            #region business logic

            List<string> listcsv = new List<string>();

            try
            {

                StreamReader reader = null;
                if (System.IO.File.Exists(filepath))
                {
                    reader = new StreamReader(System.IO.File.OpenRead(filepath));

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        foreach (var item in values)
                        {
                            listcsv.Add(item);
                        }

                    }
                }


            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }

            return listcsv;
            #endregion
        }


        //public void SaveAndDownloadCsv<T>(List<T> reportData)
        //{

        //    System.Web.HttpResponse response = System.Web.HttpContext.Current.Response;
        //    try
        //    {

        //        string path = Server.MapPath("~/Uploads/CompareDataSampleFileNew1");
        //        path = path + DateTime.Now.ToString("MMddyyyyHHmm") + ".csv";

        //        System.IO.File.WriteAllLines(path, reportData.Select(x => string.Join(",", x)));



        //        WebClient req = new WebClient();

        //        response.Clear();
        //        response.ClearContent();
        //        response.ClearHeaders();
        //        response.Buffer = true;
        //        response.AddHeader("Content-Disposition", "attachment; filename=" + "UtmCompareData.csv" + ";");
        //        response.AddHeader("Content-Type", "application/octet-stream");
        //        byte[] data = req.DownloadData(path);
        //        response.BinaryWrite(data);
        //        response.Flush();
        //        response.End();

        //    }
        //    catch (Exception ex)
        //    {
        //        response.Flush();
        //        response.End();
        //    }

        //}

    }
}
