namespace Eskadenia.Framework.Core.Security
{
    public class ReportGroup
    {

        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("ID")]

        public int ID { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]


        public int CompanyId { get; set; }

        [DataMappingKey("CAM_RPT_CODE")]
        [DataMappingKeyEIAM("CAM_RPT_CODE")]

        public string ReportCode { get; set; }

        [DataMappingKey("REPORT_NAME")]
        [DataMappingKeyEIAM("REPORT_NAME")]

        public string ReportName { get; set; }


        public string CreatedBy { get; set; }

        [DataMappingKey("CSR_GRP_ID")]
        [DataMappingKeyEIAM("CSR_GRP_ID")]

        public int GroupId { get; set; }

    }
}
