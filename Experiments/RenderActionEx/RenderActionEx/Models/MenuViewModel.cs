using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static RenderActionEx.Models.EnumService;

namespace RenderActionEx.Models
{
    public class MenuViewModel
    {
        public CatalogType Type { get; set; }
        public string CatalogName { get; set; }
        public List<MenuItem> Item { get; set; }
        private static Dictionary<Role, MenuItem> RoleDictionary { get; set; }

        public string MenuIcon
        {
            get
            {
                if (Type == CatalogType.Setting)
                {
                    return "fa fa-cog fa-lg";
                }

                return "fa fa-list-alt";
            }
        }

        public MenuViewModel()
        {
            Item = new List<MenuItem>();
        }
    }
}