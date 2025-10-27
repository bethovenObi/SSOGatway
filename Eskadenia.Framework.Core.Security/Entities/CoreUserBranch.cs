namespace Eskadenia.Framework.Core.Security
{
    public class CoreUserBranch
    {
        /// <summary>Gets or sets the BranchId.</summary>
        /// <value>The BranchId.</value>
        /// 
        [DataMappingKey("CRG_BRN_ID")]
        [DataMappingKeyEIAM("id")]

        public int BranchId { get; set; }

        /// <summary>Gets or sets the UserName.</summary>
        /// <value>The UserName.</value>
        /// 
        [DataMappingKey("USERNAME")]
        [DataMappingKeyEIAM("name")]

        public string UserName { get; set; }

        /// <summary>Gets or sets the CompanyId.</summary>
        /// <value>The CompanyId.</value>
        /// 
        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("organizationId")]

        public int CompanyId { get; set; }

        /// <summary>Gets or sets the CreatedBy.</summary>
        /// <value>The CreatedBy.</value>
        /// 
        [DataMappingKey("PHONE")]
        //[DataMappingKeyEIAM("PHONE_EIAM")]

        public string CreatedBy { get; set; }

        /// <summary>Gets or sets the RecordId.</summary>
        /// <value>The RecordId.</value>
        /// 
        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("id")]

        public int Id { get; set; }




    }
}
