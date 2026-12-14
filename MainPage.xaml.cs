using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using PM2E330074;

namespace PM2E330074
{
    public partial class MainPage : ContentPage
    {
        List<Sucursal> sucursales = new List<Sucursal>
        {
            new Sucursal("Tegucigalpa", 14.0723, -87.1921),
            new Sucursal("Juticalpa", 14.6667, -86.2167),
            new Sucursal("Catacamas", 14.8333, -85.8833)
        };

        Location ultimaUbicacion;

        public MainPage()
        {
            InitializeComponent();

            MostrarSucursales();

            var juticalpa = sucursales.First(s => s.Nombre == "Juticalpa");
            ultimaUbicacion = juticalpa.Ubicacion;

            mapa.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    juticalpa.Ubicacion,
                    Distance.FromKilometers(80)
                )
            );
        }

        private void MostrarSucursales()
        {
            foreach (var sucursal in sucursales)
            {
                mapa.Pins.Add(new Pin
                {
                    Label = sucursal.Nombre,
                    Location = sucursal.Ubicacion,
                    Type = PinType.Place
                });
            }
        }

        private async void OnUbicacion_Clicked(object sender, EventArgs e)
        {
            try
            {
                var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (permiso != PermissionStatus.Granted)
                {
                    lblEstado.Text = "Permiso de ubicacion denegado.";
                    return;
                }

                var peticion = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)
                );

                Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

                if (ubicacion == null)
                {
                    lblEstado.Text = "Ubicacion no disponible (null).";
                    return;
                }

                ultimaUbicacion = ubicacion;

                mapa.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        ubicacion,
                        Distance.FromKilometers(1)
                    )
                );

                var pinAnterior = mapa.Pins.FirstOrDefault(
                    p => p.Label == "Estoy aqui"
                );

                if (pinAnterior != null)
                {
                    mapa.Pins.Remove(pinAnterior);
                }

                mapa.Pins.Add(new Pin
                {
                    Label = "Estoy aqui",
                    Location = ubicacion,
                    Type = PinType.Place
                });

                lblEstado.Text = $"Latitud: {ubicacion.Latitude:F4} | Longitud: {ubicacion.Longitude:F4}";}

            catch (FeatureNotEnabledException) { lblEstado.Text = "GPS apagado. Enciende la ubicacion."; }
            catch (FeatureNotSupportedException) { lblEstado.Text = "Equipo sin GPS o ubicacion no compatible."; }
            catch (PermissionException) { lblEstado.Text = "Permiso de ubicacion denegado."; }
            catch (Exception ex)
            
            {
                lblEstado.Text = "Error: " + ex.Message;
            }
        }

        private void MoverMapa(double kilometros)
        {
            mapa.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    ultimaUbicacion,
                    Distance.FromKilometers(kilometros)
                )
            );
        }

        private void OnAcercar_Clicked(object sender, EventArgs e)
        {
            MoverMapa(1);
        }

        private void OnAlejar_Clicked(object sender, EventArgs e)
        {
            MoverMapa(10);
        }

        private async void OnSucursal_Clicked(object sender, EventArgs e)
        {
            try
            {
                var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (permiso != PermissionStatus.Granted)
                {
                    lblEstado.Text = "Permiso de ubicacion denegado.";
                    return;
                }

                var peticion = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)
                );

                Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

                if (ubicacion == null)
                {
                    lblEstado.Text = "Ubicacion no disponible (null).";
                    return;
                }

                ultimaUbicacion = ubicacion;

                var cercana = sucursales
                    .Select(s => new
                    {
                        s.Nombre,
                        Distancia = Location.CalculateDistance(
                            ubicacion,
                            s.Ubicacion,
                            DistanceUnits.Kilometers
                        )
                    })

                    .OrderBy(s => s.Distancia)
                    .First();

                lblDistancia.Text = $"Mas cercana: {cercana.Nombre} a {cercana.Distancia:F1} km";

                if (cercana.Distancia <= 25)
                {
                    lblCobertura.Text = "Entrega gratis";
                    lblCobertura.BackgroundColor = Color.FromArgb("#DCFCE7");
                }
                else if (cercana.Distancia <= 100)
                {
                    lblCobertura.Text = "Entrega con costo";
                    lblCobertura.BackgroundColor = Color.FromArgb("#FEF3C7");
                }
                else
                {
                    lblCobertura.Text = "Fuera de cobertura";
                    lblCobertura.BackgroundColor = Color.FromArgb("#FEE2E2");
                }



                lblEstado.Text = $"Latitud: {ubicacion.Latitude:F4} | Longitud: {ubicacion.Longitude:F4}"; }
            catch (FeatureNotEnabledException) { lblEstado.Text = "GPS apagado. Enciende la ubicacion.";}
            catch (FeatureNotSupportedException) { lblEstado.Text = "Equipo sin GPS o ubicacion no compatible."; }
            catch (PermissionException) { lblEstado.Text = "Permiso de ubicacion denegado."; }
            catch (Exception ex)
            {
                lblEstado.Text = "Error: " + ex.Message;
            }
        }
    }
}

//La distancia que recorre la aplicacion no es la misma que recorreria un repartidor
//porque la aplicación calcula la distancia en linea recta entre mi ubicacion y la sucursal.
//Y el repartidor tiene que recorrer las calles y carreteras para poder llegar, por lo que el recorrido sería mas largo.
