using DailySupport.MVC.Web.Models.Models.Abstract;
using e = DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Data;
using DailySupport.MVC.Web.Infrastructure;
using System.Web.Mvc;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Class;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class CQProjectCodeView : ICQProjectCodeView
    {
        private IDictionaryRepository dictionaryRepository;
        private IBusinessModelReposiotry businessModelReposiotry;
        private IDatabaseProvider databaseProvider;
        List<BusinessModelItem> _businessModelList;
        List<e.Dictionary> _businessTypeList;

        public CQProjectCodeView(
            IDictionaryRepository dictionaryRepository,
            IDatabaseProvider databaseProvider,
            IBusinessModelReposiotry businessModelReposiotry)
        {
            this.dictionaryRepository = dictionaryRepository;
            this.databaseProvider = databaseProvider;
            this.businessModelReposiotry = businessModelReposiotry;
            _businessModelList = new List<BusinessModelItem>();
            _businessTypeList = new List<e.Dictionary>();
        }

        public int SelectedBusinessUnitId { get; set; }
        public int SelectedMenuId { get; set; }
        public int UpdateStatus { get; set; }
        public SelectList BusinessModelList { get; set; }
        public SelectList BusinessTypeList { get; set; }
        public IEnumerable<ClientQuotation> CQList { get; set; }
        public void InitData(int selectedBUId)
        {
            databaseProvider.SetDatabaseConnection(businessModelReposiotry.Context, selectedBUId, ConstantValueService.MOVE);
            _businessModelList = businessModelReposiotry.GetBusinessModelItems();
            this.BusinessModelList = ToBusinessModelSelectList(_businessModelList);
            databaseProvider.SetDatabaseConnection(dictionaryRepository.Context, selectedBUId, ConstantValueService.MOVE);
            _businessTypeList = dictionaryRepository.GetDictionary(ConstantValueService.BusinessType);
            this.BusinessTypeList = ToDictionarySelectList(_businessTypeList);
        }

        private SelectList ToBusinessModelSelectList(List<BusinessModelItem> buList)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (BusinessModelItem item in buList)
            {
                list.Add(new SelectListItem()
                {
                    Text = item.DisplayName,
                    Value = item.BusinessModelId.ToString(),
                    Selected = false
                });
            }

            return new SelectList(list, "Value", "Text");
        }

        private List<SelectListItem> ToBusinessModelSelectListItems(List<BusinessModelItem> buList)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (BusinessModelItem item in buList)
            {
                list.Add(new SelectListItem()
                {
                    Text = item.DisplayName,
                    Value = item.BusinessModelId.ToString(),
                    Selected = false
                });
            }

            return list;
        }

        private SelectList ToDictionarySelectList(List<e.Dictionary> dicList)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            foreach (e.Dictionary item in dicList)
            {
                list.Add(new SelectListItem()
                {
                    Text = item.DisplayName,
                    Value = item.Id.ToString(),
                    Selected = false
                });
            }

            return new SelectList(list, "Value", "Text");
        }
    }
}