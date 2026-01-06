using System;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows;
using AIES.Monitor.Models;

namespace AIES.Monitor
{
    public partial class DeviceDialog : Window
    {
        public NetworkDevice Device { get; private set; }
        
        private NetworkDevice _originalDevice;
        
        public DeviceDialog(NetworkDevice device = null)
        {
            InitializeComponent();
            
            if (device != null)
            {
                Title = "Editar Dispositivo";
                _originalDevice = device;
                NumberTextBox.Text = device.Number.ToString();
                SubstationTextBox.Text = device.Substation;
                DeviceNameTextBox.Text = device.DeviceName;
                IpAddressTextBox.Text = device.IpAddress;
                Device = device;
            }
            else
            {
                Title = "Adicionar Dispositivo";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInputs())
            {
                if (_originalDevice != null)
                {
                    // Atualizar o dispositivo existente
                    _originalDevice.Number = int.Parse(NumberTextBox.Text);
                    _originalDevice.Substation = SubstationTextBox.Text;
                    _originalDevice.DeviceName = DeviceNameTextBox.Text;
                    _originalDevice.IpAddress = IpAddressTextBox.Text;
                    Device = _originalDevice;
                }
                else
                {
                    // Criar novo dispositivo
                    Device = new NetworkDevice
                    {
                        Number = int.Parse(NumberTextBox.Text),
                        Substation = SubstationTextBox.Text,
                        DeviceName = DeviceNameTextBox.Text,
                        IpAddress = IpAddressTextBox.Text,
                        Status = DeviceStatus.Failure // Inicialmente "Falha" até a primeira verificação
                    };
                }
                
                DialogResult = true;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInputs()
        {
            // Validar número
            if (!int.TryParse(NumberTextBox.Text, out int number) || number < 0)
            {
                MessageBox.Show("Número inválido. Deve ser um número inteiro positivo.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                NumberTextBox.Focus();
                return false;
            }

            // Validar subestação
            if (string.IsNullOrWhiteSpace(SubstationTextBox.Text))
            {
                MessageBox.Show("Por favor, informe a subestação.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                SubstationTextBox.Focus();
                return false;
            }

            // Validar nome do dispositivo
            if (string.IsNullOrWhiteSpace(DeviceNameTextBox.Text))
            {
                MessageBox.Show("Por favor, informe o nome do dispositivo.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                DeviceNameTextBox.Focus();
                return false;
            }

            // Validar IP
            if (string.IsNullOrWhiteSpace(IpAddressTextBox.Text) || !IsValidIP(IpAddressTextBox.Text))
            {
                MessageBox.Show("Endereço IP inválido.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                IpAddressTextBox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidIP(string ipString)
        {
            if (string.IsNullOrWhiteSpace(ipString))
            {
                return false;
            }

            // Usar expressão regular para validar formato de IP
            string pattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            return Regex.IsMatch(ipString, pattern);
        }
    }
}