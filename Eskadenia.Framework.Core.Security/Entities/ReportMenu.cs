namespace Eskadenia.Framework.Core.Security
{
    public class ReportMenu : BaseEntity
    {

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]
        public int CompanyId { get; set; }

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]
        public int ApplicationId { get; set; }

        [DataMappingKey("CAM_SYS_CODE")]
        [DataMappingKeyEIAM("CAM_SYS_CODE")]
        public string SystemCode { get; set; }

    }
}
