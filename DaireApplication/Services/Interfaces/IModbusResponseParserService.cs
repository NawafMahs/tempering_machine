using System.Collections.Generic;

namespace DaireApplication.Services.Interfaces;

public interface IModbusResponseParserService
{
    List<ushort> ParseInputValues(byte[] response);
    IReadOnlyList<bool> ConvertToBitList(int value);
    bool TryParseInputResponse(
       byte[] response,
       out List<ushort> inputValues,
       out List<bool> brdFlags,
       out List<bool> inputBits);
}
