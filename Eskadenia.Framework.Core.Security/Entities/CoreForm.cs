using System;

namespace Eskadenia.Framework.Core.Security
{
    public class CoreForm : BaseEntity
    {
        public string ModuleCode { get; set; }

        public string SystemCode { get; set; }

        public string Code { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreationDate { get; set; }

        public string Description { get; set; }

        public string Description_2 { get; set; }

        public DateTime modificationDate { get; set; }

        public string ModifiedBy { get; set; }

        public int Order { get; set; }

        public string PageHeader { get; set; }

        public string PageName { get; set; }

        public string PageName2 { get; set; }

        public string ResourcePath { get; set; }

        public int SystemComponent { get; set; }

        public string URL { get; set; }
    }
}
