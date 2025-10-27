using System;

namespace Eskadenia.Framework.Core.Security
{
    public class LoggedInUser
    {
        [DataMappingKey("ID")]
        [DataMappingKeyEIAM("ID")]

        public int ID { get; set; }

        [DataMappingKey("SESSION_ID")]
        [DataMappingKeyEIAM("SESSION_ID")]


        public string SessionId { get; set; }



        public DateTime LoginDate { get; set; }

        [DataMappingKey("USER_HOST_ADDRESS")]
        [DataMappingKeyEIAM("USER_HOST_ADDRESS")]


        public string UserHostAddress { get; set; }

        [DataMappingKey("CRG_BRN_ID")]
        [DataMappingKeyEIAM("CRG_BRN_ID")]

        public int BranchId { get; set; }

        [DataMappingKey("LANGUAGE_ID")]
        [DataMappingKeyEIAM("LANGUAGE_ID")]


        public int LanguageId { get; set; }

        [DataMappingKey("CAM_SMU_ID")]
        [DataMappingKeyEIAM("CAM_SMU_ID")]


        public int CamSmuId { get; set; }

        [DataMappingKey("COMPANY_NAME")]
        [DataMappingKeyEIAM("COMPANY_NAME")]


        public string CompanyName { get; set; }

        [DataMappingKey("BRANCH_NAME")]
        [DataMappingKeyEIAM("BRANCH_NAME")]


        public string BranchName { get; set; }

        [DataMappingKey("APPLICATION_NAME")]
        [DataMappingKeyEIAM("APPLICATION_NAME")]


        public string ApplicationName { get; set; }

        [DataMappingKey("TIMEOUT")]
        [DataMappingKeyEIAM("TIMEOUT")]


        public int Timeout { get; set; }

        [DataMappingKey("LOGIN_CHANNEL")]
        [DataMappingKeyEIAM("LOGIN_CHANNEL")]


        public int LoginChannel { get; set; }

        [DataMappingKey("CheckMaxSessionCount")]
        [DataMappingKeyEIAM("CheckMaxSessionCount")]


        public bool CheckMaxSessionCount { get; set; }


        [DataMappingKey("USERNAME")]
        [DataMappingKeyEIAM("USERNAME")]

        public string Username { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]


        public int CompanyId { get; set; }

        [DataMappingKey("CAM_APP_ID")]
        [DataMappingKeyEIAM("CAM_APP_ID")]


        public int CamAppId { get; set; }

        [DataMappingKey("CAM_SMU_ID")]
        [DataMappingKeyEIAM("CAM_SMU_ID")]

        public int CanSumId { get; set; }

        public string RefreshToken { get; set; }
    }
}
