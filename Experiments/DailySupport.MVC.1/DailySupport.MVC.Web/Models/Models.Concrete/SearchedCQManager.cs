using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using DailySupport.MVC.Web.Infrastructure;
using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class SearchedCQManager : ISearchedCQManager
    {
        private string[] _clientQuotationNumberArray;
        private string[] stringSeparators = new string[] { "\r\n" };
        private IClientQuotationRepository clientQuotationRepository;
        private IStringHelper stringHelper;
        private IDatabaseProvider databaseProvider;
        private List<ClientQuotation> _cqList;
        private ICQSearchingConditionView cQSearchingConditionView;
        private IUnitOfWork _unitOfWork;

        public SearchedCQManager(
            IClientQuotationRepository clientQuotationRepository,
            IStringHelper stringHelper,
            IDatabaseProvider databaseProvider,
            ICQSearchingConditionView cQSearchingConditionView
            //,
            //IUnitOfWork _unitOfWork
            )
        {
            this.clientQuotationRepository = clientQuotationRepository;
            this.stringHelper = stringHelper;
            this.databaseProvider = databaseProvider;
            this.cQSearchingConditionView = cQSearchingConditionView;
            //this._unitOfWork = _unitOfWork;
            _cqList = new List<ClientQuotation>();
        }

        public List<ClientQuotation> GetSearchResult(ICQSearchingConditionView SearchCondition)
        {
            bool HasSearchValue = false;
            int SelectedBusinessUnitId = SearchCondition.SelectedBusinessUnitId;
            Expression<Func<ClientQuotation, bool>> condition = o => true;

            if (stringHelper.IsNotEmpty(SearchCondition.QuotationNumber))
            {
                HasSearchValue = true;
                _clientQuotationNumberArray = SearchCondition.QuotationNumber.Split(stringSeparators, StringSplitOptions.None);
                condition = condition.AndPredicate(cq => _clientQuotationNumberArray.Contains(cq.QuotationNumber.Trim()));
            }

            if (stringHelper.IsNotEmpty(SearchCondition.ProjectName))
            {
                HasSearchValue = true;
                condition = condition.AndPredicate(cq => cq.ProjectName == SearchCondition.ProjectName.Trim());
            }

            if (SearchCondition.SelectedBusinessModelId.HasValue)
            {
                HasSearchValue = true;
                condition = condition.AndPredicate(cq => cq.BusinessModelId == SearchCondition.SelectedBusinessModelId.Value);
            }

            if (SearchCondition.SelectedBusinessTypeId.HasValue)
            {
                HasSearchValue = true;
                condition = condition.AndPredicate(cq => cq.BusinessTypeId == SearchCondition.SelectedBusinessTypeId.Value);
            }

            if (HasSearchValue)
            {
                databaseProvider.SetDatabaseConnection(clientQuotationRepository.Context, SelectedBusinessUnitId, ConstantValueService.MOVE);
                _cqList = clientQuotationRepository.GetClientQuotation(condition);
            }

            return _cqList;
        }

        public bool UpdateCQList(List<string> cqList, IEnumerable<ClientQuotation> editedCQList, int SelectedBusinessUnitId)
        {
            bool resultFlag = false;
            List<ClientQuotation> _OriginalList = new List<ClientQuotation>();
            Expression<Func<ClientQuotation, bool>> condition = o => true;

            //_unitOfWork.StartTransaction();
            try
            {
                condition = condition.AndPredicate(cq => cqList.Contains(cq.QuotationNumber.Trim()));
                databaseProvider.SetDatabaseConnection(clientQuotationRepository.Context, SelectedBusinessUnitId, ConstantValueService.MOVE);
                _OriginalList = clientQuotationRepository.GetClientQuotation(condition);
                foreach (var item in editedCQList)
                {
                    ClientQuotation original = _OriginalList.Find(cq => cq.QuotationNumber == item.QuotationNumber);
                    if (original != null)
                    {
                        original.ProjectCode = item.ProjectCode;
                        original.ProjectName = item.ProjectName;
                    }
                }
                clientQuotationRepository.SaveClientQuotation();
                resultFlag = true;
            }
            catch (Exception)
            {
                resultFlag = false;
            }
            //_unitOfWork.CommitTransaction();

            return resultFlag;
        }

        public void UpdateClientQuotation(IEnumerable<ClientQuotation> list)
        {

        }
    }
}