using DaireApplication.DataBase;
using System.IO.Ports;

namespace DaireApplication.Configurators;

public class SerialPortConfigurator
{
    public static void ConfigurePort(SerialPort port, ScreenTable screenData)
    {
        switch (screenData.parity)
        {
            case 0:
                port.Parity = Parity.None;
                break;
            case 1:
                port.Parity = Parity.Odd;
                break;
            case 2:
                port.Parity = Parity.Even;
                break;
            case 3:
                port.Parity = Parity.Mark;
                break;
            case 4:
                port.Parity = Parity.Space;
                break;
            default:
                port.Parity = Parity.None;
                break;
        }

        switch (screenData.stopBits)
        {
            case 2:
                port.StopBits = StopBits.Two;
                break;
            default:
                port.StopBits = StopBits.One;
                break;
        }

        port.DataBits = 8;
        port.Handshake = Handshake.None;
        port.DtrEnable = true;
    }
}