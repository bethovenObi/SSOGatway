namespace Eskadenia.Framework.Core.Security
{
    public class CoreUserGroup
    {
        /// <summary>Gets or sets the GroupId.</summary>
        /// <value>The GroupId.</value>
        /// 
        [DataMappingKey("CSR_GRP_ID")]
        [DataMappingKeyEIAM("CSR_GRP_ID")]

        public int GroupId { get; set; }

        /// <summary>Gets or sets the UserName.</summary>
        /// <value>The UserName.</value>
        /// 
        [DataMappingKey("GROUP_NAME")]
        [DataMappingKeyEIAM("GROUP_NAME")]

        public string UserName { get; set; }

        /// <summary>Gets or sets the CompanyId.</summary>
        /// <value>The CompanyId.</value>
        /// 
        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]

        public int CompanyId { get; set; }

        /// <summary>Gets or sets the CreatedBy.</summary>
        /// <value>The UserName.</value>
        public string CreatedBy { get; set; }

        /// <summary>Gets or sets the GroupStatus.</summary>
        /// <value>The GroupStatus.</value>
        /// 
        [DataMappingKey("GROUP_STATUS")]
        [DataMappingKeyEIAM("GROUP_STATUS")]

        public int GroupStatus { get; set; }
    }
}
