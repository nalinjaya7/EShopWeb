using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Cryptography;
using System.Text;

namespace EShopWeb
{
    public static class EShopHtmlHelper
    {  
        public static IHtmlContent EShopCoreEncryptedActionButtonLink(this IHtmlHelper helper, string linkText, string actionName, string controllerName, object routeValues, object htmlAttributes)
        { 
            TagBuilder anchortag = new("a");

            TagBuilder imagetag = new("i");
            imagetag.Attributes["title"] = linkText;

            if (htmlAttributes != null)
            {
                RouteValueDictionary d = new(htmlAttributes);
                for (int i = 0; i < d.Keys.Count; i++)
                {
                    if (d.Keys.ElementAt(i) == "class")
                    {
                        anchortag.AddCssClass(d.Values.ElementAt(i).ToString());
                    } 
                }
            } 

            IHtmlContent htmlContent = HtmlHelperLinkExtensions.ActionLink(helper,linkText, actionName, controllerName, routeValues, htmlAttributes);
            string result = GetString(htmlContent);
            var content = new HtmlContentBuilder();
            content.AppendHtml(new HtmlString(result));
            return content;
        }
 
        public static String GetString(IHtmlContent content)
        {
            using var writer = new System.IO.StringWriter();
            content.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
            return System.Web.HttpUtility.HtmlDecode(writer.ToString());
        }
   
        public static IHtmlContent EnumToString<T>(this IHtmlHelper helper)
        {
           return helper.EnumToString<T>();
        }
 }
}