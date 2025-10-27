namespace Eskadenia.Framework.Core.Security
{
    public class Area : BaseEntity
    {
        /// <summary>Gets or sets the Code.</summary>
        /// <value>The Code.</value>
        /// 
        [DataMappingKey("CODE")]
        //[DataMappingKeyEIAM("CODE")]
        public int Code { get; set; }

        /// <summary>Gets or sets the CountryCode.</summary>
        /// <value>The CountryCode.</value>
        /// 
        [DataMappingKey("CRG_CNT_CODE")]
        [DataMappingKeyEIAM("countryCode")]
        public string CountryCode { get; set; }

        /// <summary>Gets or sets the CityCode.</summary>
        /// <value>The CityCode.</value>
        /// 
        [DataMappingKey("CRG_CTY_CODE")]
        [DataMappingKeyEIAM("cityId")]
        public int CityCode { get; set; }

    }
}
