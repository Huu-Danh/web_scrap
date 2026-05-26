using System.Web;
using System.Web.Mvc;

namespace Scrap_purchasing_distribution
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
