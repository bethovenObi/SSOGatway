namespace Eskadenia.Framework.Core.Security
{
    public class CoreReport : BaseEntity
    {
        [DataMappingKey("CODE")]
        [DataMappingKeyEIAM("CODE")]

        /// <summary>Gets or sets the Code.</summary>
        /// <value>The Code.</value>
        public string Code { get; set; }

        [DataMappingKey("REPORT_ORDER")]
        [DataMappingKeyEIAM("REPORT_ORDER")]

        /// <summary>Gets or sets the ReportOrder.</summary>
        /// <value>The ReportOrder.</value>
        public int ReportOrder { get; set; }

        [DataMappingKey("CAM_RMU_ID")]
        [DataMappingKeyEIAM("CAM_RMU_ID")]

        /// <summary>Gets or sets the CamRmuId.</summary>
        /// <value>The CamRmuId.</value>
        public int CamRmuId { get; set; }

        [DataMappingKey("DESCRIPTION")]
        [DataMappingKeyEIAM("DESCRIPTION")]

        /// <summary>Gets or sets the Description.</summary>
        /// <value>The Description.</value>
        public string Description { get; set; }

        [DataMappingKey("REPORT_TYPE")]
        [DataMappingKeyEIAM("REPORT_TYPE")]

        /// <summary>Gets or sets the ReportType.</summary>
        /// <value>The ReportType.</value>
        public int ReportType { get; set; }

        [DataMappingKey("REPORT_TYPE_DESC")]
        [DataMappingKeyEIAM("REPORT_TYPE_DESC")]

        /// <summary>Gets or sets the ReportTypeDescription.</summary>
        /// <value>The ReportTypeDescription.</value>
        public string ReportTypeDescription { get; set; }


        [DataMappingKey("IS_ATTACHMENT")]
        [DataMappingKeyEIAM("IS_ATTACHMENT")]

        public int IsAttachment { get; set; }

        [DataMappingKey("ATTACHMENT_NAME")]
        [DataMappingKeyEIAM("ATTACHMENT_NAME")]

        public string AttachmentName { get; set; }

        [DataMappingKey("DEFAULT_PRINTER")]
        [DataMappingKeyEIAM("DEFAULT_PRINTER")]

        public string DefaultPrinter { get; set; }

        [DataMappingKey("IS_WRITABLE_REPORT")]
        [DataMappingKeyEIAM("IS_WRITABLE_REPORT")]

        public int IsWritableReport { get; set; }

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]

        public int ApplicationId { get; set; }

        [DataMappingKey("CAM_SYS_CODE")]
        [DataMappingKeyEIAM("CAM_SYS_CODE")]

        public string SystemCode { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]

        public int CompanyId { get; set; }

        [DataMappingKey("CREATED_BY")]
        [DataMappingKeyEIAM("CREATED_BY")]

        public string CreatedBy { get; set; }


    }
}
