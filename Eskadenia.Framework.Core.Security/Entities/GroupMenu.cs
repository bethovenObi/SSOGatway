using System;

namespace Eskadenia.Framework.Core.Security
{
    /// <summary></summary>
    public class GroupMenu
    {

        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("ID")]

        public int ID { get; set; }

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]

        public int ApplicationId { get; set; }

        [DataMappingKey("CAM_SMU_ID")]
        [DataMappingKeyEIAM("CAM_SMU_ID")]

        public int SystemMenuId { get; set; }


        public string CreatedBy { get; set; }


        public DateTime CreationDate { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]

        public int CompanyId { get; set; }

        [DataMappingKey("CSR_GRP_ID")]
        [DataMappingKeyEIAM("CSR_GRP_ID")]

        public int GroupId { get; set; }
    }
}
