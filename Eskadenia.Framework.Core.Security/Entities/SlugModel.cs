using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eskadenia.Framework.Core.Security
{
    public class SlugModel
    {
        [DataMappingKey("slug")]
        [DataMappingKeyEIAM("slug")]
        public string slug { get; set; }
        [DataMappingKey("platformName")]
        [DataMappingKeyEIAM("platformName")]
        public string platformName { get; set; }
        [DataMappingKey("platformVersion")]
        [DataMappingKeyEIAM("platformVersion")] 
        public string platformVersion { get; set; }
    }
    public class SlugData
    {
        public string cultureCode { get; set; }
        public int applicationId { get; set; }
        public string pageName { get; set; }
        public object pageImage { get; set; }
        public List<object> userPermissions { get; set; }
        public int pageId { get; set; }
    }

}
