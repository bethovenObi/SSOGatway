namespace Eskadenia.Framework.Core.Security
{
    public class CoreBranch : BaseEntity
    {
        /// <summary>Gets or sets the Phone.</summary>
        /// <value>The Phone.</value>
        [DataMappingKey("PHONE")]
        [DataMappingKeyEIAM("PHONE_EIAM")]

        public string Phone { get; set; }

        /// <summary>Gets or sets the Address.</summary>
        /// <value>The Address.</value>
        /// 
        [DataMappingKey("ADDRESS")]
        [DataMappingKeyEIAM("ADDRESS_EIAM")]

        public string Address { get; set; }

        /// <summary>Gets or sets the Address2.</summary>
        /// <value>The Address2.</value>
        /// 
        [DataMappingKey("ADDRESS2")]
        [DataMappingKeyEIAM("ADDRESS2_EIAM")]

        public string Address2 { get; set; }

        /// <summary>Gets or sets the Abbreviation.</summary>
        /// <value>The Abbreviation.</value>
        /// 
        [DataMappingKey("ABBREVIATION")]
        [DataMappingKeyEIAM("ABBREVIATION_EIAM")]

        public string Abbreviation { get; set; }


        [DataMappingKey("CRG_ARA_CODE")]
        [DataMappingKeyEIAM("CRG_ARA_CODE_EIAM")]

        /// <summary>Gets or sets the AreaCode.</summary>
        /// <value>The AreaCode.</value>
        public int AreaCode { get; set; }

        /// <summary>Gets or sets the BranchId.</summary>
        /// <value>The BranchId.</value>
        [DataMappingKey("CRG_BRN_ID")]
        [DataMappingKeyEIAM("CRG_BRN_ID_EIAM")]

        public int BranchId { get; set; }


        [DataMappingKey("CRG_CNT_CODE")]
        [DataMappingKeyEIAM("CRG_CNT_CODE_EIAM")]

        /// <summary>Gets or sets the CountryCode.</summary>
        /// <value>The CountryCode.</value>
        public string CountryCode { get; set; }

        /// <summary>Gets or sets the CompanyId.</summary>
        /// <value>The CompanyId.</value>
        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID_EIAM")]

        public int CompanyId { get; set; }


        [DataMappingKey("CRG_CTY_CODE")]
        [DataMappingKeyEIAM("CRG_CTY_CODE_EIAM")]

        /// <summary>Gets or sets the CityCode.</summary>
        /// <value>The CityCode.</value>
        public int CityCode { get; set; }


        [DataMappingKey("CRG_CUR_CODE")]
        [DataMappingKeyEIAM("CRG_CUR_CODE_EIAM")]

        /// <summary>Gets or sets the CurrencyCode.</summary>
        /// <value>The CurrencyCode.</value>
        public string CurrencyCode { get; set; }


        [DataMappingKey("EMAIL")]
        [DataMappingKeyEIAM("EMAIL_EIAM")]

        /// <summary>Gets or sets the Email.</summary>
        /// <value>The Email.</value>
        public string Email { get; set; }


        [DataMappingKey("FAX")]
        [DataMappingKeyEIAM("FAX_EIAM")]

        /// <summary>Gets or sets the Fax.</summary>
        /// <value>The Fax.</value>
        public string Fax { get; set; }

        [DataMappingKey("USERNAME")]
        [DataMappingKeyEIAM("USERNAME_EIAM")]

        public string Username { get; set; }

    }
}
