using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AIES.Monitor.Models
{
    public class NetworkDevice : INotifyPropertyChanged
    {
        private DeviceStatus _status;
        private DateTime _lastChecked;
        private int _responseTime;
        private string _statusDescription;

        public int Number { get; set; }
        public string Substation { get; set; }
        public string DeviceName { get; set; }
        public string IpAddress { get; set; }

        public DeviceStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StatusColor));
                    OnPropertyChanged(nameof(StatusDisplay));
                    StatusDescription = GetStatusDescription(value);
                }
            }
        }

        public string StatusDisplay => Status.ToString();

        public string StatusColor
        {
            get
            {
                return Status switch
                {
                    DeviceStatus.OK => "Green",
                    DeviceStatus.Failure => "Red",
                    DeviceStatus.Malfunction => "Orange",
                    _ => "Gray"
                };
            }
        }

        public DateTime LastChecked
        {
            get => _lastChecked;
            set
            {
                if (_lastChecked != value)
                {
                    _lastChecked = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ResponseTime
        {
            get => _responseTime;
            set
            {
                if (_responseTime != value)
                {
                    _responseTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusDescription
        {
            get => _statusDescription;
            private set
            {
                if (_statusDescription != value)
                {
                    _statusDescription = value;
                    OnPropertyChanged();
                }
            }
        }

        private string GetStatusDescription(DeviceStatus status)
        {
            return status switch
            {
                DeviceStatus.OK => "Conectado",
                DeviceStatus.Failure => "Falha na Conexão",
                DeviceStatus.Malfunction => "Avariado/Não Pinga",
                _ => "Desconhecido"
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public enum DeviceStatus
    {
        OK,
        Failure,
        Malfunction
    }
}