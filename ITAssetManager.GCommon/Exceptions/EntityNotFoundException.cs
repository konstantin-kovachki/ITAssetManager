using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon.Exceptions
{
    public class EntityNotFoundException : AssetManagerException
    {
        public EntityNotFoundException(string message) 
            : base(message)
        {
        }
    }
}
