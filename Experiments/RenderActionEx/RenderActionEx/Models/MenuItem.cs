using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static RenderActionEx.Models.EnumService;

namespace RenderActionEx.Models
{
    public class MenuItem
    {
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string DisplayNameKey { get; set; }
        public string DisplayName { get; set; }

        public static CatalogType GetCatalogTypeByRole(Role role)
        {
            CatalogType catalogType = CatalogType.Report;
            switch (role)
            {
                case Role.VoucherRedeem:
                case Role.VoucherReverseRedeem:
                case Role.VoucherQuery:
                    catalogType = CatalogType.Voucher;
                    break;
                case Role.IssuedReport:
                case Role.CirculateReport:
                case Role.RedeemReport:
                case Role.StarbucksByShopSettleReport:
                case Role.StarbucksBuyoutSettleReport:
                case Role.StarbucksBuyoutExpireSettleReport:
                case Role.StarbucksPayAsUsedSettleReport:
                case Role.RedeemInMonthReport:
                    break;
                case Role.ValidationPassword:
                    catalogType = CatalogType.Setting;
                    break;
                default:
                    break;
            }
            return catalogType;
        }

        public static string GetCatalogNameByRole(Role role)
        {
            string catalogName = "VoucherReports";
            switch (role)
            {
                case Role.VoucherRedeem:
                case Role.VoucherReverseRedeem:
                case Role.VoucherQuery:
                    catalogName = "VoucherAction";
                    break;
                case Role.IssuedReport:
                case Role.CirculateReport:
                case Role.RedeemReport:
                case Role.StarbucksByShopSettleReport:
                case Role.StarbucksBuyoutSettleReport:
                case Role.StarbucksBuyoutExpireSettleReport:
                case Role.StarbucksPayAsUsedSettleReport:
                case Role.RedeemInMonthReport:
                    break;
                case Role.ValidationPassword:
                    catalogName = "Settings";
                    break;
                default:
                    break;
            }
            return catalogName;
        }

        public static MenuItem GetMenuItemByRole(Role role)
        {
            if (RoleDictionary.ContainsKey(role))
            {
                return RoleDictionary[role];
            }

            return null;
        }

        private static Dictionary<Role, MenuItem> RoleDictionary { get; set; }

        public static void Reset()
        {
            RoleDictionary = new Dictionary<Role, MenuItem>(12);

            RoleDictionary.Add(Role.VoucherRedeem, new MenuItem()
            {
                ActionName = "Redeem",
                ControllerName = "Transation",
                DisplayNameKey = "VoucherRedeem",
                DisplayName = "VoucherRedeem",
            });

            RoleDictionary.Add(Role.VoucherReverseRedeem, new MenuItem()
            {
                ActionName = "ReverseRedeem",
                ControllerName = "Transation",
                DisplayNameKey = "ReverseRedeem",
                DisplayName = "ReverseRedeem",
            });

            RoleDictionary.Add(Role.VoucherQuery, new MenuItem()
            {
                ActionName = "Query",
                ControllerName = "Transation",
                DisplayNameKey = "CheckStatus",
                DisplayName = "CheckStatus",
            });

            RoleDictionary.Add(Role.IssuedReport, new MenuItem()
            {
                ActionName = "Issue",
                ControllerName = "Report",
                DisplayName = "發行紀錄",
            });

            RoleDictionary.Add(Role.CirculateReport, new MenuItem()
            {
                ActionName = "CirculateReport",
                ControllerName = "Report",
                DisplayName = "流通在外",
            });

            RoleDictionary.Add(Role.RedeemReport, new MenuItem()
            {
                ActionName = "RedeemReport",
                ControllerName = "Report",
                DisplayNameKey = "QueryTranHistory",
                DisplayName = "QueryTranHistory",
            });

            RoleDictionary.Add(Role.StarbucksByShopSettleReport, new MenuItem()
            {
                ActionName = "StarbucksByShopSettleReport",
                ControllerName = "Report",
                DisplayName = "門市日結統計表",
            });

            RoleDictionary.Add(Role.StarbucksBuyoutSettleReport, new MenuItem()
            {
                ActionName = "StarbucksBuyoutSettleReport",
                ControllerName = "Report",
                DisplayName = "買斷總表",
            });

            RoleDictionary.Add(Role.StarbucksPayAsUsedSettleReport, new MenuItem()
            {
                ActionName = "StarbucksPayAsUsedSettleReport",
                ControllerName = "Report",
                DisplayName = "實支實付總表",
            });

            RoleDictionary.Add(Role.StarbucksBuyoutExpireSettleReport, new MenuItem()
            {
                ActionName = "StarbucksBuyoutExpireSettleReport",
                ControllerName = "Report",
                DisplayName = "買斷到期總表",
            });

            RoleDictionary.Add(Role.RedeemInMonthReport, new MenuItem()
            {
                ActionName = "RedeemInMonthReport",
                ControllerName = "Report",
                DisplayNameKey = "QueryMonthTranHistory",
                DisplayName = "QueryMonthTranHistory"
            });

            RoleDictionary.Add(Role.ValidationPassword, new MenuItem()
            {
                ActionName = "ValidationPassword",
                ControllerName = "Setting",
                DisplayNameKey = "CSVP",
                DisplayName = "CSVP"
            });
        }
    }
}