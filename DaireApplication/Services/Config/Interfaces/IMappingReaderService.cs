using DaireApplication.DataBase;
using System.Collections.Generic;

namespace DaireApplication.Services.Config.Interfaces;

public interface IMappingReaderService
{
    List<Mapping> Mappings { get; set; }
    List<Mapping> ReadMappings();
    Mapping? ReadMappingById(string id);
    bool AddMapping(Mapping data);
    bool DeleteMapping(string id);
    bool UpdateMapping(Mapping updatedMapping);
    bool DeleteBitNumber(int id, int bitNumber);
    int GetMaxId();
}
