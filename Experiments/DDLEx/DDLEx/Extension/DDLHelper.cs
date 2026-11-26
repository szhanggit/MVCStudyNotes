using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DDLEx.Extension
{
    public class DDLHelper
    {
        public static List<SelectListItem> GetSelectListItemList(Dictionary<string, string> dataList, string selected_value = "", bool select = false)
        {
            List<SelectListItem> list = new List<SelectListItem>();
            if (select)
            {
                list.Add(new SelectListItem() { Text = "Select", Value = "", Selected = select });
                //This is how to set a selected item.
                //foreach (Enums.Language item in Enum.GetValues(typeof(Enums.Language)))
                //{
                //    selectList.Add(new SelectListItem() { Text = item.GetDescription(), Value = ((int)item).ToString(), Selected = (item == lan) });
                //}
            }
            list = list.Union(dataList.Select(x => new SelectListItem()
            {
                Selected = x.Key.Equals(selected_value),
                Text = x.Value,
                Value = x.Key.ToString(),
            }).ToList()).ToList();
            return list;
        }
    }
}