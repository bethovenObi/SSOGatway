namespace Eskadenia.Framework.Core.Security
{
    public class City : BaseEntity
    {
        /// <summary>Gets or sets the Code.</summary>
        /// <value>The Code.</value>
        /// 
        [DataMappingKey("CODE")]
        //[DataMappingKeyEIAM("CODE")]

        public int Code { get; set; }

        /// <summary>Gets or sets the CityCode.</summary>
        /// <value>The CityCode.</value>
        /// 
        [DataMappingKey("CITY_TYPE")]
        //[DataMappingKeyEIAM("CITY_TYPE")]

        public int CityType { get; set; }

        /// <summary>Gets or sets the CountryCode.</summary>
        /// <value>The CountryCode.</value>
        /// 
        [DataMappingKey("CRG_CNT_CODE")]
        [DataMappingKeyEIAM("countryCode")]

        public string CountryCode { get; set; }

        /// <summary>
        ///Country Name
        /// </summary>
        /// 

        public string CountryName { get; set; }

        /// <summary>Gets or sets the PhoneCode.</summary>
        /// <value>The PhoneCode.</value>
        /// 
        [DataMappingKey("PHONE_CODE")]
        //[DataMappingKeyEIAM("PHONE_CODE")]

        public int PhoneCode { get; set; }

    }
}
