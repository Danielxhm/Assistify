using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AntdUI;
using System.ComponentModel.DataAnnotations.Schema; // Para [NotMapped]
using System.Runtime.CompilerServices;
using System.ComponentModel;

namespace Assistify.Modelos
{
    public partial class TicketsSoporte : INotifyPropertyChanged
    {
        // [NotMapped] es importante. 
        // Le dice a EF Core que ignore esta propiedad
        // y no intente guardarla en la base de datos.

        // --- Implementación de INotifyPropertyChanged ---

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        [NotMapped]
        private bool _estaSeleccionado = false; // Variable privada

        [NotMapped]
        public bool EstaSeleccionado
        {
            get => _estaSeleccionado;
            set
            {
                if (_estaSeleccionado == value) return;
                _estaSeleccionado = value;
                OnPropertyChanged(); // Notifica a la UI que el valor cambió
            }
        }
        [NotMapped]
        public CellBadge EstadoBadge
        {
            get
            {
                
                string estadoLimpio = (this.Estado ?? "").Trim().ToUpper();

                
                TState estado_state = estadoLimpio switch
                {
                    "ABIERTO" => TState.Processing,
                    "CERRADO" => TState.Error,        
                    "EN PROGRESO" => TState.Processing,
                    "ERROR" => TState.Error,
                    _ => TState.Default
                };

                
                return new CellBadge(estado_state, this.Estado);
            }
        }
        [NotMapped]
        public CellLink[] Adjuntos
        {
            get
            {
               
                return new CellLink[] {
                    new CellButton("download", "Descargar", TTypeMini.Success)
                        .SetIcon("DownloadOutlined") 
                };
            }
        }

        [NotMapped]
        public CellLink[] Acciones
        {
            get
            {
                
                return new CellLink[] {
                    new CellButton("cerrar", "Cerrar", TTypeMini.Primary),
                    new CellButton("borrar", "Borrar", TTypeMini.Error)
                };
            }
        }

 
    
    }
    public partial class HistorialAccione
    {
        // IMPORTANTE:
        // [NotMapped] le dice a Entity Framework que esta propiedad
        // es solo para la interfaz (UI) y que NO intente
        // guardarla en la base de datos.
        [NotMapped]
        public bool EstaSeleccionado { get; set; } = false;
    }

    public partial class Agente
    {
        [NotMapped]
        public Image? FotoDisplay { get; set; }

        [NotMapped]
        public CellImage? FotoCelda { get; set; }



        [NotMapped]
        public CellLink[] Acciones
        {
            get
            {
                return new CellLink[]
                {
            new CellButton("editar", "Editar", TTypeMini.Primary)
                .SetIcon("EditOutlined"),

            new CellButton("eliminar", "Eliminar", TTypeMini.Error)
                .SetIcon("DeleteOutlined")
                };
            }
        }

        

    }

    public partial class Usuario
    {
        [NotMapped]
        public CellLink[] AccionesUser
        {
            get
            {
                return new CellLink[]
                {
            new CellButton("editar", "Editar", TTypeMini.Primary)
                .SetIcon("EditOutlined"),
            new CellButton("eliminar", "Eliminar", TTypeMini.Error)
                .SetIcon("DeleteOutlined")
          
                };
          
            }
        }
    }








}
