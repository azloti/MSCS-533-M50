using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using Microsoft.Maui.Controls.Maps;
using System.Timers;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Controls;
using MauiApp1.Services;
using MauiApp1.Models;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		_databaseService = new DatabaseService();
	}

	// Timer to save location every 5 seconds
	private System.Timers.Timer _locationTimer;
	// Database service to save locations
	private DatabaseService _databaseService;


	// OnAppearing method to initialize the page
	protected override async void OnAppearing()
	{
		base.OnAppearing();

		try
		{
			// Request location permission in case we don't have it
			var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

			if (status != PermissionStatus.Granted)
			{
				// Error message to the user
				await DisplayAlert("Location Permission", "Location permission is required to show your location on the map.", "OK");
			}
			else
			{
				// Load existing location heatmap
				await LoadHeatmap();

				// Start timer to save location every 5 seconds
				StartTrackLocation();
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

	private void StartTrackLocation()
	{
		_locationTimer = new System.Timers.Timer(5000); // 5 second intervals
		_locationTimer.Elapsed += async (sender, e) =>
		{
			try
			{
				// Get current location
				var location = await Geolocation.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));

				if (location != null)
				{
					// Save location to database
					_databaseService.SaveLocation(location.Latitude, location.Longitude);

					// Center map on current location
					var mapSpan = new MapSpan(location, 0.01, 0.01);
					MainThread.BeginInvokeOnMainThread(() =>
					{
						MyMap.MoveToRegion(mapSpan);
					});

					// Reload heatmap to show the new location
					await LoadHeatmap();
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

	private async Task LoadHeatmap()
	{
		try
		{
			// Clear existing map elements
			MainThread.BeginInvokeOnMainThread(() =>
			{
				MyMap.MapElements.Clear();
			});

			// Get all saved locations
			var locations = _databaseService.GetAllLocations();

			if (locations.Count == 0)
				return;

			// Create heatmap effect
			MainThread.BeginInvokeOnMainThread(() =>
			{
				// Draw circles at each location for heatmap effect
				foreach (var locationData in locations)
				{
					var circle = new Circle
					{
						Center = new Location(locationData.Latitude, locationData.Longitude),
						Radius = Distance.FromKilometers(0.03), 
						FillColor = Color.FromRgba(255, 0, 0, 100) // Very transparent red fill
					};

					MyMap.MapElements.Add(circle);
				}
			});
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error loading location heatmap: {ex.Message}");
		}
	}

	// When the button is clicked -> clear the database
	private async void OnClearDatabaseClicked(object sender, EventArgs e)
	{
		try
		{
				_databaseService.ClearAllLocations();
				await LoadHeatmap(); // Reload to clear heatmap from map
				await DisplayAlert("Success", "Database cleared successfully!", "OK");
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Failed to clear database: {ex.Message}", "OK");
		}
	}
}
