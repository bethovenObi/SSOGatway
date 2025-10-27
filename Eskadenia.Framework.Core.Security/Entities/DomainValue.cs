namespace Eskadenia.Framework.Core.Security
{
    public class DomainValue
    {
        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]

        public int CamApplicationId { get; set; }

        [DataMappingKey("CAM_DOM_ID")]
        [DataMappingKeyEIAM("CAM_DOM_ID")]

        public int CamDomainId { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]

        public int CompanyId { get; set; }

        [DataMappingKey("COL_NAME")]
        [DataMappingKeyEIAM("COL_NAME")]

        public string ColName { get; set; }

        [DataMappingKey("DOMAIN_ORDER")]
        [DataMappingKeyEIAM("DOMAIN_ORDER")]

        public int DomainOrder { get; set; }

        [DataMappingKey("LANG_ID")]
        [DataMappingKeyEIAM("LANG_ID")]

        public string LanuageId { get; set; }

        [DataMappingKey("NAME")]
        [DataMappingKeyEIAM("NAME")]

        public string Name { get; set; }

        [DataMappingKey("NAME2")]
        [DataMappingKeyEIAM("NAME2")]

        public string Name2 { get; set; }

        [DataMappingKey("SHORT_NAME")]
        [DataMappingKeyEIAM("SHORT_NAME")]

        public string ShortName { get; set; }

        [DataMappingKey("TABLE_NAME")]
        [DataMappingKeyEIAM("TABLE_NAME")]

        public string TableName { get; set; }

        [DataMappingKey("VALUE")]
        [DataMappingKeyEIAM("VALUE")]

        public int Value { get; set; }
    }
}
