using MyUploadFileEx0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;

namespace MyUploadFileEx0.Common
{
    public class UploadedBatchTransactionDetailList : IExecutable
    {
        public Guid Name { get; set; }
        public ExecuteStatus Status { get; set; }
        public float Percentage { get; set; }
        public Stream Stream { get; set; }
        public ErrorObject ErrorObject { get; private set; }
        public List<BatchTransactionDetailViewModel> BatchTransactionDetail { get; private set; }

        public UploadedBatchTransactionDetailList()
        {
            BatchTransactionDetail = new List<BatchTransactionDetailViewModel>();
            ErrorObject = new ErrorObject();
        }

        public void Execute()
        {
            try
            {
                var dataTable = ExcelHelper.ConvertFiletoDataTable(Stream);
                Status = ExecuteStatus.Processing;
                Percentage = 0f;

                if (dataTable.Rows.Count > 0)
                {
                    int i = 1;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Thread.Sleep(20);
                        Percentage = (float)(i++) / (float)dataTable.Rows.Count * 100;
                    }

                    if (false)
                    {
                        ErrorObject.Messages.Add(new ErrorMessage
                        {
                            Message = "ProgramNotExist",
                            Source = "LineNumberWithDetail",
                            SourceParameters = new object[1] { i }
                        });
                    }
                }

            }
            catch (Exception)
            {
                Status = ExecuteStatus.Fail;
                Percentage = 100f;
            }

            Percentage = 100f;
            Status = Status == ExecuteStatus.Processing ? ExecuteStatus.Finished : Status;
        }
    }
}