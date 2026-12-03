using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon.Exceptions
{
    public abstract class AssetManagerException : Exception
    {
        protected AssetManagerException(string message)
          : base(message)
        {
        }


        protected AssetManagerException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
