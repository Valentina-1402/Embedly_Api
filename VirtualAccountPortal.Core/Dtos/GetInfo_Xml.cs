namespace VirtualAccountPortal.Core.Dtos
{
    public class GetInfo_Xml
    {
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot(Namespace = "", IsNullable = false)]
    public partial class root
    {
        private rootRecord recordField;

        /// <remarks/>
        public rootRecord record
        {
            get
            {
                return recordField;
            }
            set
            {
                recordField = value;
            }
        }
    }

    /// <remarks/>
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class rootRecord
    {
        private string usernameField;

        private string fullnameField;

        private string firstnameField;

        private string lastnameField;

        private string emailField;

        private object jobTitleField;

        private object deptNameField;

        private string staffIDField;

        /// <remarks/>
        public string username
        {
            get
            {
                return usernameField;
            }
            set
            {
                usernameField = value;
            }
        }

        /// <remarks/>
        public string fullname
        {
            get
            {
                return fullnameField;
            }
            set
            {
                fullnameField = value;
            }
        }

        /// <remarks/>
        public string firstname
        {
            get
            {
                return firstnameField;
            }
            set
            {
                firstnameField = value;
            }
        }

        /// <remarks/>
        public string lastname
        {
            get
            {
                return lastnameField;
            }
            set
            {
                lastnameField = value;
            }
        }

        /// <remarks/>
        public string email
        {
            get
            {
                return emailField;
            }
            set
            {
                emailField = value;
            }
        }

        /// <remarks/>
        public object jobTitle
        {
            get
            {
                return jobTitleField;
            }
            set
            {
                jobTitleField = value;
            }
        }

        /// <remarks/>
        public object deptName
        {
            get
            {
                return deptNameField;
            }
            set
            {
                deptNameField = value;
            }
        }

        /// <remarks/>
        public string staffID
        {
            get
            {
                return staffIDField;
            }
            set
            {
                staffIDField = value;
            }
        }
    }
}