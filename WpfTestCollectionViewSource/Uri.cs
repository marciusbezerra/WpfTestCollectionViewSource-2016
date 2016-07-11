using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace WpfTestCollectionViewSource
{
    public enum UriStatus
    {
        [Description("Habilitado")]
        Enabled = 1,
        [Description("Desabilitado")]
        Disabled = 0
    }

    public class Uri : IDataErrorInfo
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public UriStatus Status { get; set; }
        [XmlElement(DataType = "date")]
        public DateTime StartDate { get; set; }
        [XmlElement(DataType = "date")]
        public DateTime EndDate { get; set; }
        public string Alternatives { get; set; }

        public string Error
        {
            get
            {
                return "Erro de testa!";
            }
        }

        public string this[string columnName]
        {
            get
            {
                var error = "";
                switch (columnName)
                {
                    case "Name":
                        if (string.IsNullOrWhiteSpace(Name))
                            error = "O nome do recurso é obrigatório!";
                        break;
                    case "Url":
                        if (!Url.StartsWith("http://"))
                            error = "A Url deve iniciar com HTTP://";
                        break;

                }
                return error;
            }
        }

        public Uri()
        {
            StartDate = DateTime.Now.Date;
            EndDate = DateTime.Now.AddYears(20).Date;
            Status = UriStatus.Enabled;
        }
    }
}
