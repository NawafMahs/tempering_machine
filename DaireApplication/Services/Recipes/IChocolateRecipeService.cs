using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DaireApplication.Services.Recipes;

public interface IChocolateRecipeService
{
    void ApplyRecipe(Recipe recipe);
}
public interface IUIUpdater
{
    void UpdateFooterDateTime(DateTime now);
    void ShowError(string message);
    void UpdateSensorValues(byte[] inputValues);
    void ShowPortNotFoundError();
    void ShowPortConnected();
    void ShowPortNotConnected();
    void PostUiUpdate(Action action);
}
public interface IErrorService
{
    void CheckVoltage(byte[] inputValues);
    void CheckFrequency(byte[] inputValues);
    void CheckExternalPower(List<bool> flags);
    void CheckMissingPhase(List<bool> flags);

}
public interface IModBusMaster
{
    Task<byte[]> ReadInputRegisters(ushort startAddress, ushort count);
    Task<byte[]> WriteMultipleRegisters(ushort startAddress, float[] values);
}
