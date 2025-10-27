namespace Eskadenia.Framework.Core.Security
{
    public class ReportParameter
    {

        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("ID")]

        public int ID { get; set; }

        [DataMappingKey("COLUMN_NAME")]
        [DataMappingKeyEIAM("COLUMN_NAME")]

        public string ColumnName { get; set; }

        [DataMappingKey("PARAM_FROM")]
        [DataMappingKeyEIAM("PARAM_FROM")]

        public string ParamFrom { get; set; }

        [DataMappingKey("PARAM_TO")]
        [DataMappingKeyEIAM("PARAM_TO")]

        public string ParamTo { get; set; }

        [DataMappingKey("P1_QUERY")]
        [DataMappingKeyEIAM("P1_QUERY")]

        public string P1Query { get; set; }

        [DataMappingKey("P2_QUERY")]
        [DataMappingKeyEIAM("P2_QUERY")]

        public string P2Query { get; set; }

        [DataMappingKey("DEFAULT_FROM")]
        [DataMappingKeyEIAM("DEFAULT_FROM")]

        public string DefaultFrom { get; set; }

        [DataMappingKey("DEFAULT_TO")]
        [DataMappingKeyEIAM("DEFAULT_TO")]

        public string DefaultTo { get; set; }

        [DataMappingKey("CAM_RPT_CODE")]
        [DataMappingKeyEIAM("CAM_RPT_CODE")]

        public string ReportCode { get; set; }

        [DataMappingKey("COLUMN_TYPE")]
        [DataMappingKeyEIAM("COLUMN_TYPE")]

        public int ColumnTypeId { get; set; }

        [DataMappingKey("PARAM_ORDER")]
        [DataMappingKeyEIAM("PARAM_ORDER")]

        public int ParamOrder { get; set; }

        [DataMappingKey("P1_MANDATORY")]
        [DataMappingKeyEIAM("P1_MANDATORY")]

        public int P1Mandatory { get; set; }

        [DataMappingKey("P2_MANDATORY")]
        [DataMappingKeyEIAM("P2_MANDATORY")]

        public int P2Mandatory { get; set; }

        [DataMappingKey("CAM_RPM_ID")]
        [DataMappingKeyEIAM("CAM_RPM_ID")]

        public int? RPMID { get; set; }

        [DataMappingKey("LABEL1")]
        [DataMappingKeyEIAM("LABEL1")]

        public string Label1 { get; set; }

        [DataMappingKey("LABEL2")]
        [DataMappingKeyEIAM("LABEL2")]

        public string Label2 { get; set; }


        public int CompanyId { get; set; }



        [DataMappingKey("COLUMN_TYPE")]
        [DataMappingKeyEIAM("COLUMN_TYPE")]

        public string ColumnType { get; set; }



        public string CreatedBy { get; set; }


        public int GroupId { get; set; }


    }
}
