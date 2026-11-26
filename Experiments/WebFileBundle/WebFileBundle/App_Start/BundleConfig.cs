using System.Web;
using System.Web.Optimization;

namespace WebFileBundle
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
                      "~/Scripts/bootstrap.js"));



            
            bundles.Add(new ScriptBundle("~/bundles/plugin/jquery").Include(
                        "~/Scripts/plugins/jQuery/jquery-{version}.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery/unobtrusive").Include(
                        "~/Scripts/jquery.validate.unobtrusive.min.js"));


            bundles.Add(new ScriptBundle("~/bundles/plugin/bootstrap").Include(
                        "~/Scripts/plugins/bootstrap/js/bootstrap.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/plugin/fastclick").Include(
                        "~/Scripts/plugins/fastclick/fastclick.js"));
            bundles.Add(new ScriptBundle("~/bundles/plugin/datepicker").Include(
                        "~/Scripts/plugins/datepicker/bootstrap-datepicker.js"));
            bundles.Add(new ScriptBundle("~/bundles/plugin/dist").Include(
                        "~/Scripts/plugins/dist/js/app.js"));
            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));
            bundles.Add(new ScriptBundle("~/bundles/plugin/iCheck").Include(
                "~/Scripts/plugins/iCheck/icheck.min.js"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));


            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            bundles.Add(new StyleBundle("~/Content/css/bootstrap").Include(
                      "~/Content/bootstrap/css/bootstrap.css"));
            bundles.Add(new StyleBundle("~/Content/css/font-awesome").Include(
                      "~/Content/font-awesome-4.7.0/css/font-awesome.min.css"));
            bundles.Add(new StyleBundle("~/Content/css/ionicons").Include(
                      "~/Content/ionicons-2.0.1/css/ionicons.min.css"));
            bundles.Add(new StyleBundle("~/Content/css/AdminLTE").Include(
                      "~/Content/dist/css/AdminLTE.min.css",
                      "~/Content/dist/css/skins/skin-blue.min.css"));
            bundles.Add(new StyleBundle("~/Content/css/plugin/datepicker")
                        .Include("~/Scripts/plugins/datepicker/datepicker3.css", new CssRewriteUrlTransform()));
            bundles.Add(new StyleBundle("~/Content/css/plugin/iCheck")
                        .Include("~/Scripts/plugins/iCheck/square/blue.css", new CssRewriteUrlTransform()));

            // Set EnableOptimizations to false for debugging.
            BundleTable.EnableOptimizations = true;

        }
    }
}
