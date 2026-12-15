using System.Globalization;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using FesticalDoomsday.Client.Backend;
using FesticalDoomsday.Client.Services;

namespace FesticalDoomsday.Client.Views;

internal sealed record BulkTransportRequest(ulong TargetPlayerId, uint ResourceSubType);

internal sealed class BulkTransportDialog : Window
{
    private readonly TextBox _targetId = new() { Watermark = Localizer.Instance["TransportReceiverId"], MinWidth = 250 };
    private readonly ComboBox _resource = new() { MinWidth = 250 };
    private readonly TextBlock _error = new() { Foreground = Brushes.IndianRed, TextWrapping = TextWrapping.Wrap };

    private BulkTransportDialog()
    {
        Title = Localizer.Instance["BulkTransportTitle"];
        Width = 420;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;

        _resource.Items.Add(Localizer.Instance["FoodLabel"]);
        _resource.Items.Add(Localizer.Instance["WoodLabel"]);
        _resource.Items.Add(Localizer.Instance["SteelLabel"]);
        _resource.Items.Add(Localizer.Instance["OilLabel"]);
        _resource.SelectedIndex = 0;

        var content = new StackPanel { Spacing = 12, Margin = new Avalonia.Thickness(22) };
        content.Children.Add(new TextBlock
        {
            Text = Localizer.Instance["BulkTransportDescription"],
            TextWrapping = TextWrapping.Wrap
        });
        content.Children.Add(_targetId);
        content.Children.Add(_resource);
        content.Children.Add(_error);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        var cancel = new Button { Content = Localizer.Instance["DialogCancel"] };
        cancel.Click += (_, _) => Close(null);
        var send = new Button { Content = Localizer.Instance["BulkTransportSend"], Classes = { "primary" } };
        send.Click += (_, _) => Submit();
        buttons.Children.Add(cancel);
        buttons.Children.Add(send);
        content.Children.Add(buttons);
        Content = content;
    }

    public static Task<BulkTransportRequest?> ShowAsync(Window owner) =>
        new BulkTransportDialog().ShowDialog<BulkTransportRequest?>(owner);

    private void Submit()
    {
        if (!ulong.TryParse(_targetId.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var playerId) || playerId == 0)
        {
            _error.Text = Localizer.Instance["BulkTransportInvalidTarget"];
            return;
        }

        var subtype = _resource.SelectedIndex switch
        {
            1 => Protocol.WoodSubType,
            2 => Protocol.SteelSubType,
            3 => Protocol.OilSubType,
            _ => Protocol.FoodSubType
        };
        Close(new BulkTransportRequest(playerId, subtype));
    }
}
