using Amazon.S3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostMon.CloudServices
{
    internal interface IStoreManager
    {
        Task<bool> Store(
            string bucketName,
            string objectName,
            string filePath);
    }
}
