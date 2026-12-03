using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon.Exceptions
{
    public class BusinessRuleViolationException : AssetManagerException
    {
        public BusinessRuleViolationException(string message) 
            : base(message)
        {
        }
    }
}
