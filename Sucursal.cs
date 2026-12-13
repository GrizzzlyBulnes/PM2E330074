using System;
using System.Collections.Generic;
using System.Text;

namespace PM2E330074
{
        public class Sucursal
        {
            public string Nombre { get; set; }
            public Location Ubicacion { get; set; }

            public Sucursal(string nombre, double latitud, double longitud)
            {
                Nombre = nombre;
                Ubicacion = new Location(latitud, longitud);
            }
        }
    }
