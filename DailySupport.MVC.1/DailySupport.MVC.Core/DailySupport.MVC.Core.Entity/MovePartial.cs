using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Entity
{
    public partial class GR_EV_UAT_MOVEEntities : DbContext, IMoveDbContext
    {
        public GR_EV_UAT_MOVEEntities(string connString) : base($"name={connString}")
        {
        }

        public new IDbSet<TEntity> Set<TEntity>() where TEntity : class
        {
            return base.Set<TEntity>();

        }
    }

    [MetadataType(typeof(DictionaryMetaData))]
    public partial class Dictionary
    {

    }

    public class DictionaryMetaData
    {
        
        public Nullable<int> ParentId { get; set; }
    }

    [MetadataType(typeof(ClientQuotationMetaData))]
    public partial class ClientQuotation
    {
        public int SelectedBusinessUnitId { get; set; }
        public int SelectedMenuId { get; set; }
    }

    public class ClientQuotationMetaData
    {
        
    }
}
