# Aplicação de Monitorização de Conectividade RNT-EP

## Visão Geral

Esta aplicação WPF em C# .NET 8 foi desenvolvida para monitorizar em tempo real a conectividade de equipamentos de rede (gateways, servidores, RTUs, HMI, PCs de engenharia) distribuídos por várias subestações da RNT-EP.

## Funcionalidades

- **Monitorização contínua**: Verifica a conectividade de dispositivos via ping ICMP
- **Interface gráfica moderna**: Tabela em tempo real com estados dos equipamentos
- **Atualização automática**: Atualiza os estados sem necessidade de refresh manual
- **Sistema de cores intuitivo**:
  - 🟢 Verde → Estado OK (dispositivo responde ao ping)
  - 🔴 Vermelho → Falha (dispositivo não responde ao ping)
  - 🟠 Laranja → Avariado/Não pinga (estado forçado/manual)
- **Filtros e ordenação**: Filtragem por subestação e estado, com ordenação automática
- **Contadores em tempo real**: Contagem de dispositivos online vs offline
- **Detalhes de monitorização**: Tempo de resposta e timestamp da última verificação

## Arquitetura

A aplicação segue uma arquitetura em camadas:

- **Models**: Contém a classe `NetworkDevice` com propriedades para representar cada dispositivo de rede
- **Services**: 
  - `PingService`: Responsável por executar os pings ICMP
  - `NetworkMonitorService`: Gerencia o processo de monitorização em background
- **UI**: Interface WPF com DataGrid para exibição dos dispositivos

## Configurações

- **Intervalo de monitorização**: Configurável entre 5, 10, 30 ou 60 segundos
- **Dispositivos monitorizados**: 37 equipamentos nas subestações da RNT-EP
- **Timeout de ping**: 4 segundos

## Dispositivos Monitorizados

A aplicação inicia com a seguinte lista de equipamentos:



## Sugestões de Evolução

1. **Persistência de dados**: Integração com base de dados para armazenar histórico de estados
2. **Sistema de alertas**: Notificações por email, log ou SNMP quando dispositivos ficam offline
3. **Dashboard web**: API REST para integração com dashboard web
4. **Mapa de rede**: Visualização geográfica dos dispositivos
5. **Relatórios**: Geração de relatórios de disponibilidade
6. **Autenticação**: Controle de acesso à aplicação
7. **Configurações personalizáveis**: Arquivo de configuração para dispositivos e intervalos

## Requisitos

- .NET 8.0 ou superior
- Windows (devido ao uso de WPF)
- Permissões de rede para executar pings ICMP

## Como Executar

```bash
dotnet run --project AIES.Monitor.csproj
```

Ou construa e execute:

```bash
dotnet build
dotnet run
```