using System.Text;

namespace MauiGps;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLocateClicked(object? sender, EventArgs e)
    {
        LocateButton.IsEnabled = false;
        Busy.IsRunning = true;

        try
        {
            PermissionStatus status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                ResultLabel.Text = "Location permission was denied.";
                return;
            }

            GeolocationRequest request = new(GeolocationAccuracy.Best, TimeSpan.FromSeconds(15));
            Location? location = await Geolocation.Default.GetLocationAsync(request);

            ResultLabel.Text = location is null ? "Unable to determine location." : Format(location);
        }
        catch (FeatureNotSupportedException)
        {
            ResultLabel.Text = "GPS is not supported on this device.";
        }
        catch (FeatureNotEnabledException)
        {
            ResultLabel.Text = "Location services are turned off.";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = $"Error: {ex.Message}";
        }
        finally
        {
            Busy.IsRunning = false;
            LocateButton.IsEnabled = true;
        }
    }

    private static string Format(Location location)
    {
        StringBuilder builder = new();
        builder.AppendLine($"Latitude: {location.Latitude}");
        builder.AppendLine($"Longitude: {location.Longitude}");
        builder.AppendLine($"Altitude: {location.Altitude?.ToString() ?? "n/a"} m");
        builder.AppendLine($"Accuracy: {location.Accuracy?.ToString() ?? "n/a"} m");
        builder.AppendLine($"Speed: {location.Speed?.ToString() ?? "n/a"} m/s");
        builder.AppendLine($"Course: {location.Course?.ToString() ?? "n/a"}°");
        builder.AppendLine($"Timestamp: {location.Timestamp:u}");
        return builder.ToString();
    }
}
