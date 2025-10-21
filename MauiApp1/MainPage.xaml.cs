using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using System.Timers;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Controls;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private System.Timers.Timer _locationTimer;

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		try
		{
			// Request location permission
			var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

			if (status != PermissionStatus.Granted)
			{
				await DisplayAlert("Location Permission", "Location permission is required to show your location on the map.", "OK");
			}
			else
			{
				// Ensure IsShowingUser is set
				MyMap.IsShowingUser = true;

				// Start timer to center on user location every second
				StartLocationCenteringTimer();
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Failed to initialize location services: {ex.Message}", "OK");
		}
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();

		// Stop the timer when page disappears
		_locationTimer?.Stop();
		_locationTimer?.Dispose();
	}

	private void StartLocationCenteringTimer()
	{
		_locationTimer = new System.Timers.Timer(1000); // 1 second intervals
		_locationTimer.Elapsed += async (sender, e) =>
		{
			try
			{
				// Get current location
				var location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

				if (location != null)
				{
					// Center map on current location
					var mapSpan = new MapSpan(location, 0.01, 0.01);
					MainThread.BeginInvokeOnMainThread(() =>
					{
						MyMap.MoveToRegion(mapSpan);
					});
				}
			}
			catch (Exception ex)
			{
				// Silently handle location errors to avoid spamming the user
				System.Diagnostics.Debug.WriteLine($"Location update error: {ex.Message}");
			}
		};
		_locationTimer.Start();
	}
}
