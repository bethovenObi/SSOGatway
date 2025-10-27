namespace Eskadenia.Framework.Core.Security
{
    public class CoreCurrency : BaseEntity
    {
        /// <summary>Gets or sets the Code.</summary>
        /// <value>The Code.</value>
        /// 
        [DataMappingKey("CODE")]
        [DataMappingKeyEIAM("CODE")]

        public string Code { get; set; }

        /// <summary>Gets or sets the Sign.</summary>
        /// <value>The Sign.</value>
        /// 
        [DataMappingKey("SIGN")]
        [DataMappingKeyEIAM("SIGN")]

        public string Sign { get; set; }

        /// <summary>Gets or sets the FractionName.</summary>
        /// <value>The FractionName.</value>
        /// 
        [DataMappingKey("FRACTION_NAME")]
        [DataMappingKeyEIAM("FRACTION_NAME")]

        public string FractionName { get; set; }

        /// <summary>Gets or sets the FractionName2.</summary>
        /// <value>The FractionName2.</value>
        /// 
        [DataMappingKey("FRACTION_NAME2")]
        [DataMappingKeyEIAM("FRACTION_NAME2")]

        public string FractionName2 { get; set; }

        /// <summary>Gets or sets the FractionSign.</summary>
        /// <value>The FractionSign.</value>
        /// 
        [DataMappingKey("FRACTION_SIGN")]
        [DataMappingKeyEIAM("FRACTION_SIGN")]

        public string FractionSign { get; set; }

        /// <summary>Gets or sets the FormatMask.</summary>
        /// <value>The FormatMask.</value>
        /// 
        [DataMappingKey("FORMAT_MASK")]
        [DataMappingKeyEIAM("FORMAT_MASK")]

        public string FormatMask { get; set; }

        /// <summary>Gets or sets the FormatMaskNg.</summary>
        /// <value>The FormatMaskNg.</value>
        /// 
        [DataMappingKey("FORMAT_MASK_NG")]
        [DataMappingKeyEIAM("FORMAT_MASK_NG")]

        public string FormatMaskNg { get; set; }

        [DataMappingKey("DECIMAL_PLACES")]
        [DataMappingKeyEIAM("DECIMAL_PLACES")]

        public int CurrencyDecimalPlace { get; set; }

    }
}
