namespace Eskadenia.Framework.Core.Security
{
    public class CoreMenu : BaseEntity
    {

        /// <summary>Gets or sets the MenuOrder.</summary>
        /// <value>The MenuOrder.</value>
        public int MenuOrder { get; set; }

        /// <summary>Gets or sets the MenuType.</summary>
        /// <value>The MenuType.</value>
        public int MenuType { get; set; }

        /// <summary>Gets or sets the CamFormCode.</summary>
        /// <value>The CamFormCode.</value>
        public string CamFormCode { get; set; }

        /// <summary>Gets or sets the HelpPageUrl.</summary>
        /// <value>The HelpPageUrl.</value>
        public string HelpPageUrl { get; set; }

        /// <summary>Gets or sets the Url.</summary>
        /// <value>The Url.</value>
        public string Url { get; set; }

        /// <summary>Gets or sets the IsAuthorizedMenu.</summary>
        /// <value>The IsAuthorizedMenu.</value>
        public bool IsAuthorizedMenu { get; set; }

        /// <summary>Gets or sets the CamApplicationId.</summary>
        /// <value>The CamApplicationId.</value>
        public int CamApplicationId { get; set; }

        /// <summary>Gets or sets the CamSystemCode.</summary>
        /// <value>The CamSystemCode.</value>
        public string CamSystemCode { get; set; }

        /// <summary>Gets or sets the CamSystemMenuId.</summary>
        /// <value>The CamSystemMenuId.</value>
        public int CamSystemMenuId { get; set; }

        /// <summary>Gets or sets the CamModuleCode.</summary>
        /// <value>The CamModuleCode.</value>
        public string CamModuleCode { get; set; }
    }
}
