using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon.Exceptions
{
    public class EntityAlreadyExistsException : AssetManagerException
    {
        public EntityAlreadyExistsException(string message) 
            : base(message)
        {
        }
    }
}
