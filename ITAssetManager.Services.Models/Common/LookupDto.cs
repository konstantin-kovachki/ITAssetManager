using ITAssetManager.DataModels;
using ITAssetManager.Services.AutoMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Models.Common
{
    public class LookupDto : IMapFrom<AssetCategory>, IMapFrom<Department>
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
