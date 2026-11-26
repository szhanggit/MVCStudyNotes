using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace UploadFile.Common
{
    public class UploadedBatchTransactionDetailList : IExecutable
    {
        public Guid Name { get; set; }
        public ExecuteStatus Status { get; set; }
        public float Percentage { get; set; }
        public Stream Stream { get; set; }
        public ErrorObject ErrorObject { get; private set; }

        public UploadedBatchTransactionDetailList()
        {
            ErrorObject = new ErrorObject();
        }

        public void Execute()
        {
            var dataTable = ExcelHelper.ConvertFiletoDataTable(Stream);
            Status = ExecuteStatus.Processing;
        }
    }
}