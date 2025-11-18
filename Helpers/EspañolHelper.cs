using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assistify.Helpers
{
    internal class EspañolHelper : AntdUI.ILocalization
    {
        public string GetLocalizedString(string key)
        {
            switch (key)
            {
                // --- Identificación ---
                case "ID":
                    return "es-ES"; // 2. Identificamos nuestro idioma

                // --- Botones Comunes (DatePicker, Filtros, etc.) ---
                case "Cancel":
                    return "Cancelar";
                case "OK":
                    return "Aceptar";
                case "Now":
                    return "Ahora";
                case "ToDay":
                    return "Hoy";
                case "NoData":
                    return "Sin datos";

                // --- Paginación ---
                case "ItemsPerPage":
                    return "Por/Pág";

                // --- ¡¡Filtros de Tabla (Los más importantes)!! ---
                case "Filter.Clean":
                    return "Limpiar";
                case "Filter.Reset":       // Esta clave también la vi en tu primer código
                    return "Limpiar";
                case "Filter.ByView":
                    return "Por Vista";
                case "Filter.Auto":
                    return "Auto";
                case "Filter.DataSource":
                    return "Fuente";
                case "Filter.SelectAll":
                    return "(Seleccionar todo)";
                case "Filter.ClearAll":    // Clave que usamos en nuestro traductor
                    return "Limpiar todo";
                case "Filter.Blank":
                    return "(Vacíos)";
                case "Filter.Search":
                    return "Buscar";
                case "Filter.Width":
                    return "200";

                // --- Opciones de Filtro ---
                case "Filter.Equal":
                    return "Igual a";
                case "Filter.NotEqual":
                    return "No es igual a";
                case "Filter.Greater":
                    return "Mayor que";
                case "Filter.Less":
                    return "Menor que";
                case "Filter.Contain":
                    return "Contiene";
                case "Filter.NotContain":
                    return "No contiene";
                case "Filter.None":
                    return "Ninguno";

                // --- DatePicker (Calendario) ---
                // (Estas claves las añadí yo, basándome en mi intento anterior)
                case "DatePicker.Month":
                    return "Mes";
                case "DatePicker.Year":
                    return "Año";
                case "DatePicker.SelectTime":
                    return "Seleccionar hora";
                case "DatePicker.SelectDate":
                    return "Seleccionar fecha";
                case "DatePicker.Range.Start":
                    return "Fecha inicial";
                case "DatePicker.Range.End":
                    return "Fecha final";
                case "Time.Monday":
                    return "Lunes";
                case "Time.Tuesday":
                    return "Martes";
                case "Time.Wednesday":
                    return "Miércoles";
                case "Time.Thursday":
                    return "Jueves";
                case "Time.Friday":
                    return "Viernes";
                case "Time.Saturday":
                    return "Sábado";
                case "Time.Sunday":
                    return "Domingo";

                // --- Textos genéricos de Carga ---
                case "Loading":
                    return "CARGANDO";
                case "Processing":
                    return "Procesando";
                case "Loading2":
                    return "Cargando...";
                case "PleaseWait":
                    return "Por favor espere";

                // --- Resto de claves (son del demo, puedes dejarlas o traducirlas si las usas) ---
                // ... (dejamos el resto de claves del demo en inglés) ...
                case "General":
                    return "General";
                case "Layout":
                    return "Layout";
                // ... etc ...

                // --- Default (Importante) ---
                default:
                    // Esto imprimirá cualquier clave que nos falte en la
                    // ventana de "Salida" de Visual Studio, para que podamos añadirla.
                    Debug.WriteLine("Clave de localización faltante: " + key);
                    return null; // Devuelve null para que use el texto por defecto (chino)
            }
        }
    }
}
