namespace Eskadenia.Framework.Core.Security
{
    public class CoreDepartment : BaseEntity
    {
        /// <summary>Gets or sets the Code.</summary>
        /// <value>The Code.</value>
        /// 
        [DataMappingKey("CODE")]
        [DataMappingKeyEIAM("CODE")]

        public string Code { get; set; }

        /// <summary>Gets or sets the Address.</summary>
        /// <value>The Address.</value>
        /// 
        [DataMappingKey("ADDRESS")]
        [DataMappingKeyEIAM("ADDRESS")]

        public string Address { get; set; }

        /// <summary>Gets or sets the AddresS2.</summary>
        /// <value>The AddresS2.</value>
        /// 
        [DataMappingKey("ADDRESS2")]
        [DataMappingKeyEIAM("ADDRESS2")]

        public string Address2 { get; set; }

        /// <summary>Gets or sets the Phone.</summary>
        /// <value>The Phone.</value>
        /// 
        [DataMappingKey("PHONE")]
        [DataMappingKeyEIAM("PHONE")]

        public string Phone { get; set; }

        /// <summary>Gets or sets the Fax.</summary>
        /// <value>The Fax.</value>
        /// 
        [DataMappingKey("FAX")]
        [DataMappingKeyEIAM("FAX")]

        public string Fax { get; set; }

        /// <summary>Gets or sets the Mobile.</summary>
        /// <value>The Mobile.</value>
        /// 
        [DataMappingKey("MOBILE")]
        [DataMappingKeyEIAM("MOBILE")]

        public string Mobile { get; set; }

        /// <summary>Gets or sets the Email.</summary>
        /// <value>The Email.</value>
        /// 
        [DataMappingKey("EMAIL")]
        [DataMappingKeyEIAM("EMAIL")]

        public string Email { get; set; }

        /// <summary>Gets or sets the Type.</summary>
        /// <value>The Type.</value>
        /// 
        [DataMappingKey("DEPT_TYPE")]
        [DataMappingKeyEIAM("DEPT_TYPE")]

        public int Type { get; set; }

    }
}
