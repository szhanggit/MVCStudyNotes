using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyUploadFileEx0.Common
{
    public interface IExecutable
    {
        Guid Name { get; set; }
        ExecuteStatus Status { get; set; }
        float Percentage { get; set; }
        void Execute();
    }
}
