using DaireApplication.Services.Errors;
using DaireApplication.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DaireApplication.Services.Grid;

public class GridErrorCheckerService : IGridErrorCheckerService
{
    private readonly IErrorSettingsProvider _errorSettingsProvider;

    public GridErrorCheckerService(IErrorSettingsProvider errorSettingsProvider)
    {
        _errorSettingsProvider = errorSettingsProvider;
    }

    public void CheckErrors(List<int> inputValues, List<bool> brdFlags, List<Error> errors)
    {
        var settings = _errorSettingsProvider.GetErrorSettings();

        // Complex flags
        CheckGridVoltageErrors(errors, inputValues);
        CheckGridFrequencyErrors(errors, inputValues[17], settings.GridFreq);
        CheckBitFlagError(errors, brdFlags[3], Error.GridCondition.NoExternalPower);
        CheckBitFlagError(errors, brdFlags[5], Error.GridCondition.MissingPhase, true, settings.PhaseNumber);
        CheckBitFlagError(errors, brdFlags[4], Error.GridCondition.PhaseSequence, true, settings.PhaseNumber);

        // Simple flags (new)
        CheckSimpleBitFlagErrors(errors, brdFlags);
    }
    private void CheckGridVoltageErrors(List<Error> errors, List<int> inputValues)
    {
        double highThreshold = 220 * 1.1; // 242V
        double lowThreshold = 220 * 0.9;  // 198V

        // Check for high grid voltage
        bool isHigh = inputValues[2] > highThreshold || inputValues[3] > highThreshold || inputValues[4] > highThreshold;
        UpdateError(errors, Error.GridCondition.GridVACHigh, isHigh);

        // Check for low grid voltage
        bool isLow = inputValues[2] < lowThreshold || inputValues[3] < lowThreshold || inputValues[4] < lowThreshold;
        UpdateError(errors, Error.GridCondition.GridVACLow, isLow);

        // Additional check for Grid Frequency: Ensure it doesn't exceed a certain range
        int gridFrequency = inputValues[17]; // Adjust index based on your system
        double maxFrequencyThreshold = 60;  // Maximum expected frequency, change as needed
        if (gridFrequency > maxFrequencyThreshold * 1.1)
        {
            // Handle high frequency error
            UpdateError(errors, Error.GridCondition.GridFrequencyHigh, true);
        }
        else
        {
            // Clear or set error if frequency is normal
            UpdateError(errors, Error.GridCondition.GridFrequencyHigh, false);
        }
    }


    private void CheckGridFrequencyErrors(List<Error> errors, int value, double baseFrequency)
    {
        // For frequency checking, we use the actual frequency value (inputValues[17])
        // Base frequency is typically 50Hz or 60Hz
        double highThreshold = baseFrequency * 1.1; // 10% above base frequency
        double lowThreshold = baseFrequency * 0.9;  // 10% below base frequency
        
        UpdateError(errors, Error.GridCondition.GridFrequencyHigh, value > highThreshold);
        UpdateError(errors, Error.GridCondition.GridFrequencyLow, value < lowThreshold);
    }

    private void CheckBitFlagError(List<Error> errors, bool flag, Error.GridCondition condition, bool requirePhase3 = false, int currentPhase = 0)
    {
        if (!requirePhase3 || currentPhase == 3)
        {
            UpdateError(errors, condition, flag);
        }
    }

    private void UpdateError(List<Error> errors, Error.GridCondition condition, bool shouldAdd)
    {
        var existing = errors.FirstOrDefault(e => e.Condition == condition);
        if (shouldAdd)
        {
            if (existing is null)
            {
                errors.Add(new Error
                {
                    errorDate = DateTime.Now,
                    Condition = condition
                });
            }
        }
        else
        {
            if (existing is { })
            {
                existing.isDeleted = true;
            }
        }
    }

    private void CheckSimpleBitFlagErrors(List<Error> errors, List<bool> brdFlags)
    {
        // Map each flag index to its corresponding error condition
        var conditions = new Dictionary<int, Error.GridCondition>
    {
        { 1, Error.GridCondition.ComPort1 },    // brdFlags[1]
        { 2, Error.GridCondition.ComPort2 },    // brdFlags[2]
        { 6, Error.GridCondition.HiCurrNeut },  // brdFlags[6]
        { 7, Error.GridCondition.HiCurrMot1 },  // brdFlags[7]
        { 8, Error.GridCondition.HiCurrMot2 },  // brdFlags[8]
    };

        // Loop through each mapping
        foreach (var kvp in conditions)
        {
            bool flag = brdFlags[kvp.Key];              // Read the flag (true/false)
            var condition = kvp.Value;                  // Get the corresponding error condition

            UpdateError(errors, condition, flag);       // Update the error list based on flag
        }
    }
}
