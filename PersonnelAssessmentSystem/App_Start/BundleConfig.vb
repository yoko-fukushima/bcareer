Imports System.Web.Optimization

Public Module BundleConfig
    ' バンドルの詳細については、http://go.microsoft.com/fwlink/?LinkId=301862 を参照してください
    Public Sub RegisterBundles(ByVal bundles As BundleCollection)

        bundles.Add(New ScriptBundle("~/bundles/jquery").Include(
                    "~/Scripts/jquery-{version}.js",
                    "~/Scripts/jquery-ui-{version}.js",
                    "~/Scripts/jquery-ui-i18n.js"))

        bundles.Add(New ScriptBundle("~/bundles/jqueryval").Include(
                    "~/Scripts/jquery.validate*",
                    "~/Scripts/util/validation.js"))

        ' 開発と学習には、Modernizr の開発バージョンを使用します。次に、実稼働の準備が
        ' できたら、http://modernizr.com にあるビルド ツールを使用して、必要なテストのみを選択します。
        bundles.Add(New ScriptBundle("~/bundles/modernizr").Include(
                    "~/Scripts/modernizr-*"))

        bundles.Add(New ScriptBundle("~/bundles/bootstrap").Include(
                  "~/Scripts/bootstrap.js",
                  "~/Scripts/respond.js"))

        bundles.Add(New ScriptBundle("~/bundles/common").Include(
                  "~/Scripts/util/api.js",
                  "~/Scripts/util/converter.js",
                  "~/Scripts/util/modal.js",
                  "~/Scripts/util/calc.js",
                  "~/Scripts/util/button.js",
                  "~/Scripts/util/submit.js",
                  "~/Scripts/util/datepicker.js",
                  "~/Scripts/util/new.js",
                  "~/Scripts/util/autoFadeoutAlert.js",
                  "~/Scripts/util/common.js"))

        bundles.Add(New StyleBundle("~/Content/css/administrator").Include(
                  "~/Content/themes/base/jquery-ui.css",
                  "~/Content/administrator/style.css"))

        bundles.Add(New StyleBundle("~/Content/css/employee").Include(
                  "~/Content/themes/base/jquery-ui.css",
                  "~/Content/employee/style.css"))
    End Sub
End Module

