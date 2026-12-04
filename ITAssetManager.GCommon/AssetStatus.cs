using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.GCommon
{
    public enum AssetStatus
    {
        [Display(Name = "In use")]
        InUse,

        [Display(Name = "In storage")]
        InStorage,

        [Display(Name = "Under repair")]
        UnderRepair,

        [Display(Name = "Retired")]
        Retired
    }
}
