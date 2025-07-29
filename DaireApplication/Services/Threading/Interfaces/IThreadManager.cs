using DaireApplication.Views;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services.Threading.Interfaces;

public interface IThreadManager
{
    void StartAll(MainWindow context);
    Task StopAllAsync();
}