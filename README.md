# WpfTestCollectionViewSource

![Main window listing catalog entries in a data grid](readme.png)

## Description

A WPF experiment with [`CollectionViewSource`](https://learn.microsoft.com/dotnet/api/system.windows.data.collectionviewsource) and `ICollectionView`, **originally created in 2016** and published here for nostalgic and historical reasons.

The application downloads an XML catalog of resource URLs over HTTP and shows it in an editable `DataGrid`, with record navigation (first, previous, next, last), insertion, deletion and validation through `IDataErrorInfo`. The user interface messages are partly in Portuguese (Brazil).

## Technologies

- C# and WPF
- .NET Framework 4.0
- Data binding with `ICollectionView` and `BindingList<T>`
- `XmlSerializer`
- `HttpWebRequest` and `FtpWebRequest`
- MD5 checksum of the catalog

## Installation

Requirements: Windows and Visual Studio with the *.NET desktop development* workload. Recent Visual Studio versions no longer ship the .NET Framework 4.0 targeting pack, so you may need to retarget the project to 4.8.

```bash
git clone https://github.com/marciusbezerra/WpfTestCollectionViewSource-2016.git
```

### Configuration

The original server addresses and credentials were **replaced with placeholders**. Set your own values in `WpfTestCollectionViewSource/app.config`:

| Setting | Placeholder | Purpose |
| --- | --- | --- |
| `CatalogUrl` | `http://catalog.example.com/dlcatalog/` | Base URL of the catalog, ending with `/` |
| `CatalogFile` | `uri.xml` | Catalog file name |
| `FtpHost` | `ftp://ftp.example.com` | FTP server used for uploads |
| `FtpPort` | `21` | Declared, but not read by the current code |
| `FtpUser` | `your-ftp-user` | FTP user |
| `FtpPassword` | `your-ftp-password` | FTP password |

Never commit real credentials.

> **Maintainer note:** the original values are kept in my private repository "private-data".

## Usage

The catalog is downloaded when the window opens, so `CatalogUrl` must point to a reachable server. With the placeholder value, the application fails at startup.

A sample `uri.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Catalog>
  <Checksum>00000000000000000000000000000000</Checksum>
  <UriList>
    <Uri>
      <Name>Example</Name>
      <Url>http://www.example.com</Url>
      <Status>Enabled</Status>
      <StartDate>2016-07-06</StartDate>
      <EndDate>2036-07-06</EndDate>
      <Alternatives />
    </Uri>
  </UriList>
</Catalog>
```

To try it locally, save that file in an empty folder, run `python -m http.server 8000` there, set `CatalogUrl` to `http://localhost:8000/` and press `F5`.

Changes made in the grid stay in memory. `CatalogLogic.UploadCatalog` can send the catalog back over FTP, but no button calls it yet.

## Project structure

```
.
├── WpfTestCollectionViewSource.sln
├── readme.png
└── WpfTestCollectionViewSource/
    ├── Catalog.cs             # Catalog model
    ├── Uri.cs                 # Entry model and validation
    ├── CatalogLogic.cs        # Download, checksum and FTP upload
    ├── CatalogViewModel.cs    # ICollectionView and navigation
    ├── MainWindow.xaml(.cs)   # User interface
    ├── app.config             # Settings
    └── Properties/
```

## Contributing

Contributions are welcome:

1. Fork the repository.
2. Create a branch: `git checkout -b feature/my-improvement`.
3. Commit your changes.
4. Open a pull request describing what changed and why.

## License

Released under the [MIT License](https://opensource.org/license/mit).

## Contact

More projects on GitHub: [@marciusbezerra](https://github.com/marciusbezerra)

## Challenges

- Implement the **Filter** button with `ICollectionView.Filter`.
- Add a **Save** button that calls `UploadCatalog`.
- Handle download errors instead of crashing at startup.
- Replace the code-behind click handlers with `ICommand`.
- Replace FTP with a secure protocol and move credentials out of the configuration file.
- Migrate to a current .NET version.
