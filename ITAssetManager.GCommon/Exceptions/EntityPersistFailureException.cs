using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon.Exceptions
{
    public class EntityPersistFailureException : AssetManagerException
    {
        public EntityPersistFailureException(string message) 
            : base(message)
        {
        }

        public EntityPersistFailureException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
