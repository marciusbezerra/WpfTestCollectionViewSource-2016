using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace WpfTestCollectionViewSource
{
    public class CatalogViewModel : INotifyPropertyChanged
    {
        private Catalog _catalog;

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }

        public ICollectionView UriListCollection { get; private set; }

        public CatalogViewModel()
        {
            _catalog = new Catalog();
        }

        private Catalog GetCatalog()
        {
            var logic = new CatalogLogic();
            return logic.DownloadGatalog();
        }

        public void RefreshUriList()
        {
            _catalog = GetCatalog();
            UriListCollection = CollectionViewSource.GetDefaultView(_catalog.UriList);
            UriListCollection.CurrentChanged += (s, e) =>
                {
                    NotifyPropertyChanged(nameof(Position));
                    NotifyPropertyChanged(nameof(RecordCount));
                };
        }

        public void AddNew()
        {
            var uri = _catalog.UriList.AddNew();
            UriListCollection.MoveCurrentTo(uri);
        }

        public void Delete()
        {
            var uri = (UriListCollection.CurrentItem as Uri);
            if (uri != null)
                _catalog.UriList.Remove(uri);
        }

        public int Position
        {
            get { return RecordCount == 0 ? 0 : UriListCollection.CurrentPosition + 1; }
            set
            {
                UriListCollection.MoveCurrentToPosition(value - 1);
            }
        }

        public int RecordCount { get { return UriListCollection.Cast<object>().Count() - 1; } }

        public void First()
        {
            UriListCollection.MoveCurrentToFirst();
        }

        public void Previous()
        {
            UriListCollection.MoveCurrentToPrevious();
            if (UriListCollection.IsCurrentBeforeFirst)
                UriListCollection.MoveCurrentToFirst();
        }

        public void Next()
        {
            UriListCollection.MoveCurrentToNext();
            if (UriListCollection.IsCurrentAfterLast)
                UriListCollection.MoveCurrentToLast();
        }

        public void Last()
        {
            //TODO: Testar sem registros!
            UriListCollection.MoveCurrentToLast();
        }
    }
}
