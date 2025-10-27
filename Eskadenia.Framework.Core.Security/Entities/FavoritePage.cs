using System;

namespace Eskadenia.Framework.Core.Security
{
    public class FavoritePage : BaseEntity
    {

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]

        public int ApplicationId { get; set; }


        public int SystemMenuId { get; set; }

        [DataMappingKey("URL")]
        [DataMappingKeyEIAM("URL")]

        public string Url { get; set; }


        public bool IsFavorite { get; set; }


        public DateTime modificationDate { get; set; }



        public string Username { get; set; }

        /// <summary>Gets or sets the module identifier.</summary>
        /// <value>The module identifier.</value>
        [DataMappingKey("MODULE_ID")]
        [DataMappingKeyEIAM("moduleId")]
        public int ModuleId { get; set; }

        /// <summary>Gets or sets the page identifier (alias for ID from BaseEntity).</summary>
        /// <value>The page identifier.</value>
        public int PageId 
        { 
            get { return ID; } 
            set { ID = value; } 
        }

    }
}
