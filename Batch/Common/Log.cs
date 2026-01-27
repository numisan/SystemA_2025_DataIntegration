using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch.Common
{
    public static class Log
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        
        /// <summary>
        /// ログ出力
        /// </summary>
        public static void WriteLog(string argMsg)
        {
            logger.Error(argMsg);
        }
    }
}
