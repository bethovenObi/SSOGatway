using System;

namespace Eskadenia.Framework.Core.Security
{
    public class CoreModule : BaseEntity
    {
        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]
        public int ApplicationId { get; set; }

        [DataMappingKey("CAM_SYS_CODE")]
        [DataMappingKeyEIAM("CAM_SYS_CODE")]
        public string SystemCode { get; set; }

        [DataMappingKey("CODE")]
        [DataMappingKeyEIAM("CODE")]
        public string Code { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime modificationDate { get; set; }

        public string ModifiedBy { get; set; }

        public int Order { get; set; }
    }
}
