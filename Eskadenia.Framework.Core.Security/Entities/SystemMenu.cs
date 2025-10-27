using System.Collections.Generic;

namespace Eskadenia.Framework.Core.Security
{
    public class SystemMenu 
    {
        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("id")]

        public int ID { get; set; }

   
        [DataMappingKey("NAME")]
        [DataMappingKeyEIAM("name")]
        public string Name { get; set; }

        [DataMappingKey("NAME2")]
        [DataMappingKeyEIAM("title")]
        public string Name2 { get; set; }

        [DataMappingKey("MENU_ORDER")]
        [DataMappingKeyEIAM("order")]
        public int MenuOrder { get; set; }

        [DataMappingKey("MENU_TYPE")]
        [DataMappingKeyEIAM("menuType")]
        public int MenuType { get; set; }

        [DataMappingKey("URL")]
        [DataMappingKeyEIAM("slug")]
        public string URL { get; set; }

        [DataMappingKey("CAM_SMU_ID")]
        [DataMappingKeyEIAM("CAM_SMU_ID")]
        public int? SystemMenuId { get; set; }

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("applicationId")] // EIAM doesn’t have this, keep default -1
        public int ApplicationId { get; set; }

        [DataMappingKey("CAM_SYS_CODE")]
        [DataMappingKeyEIAM("systemCode")] // EIAM doesn’t have this, optional
        public string SystemCode { get; set; }

        [DataMappingKey("CAM_MOD_CODE")]
        [DataMappingKeyEIAM("moduleCode")] // EIAM doesn’t have this
        public string ModuleCode { get; set; }

        [DataMappingKey("CAM_FRM_CODE")]
        [DataMappingKeyEIAM("formCode")] // EIAM doesn’t have this
        public string FormCode { get; set; }

        public int FormControlId { get; set; }

        [DataMappingKey("HELP_PAGE_URL")]
        [DataMappingKeyEIAM("helpPageURL")]
        public string HelpPageURL { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("companyId")]
        public int CompanyId { get; set; }

        [DataMappingKey("IS_AUTHORIZED_MENU")]
        [DataMappingKeyEIAM("isAuthorizedMenu")]
        public bool IsAuthorizedMenu { get; set; }

        public bool ShowInMenu { get; set; }

        [DataMappingKey("CREATED_BY")]
        [DataMappingKeyEIAM("createdBy")]
        public string CreatedBy { get; set; }

        [DataMappingKey("HOST_NAME")]
        [DataMappingKeyEIAM("hostName")]
        public string HostName { get; set; }

        [DataMappingKey("SYSTEM_NAME")]
        [DataMappingKeyEIAM("SYSTEM_NAME")]
        public string SystemName { get; set; }

        [DataMappingKey("MODULE_NAME")]
        [DataMappingKeyEIAM("MODULE_NAME")]
        public string ModuleName { get; set; }

        [DataMappingKey("PAGE_NAME")]
        [DataMappingKeyEIAM("description")]
        public string PageName { get; set; }

        [DataMappingKeyEIAM("icon")]
        [DataMappingKey("ICON")]
        public string Icon { get; set; }

        [DataMappingKeyEIAM("parentId")]  // Core doesn’t have this
        public int? ParentMenuId { get; set; }

    }
}
