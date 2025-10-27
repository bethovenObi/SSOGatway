using System;

namespace Eskadenia.Framework.Core.Security
{
    /// <summary></summary>
    public class Country : BaseEntity
    {

        /// <summary>Gets or sets the code.</summary>
        /// <value>The code.</value>
        /// 
        [DataMappingKey("CODE")]
        [DataMappingKeyEIAM("CODE")]

        public string Code { get; set; }

        /// <summary>Gets or sets the country no.</summary>
        /// <value>The country no.</value>
        /// 
        [DataMappingKey("COUNTRY_NO")]
        [DataMappingKeyEIAM("COUNTRY_NO")]

        public int CountryNo { get; set; }

        /// <summary>Gets or sets the nationality.</summary>
        /// <value>The nationality.</value>
        /// 
        [DataMappingKey("NATIONALITY")]
        [DataMappingKeyEIAM("NATIONALITY")]

        public string Nationality { get; set; }

        /// <summary>Gets or sets the nationality2.</summary>
        /// <value>The nationality2.</value>
        /// 
        [DataMappingKey("NATIONALITY2")]
        [DataMappingKeyEIAM("NATIONALITY2")]

        public string Nationality2 { get; set; }

        /// <summary>Gets or sets the phone code.</summary>
        /// <value>The phone code.</value>
        /// 
        [DataMappingKey("PHONE_CODE")]
        [DataMappingKeyEIAM("PHONE_CODE")]

        public int PhoneCode { get; set; }

        /// <summary>Gets or sets the currency code.</summary>
        /// <value>The currency code.</value>
        /// 
        [DataMappingKey("CRG_CUR_CODE")]
        [DataMappingKeyEIAM("CRG_CUR_CODE")]

        public string CurrencyCode { get; set; }

        /// <summary>Gets or sets the modificaiton date.</summary>
        /// <value>The modificaiton date.</value>
        /// 
        [DataMappingKey("MODIFICATION_DATE")]
        [DataMappingKeyEIAM("MODIFICATION_DATE")]

        public DateTime ModificaitonDate { get; set; }
    }
}
