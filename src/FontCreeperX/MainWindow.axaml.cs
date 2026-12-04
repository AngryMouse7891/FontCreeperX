using System;
using System.IO;
using System.Reflection;
using System.Web;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using SukiUI.Controls;

namespace FontCreeperX;

public partial class MainWindow : SukiWindow
{
    Version version = Assembly.GetExecutingAssembly().GetName().Version;
    public MainWindow()
    {
        InitializeComponent();
        outDirTextBox.Text = Path.Combine(Utils.Dirs.GetHomeDirectory(), "Documents");
        this.Title=$"FontCreeperX v{version}";
    }
    private void menuExit_Click(object? sender, RoutedEventArgs e)
    {
        Environment.Exit(0);
    }

    private async void menuOpen_Click(object? sender, RoutedEventArgs e)
    {
        // 从当前控件获取 TopLevel。或者，您也可以使用 Window 引用。
        var topLevel = TopLevel.GetTopLevel(this);


        // 启动异步操作以打开对话框。
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "打开FontCreeperX项目文件……",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("FontCreeperX项目文件") { Patterns = new[] { "*.fcxp" } },
                new FilePickerFileType("TOML文件") { Patterns = new[] { "*.toml" } }
            }
        });

        if (files.Count >= 1)
        {
            // 打开第一个文件的读取流。
            await using var stream = await files[0].OpenReadAsync();
            using var streamReader = new StreamReader(stream);
            // 将文件的所有内容作为文本读取。
            var fileContent = await streamReader.ReadToEndAsync();
        }
    }

    private async void fontfileBrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        // 从当前控件获取 TopLevel。或者，您也可以使用 Window 引用。
        var topLevel = TopLevel.GetTopLevel(this);


        // 启动异步操作以打开对话框。
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "打开ttf/otf字体文件……",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("TrueType字体文件") { Patterns = new[] { "*.ttf" } },
                new FilePickerFileType("OpenType字体文件") { Patterns = new[] { "*.otf" } }
            }
        });

        if (files.Count >= 1)
        {
            fontfileTextBox.Text = files[0].TryGetLocalPath();
        }
    }
    private async void outDirBrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        // 从当前控件获取 TopLevel。或者，您也可以使用 Window 引用。
        var topLevel = TopLevel.GetTopLevel(this);


        // 启动异步操作以打开对话框。
        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "打开输出文件夹……",
            AllowMultiple = false
        });

        if (folders.Count >= 1)
        {
            outDirTextBox.Text = folders[0].TryGetLocalPath();
        }
    }

    private async void packPngBrowseButton_Click(object? sender, RoutedEventArgs e)
    {
        // 从当前控件获取 TopLevel。或者，您也可以使用 Window 引用。
        var topLevel = TopLevel.GetTopLevel(this);


        // 启动异步操作以打开对话框。
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "打开png图片文件……",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("png图片文件") { Patterns = new[] { "*.png" } }
            }
        });

        if (files.Count >= 1)
        {
            packPngTextBox.Text = files[0].TryGetLocalPath();
        }
    }
}