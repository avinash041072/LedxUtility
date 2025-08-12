using System.Web;
using System.Web.Optimization;

namespace LedxApp
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            #region Page level bundles
            bundles.Add(new ScriptBundle("~/bundles/UTM/UTMList").Include("~/Scripts/PageScripts/UTM/UTMList.js"));
            bundles.Add(new ScriptBundle("~/bundles/Events/Quiz").Include("~/Scripts/PageScripts/Events/Quiz.js"));
            bundles.Add(new ScriptBundle("~/bundles/Events/Feedback").Include("~/Scripts/PageScripts/Events/Feedback.js"));
            bundles.Add(new ScriptBundle("~/bundles/Events/EventSummary").Include("~/Scripts/PageScripts/Events/EventSummary.js"));
            bundles.Add(new ScriptBundle("~/bundles/ProcessPartner/PartnerList").Include("~/Scripts/PageScripts/ProcessPartner/PartnerList.js"));
            bundles.Add(new ScriptBundle("~/bundles/MailModo/MailModoList").Include("~/Scripts/PageScripts/MailModo/MailModoList.js"));
            bundles.Add(new ScriptBundle("~/bundles/RegUser/RegUserList").Include("~/Scripts/PageScripts/RegUser/RegUserList.js"));
            bundles.Add(new ScriptBundle("~/bundles/TataTele/TataTeleList").Include("~/Scripts/PageScripts/TataTele/TataTeleList.js"));
            bundles.Add(new ScriptBundle("~/bundles/TataTele/TataOutboundList").Include("~/Scripts/PageScripts/TataTele/TataOutboundList.js"));
            #endregion

            bundles.Add(new ScriptBundle("~/bundles/LayoutJs").Include(
            //"~/Scripts/bootstrap-select.min.js",
            "~/Scripts/jquery-{version}.js",
            "~/Scripts/jquery.validate*",
            "~/Scripts/bootstrap.js", "~/Scripts/respond.js",
             "~/Scripts/modernizr-*",
             "~/Scripts/PageScripts/Common.js", //"~/Scripts/plugins.js", "~/Scripts/site.js", 
             "~/Scripts/jquery.colorbox-min.js",
             "~/Scripts/datatables.min.js",
             "~/Scripts/MicrosoftAjax.js", "~/Scripts/MicrosoftMvcAjax.js", "~/Scripts/jquery.unobtrusive-ajax.min.js",
             "~/Scripts/jquery-confirm.js",
                //

                "~/Scripts/moment.min.js",
                "~/Scripts/daterangepicker.js",
                "~/Scripts/bootstrap-toggle.min.js",
                "~/Scripts/jquery-confirm.min.js",
                "~/Scripts/bootstrap-select.min.js"
             //"~/Scripts/bootstrap-datepicker.js"
             //              

             ));

            BundleTable.EnableOptimizations = true;
        }
    }
}
