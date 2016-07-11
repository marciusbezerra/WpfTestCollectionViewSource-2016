using System;
using System.ComponentModel;

namespace WpfTestCollectionViewSource
{
    [Serializable]
    public class Catalog
    {
        public string Checksum { get; set; }
        public BindingList<Uri> UriList { get; set; }

        public Catalog()
        {
            UriList = new BindingList<Uri>();
        }
    }

}
