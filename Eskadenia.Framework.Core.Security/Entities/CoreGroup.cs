namespace Eskadenia.Framework.Core.Security
{
    public class CoreGroup : BaseEntity
    {

        /// <summary>Gets or sets the GroupType.</summary>
        /// <value>The GroupType.</value>
        /// 
        [DataMappingKey("GROUP_TYPE")]
        [DataMappingKeyEIAM("GROUP_TYPE")]
        public int GroupType { get; set; }

        /// <summary>Gets or sets the Status.</summary>
        /// <value>The Status.</value>
        /// 
        [DataMappingKey("STATUS")]
        [DataMappingKeyEIAM("STATUS")]
        public int Status { get; set; }

        /// <summary>Gets or sets the CompanyId.</summary>
        /// <value>The CompanyId.</value>
        /// 
        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]
        public int CompanyId { get; set; }

    }
}
