using Z21Client.Models;
using Z21Dashboard.Helpers;
using Z21Dashboard.Resources.Localization;

namespace Z21Dashboard.LocomotiveDecoders.Models;

/// <summary>
/// Holds the state of each CV.
/// As a CV in some cases is not just a simple number, the value must be handled
/// as bits. Some CV consist of several flags, and must be handled as such.
/// </summary>
public class CvState
{
    /// <summary>
    /// Array that keeps track of each bit in the CV (0-7).
    /// null = Unknown/no change to make
    /// true = 1
    /// false = 0
    /// </summary>
    public bool?[] Bits
    {
        get;
        set
        {
            field = value;
            IsChanged = true;
        }
    } = new bool?[8];

    /// <summary>
    /// Flag that indicates if the CV value has been changed since it was loaded or
    /// since the last ClearChanged() call.
    /// </summary>
    public bool IsChanged { get; private set; } = false;

    /// <summary>
    /// Dummy property to work as anchor for Blazor validation routine. 
    /// </summary>
    public byte? Value
    {
        get
        {
            return GetWholeValue(); 
        }
        set
        {
        }
    }

    /// <summary>
    /// Patches a value field (input) with the bits that are set in the Bits array.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public byte? PatchWithWholeValue(byte value)
    {
        byte tempValue = value;

        for (int i = 0; i < 8; i++)
        {
            if (Bits[i] == true)
            {
                tempValue |= (byte)(1 << i);
            }
            else if (Bits[i] == false)
            {
                tempValue &= (byte)~(1 << i);
            }
        }

        return tempValue;
    }

    /// <summary>
    /// Sets a bit.value in the current CV.
    /// </summary>
    public Result SetBit(Bits bit, bool? value)
    {
        if (bit is < Z21Client.Models.Bits.Zero or
            > Z21Client.Models.Bits.Seven)
        {
            // "Input bit {0} must not be in range '{1}' to '{2}'"
            return Result.Failure(string.Format(SharedResources.BitOutOfRange, bit, Z21Client.Models.Bits.Zero, Z21Client.Models.Bits.Seven));
        }

        if (Bits[(ushort)bit] != value)
        {
            Bits[(ushort)bit] = value;
            IsChanged = true;
        }

        return Result.Success();
    }

    /// <summary>
    /// Gets a specific bit from the current CV.
    /// </summary>
    /// <param name="bit"></param>
    /// <returns></returns>
    public bool? GetBit(Bits bit)
    {
        return Bits[(ushort)bit];
    }

    /// <summary>
    /// Calculates the 'whole' value of the CV by looking at each bit in the defined bit range
    /// for the value (e.g. CV 19, bits 0 - 6 and bit 7 is a direction flag). If any of the bits
    /// in the range is null, null is returned, indicating that the whole value cannot be determined
    /// (e.g. because not all bits have been set or loaded).
    /// </summary>
    /// <returns></returns>
    public byte? GetWholeValue()
    {
        int result = 0;

        bool atLeastOneBitSet = false;

        for (int i = 0; i < 8; i++)
        {
            if (Bits[i] is true)
            {
                result |= (1 << i);
                atLeastOneBitSet = true;
            }
            else if (Bits[i] is false)
            {
                atLeastOneBitSet = true;
            }
        }

        if (atLeastOneBitSet)
        {
            return (byte?)result;
        }
        return null;
    }

    /// <summary>
    /// Calculates the CV value based on a specific bit range.
    /// If any of the bits are null, null is returned, indicating
    /// that the value cannot be determined.
    /// </summary>
    /// <param name="fromBit"></param>
    /// <param name="toBit"></param>
    /// <returns></returns>
    public byte? GetValueInBitRange(Bits fromBit, Bits toBit)
    {
        int result = 0;

        int bitCount = (int)toBit - (int)fromBit + 1;

        bool atLeastOneBitSet = false;

        for (int i = 0; i < bitCount; i++)
        {
            if (Bits[(int)fromBit + i] is true)
            {
                result |= (1 << i);
                atLeastOneBitSet = true;
            }
            else if (Bits[(int)fromBit + i] is false)
            {
                atLeastOneBitSet = true;
            }
        }

        if (atLeastOneBitSet)
        {
            return (byte?)result;
        }
        return null;
    }

    /// <summary>
    /// Checks if any of the 8 bit is null. That is the signal
    /// that the CV is bit based and we must set the value in
    /// the decoder by bit, not a whole value.
    /// </summary>
    /// <returns>True if at least one bit is null (not set)</returns>
    public bool AnyBitNotSet()
    {
        return Bits.Any(x => x is null);
    }

    /// <summary>
    /// Sets the whole cv value, not looking at each bit.
    /// </summary>
    /// <param name="wholeValue"></param>
    public void SetWholeValue(byte? wholeValue)
    {
        for (int i = 0; i < 8; i++)
        {
            // Take bit 'i' from value (LSB first)
            bool? bit = null;
            var bit2 = (wholeValue >> i) & 1;
            if (bit2 is not null)
            {
                bit = ((wholeValue >> i) & 1) == 1;
            }

            // Place correctly in the array.
            if (Bits[i] != bit)
            {
                IsChanged = true;
            }
            Bits[i] = bit;
        }
    }

    /// <summary>
    /// Sets the value of the specified bit range.
    /// </summary>
    /// <param name="bitRange">The bit range to update.</param>
    /// <param name="value">The value to assign, or null.</param>
    /// <returns>The result of the operation.</returns>
    public Result SetValueInBitRange(CvBitRange bitRange, byte? value)
    {
        return SetValueInBitRange(value, bitRange.Bit, bitRange.BitTo ?? bitRange.Bit);
    }

    /// <summary>
    /// Sets the value of the CV in a specific bit range and synchronizes the individual bits.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="fromBit"></param>
    /// <param name="toBit"></param>
    /// <returns></returns>
    public Result SetValueInBitRange(byte? value, Bits fromBit, Bits toBit)
    {
        int bitCount = (int)toBit - (int)fromBit + 1;
        if (value is not null && (value < 0 || value > (1 << bitCount) - 1))
        {
            // "Value must be between {0} and {1}"
            return Result.Failure(string.Format(SharedResources.ValueOutOfRange, 0, (1 << bitCount) - 1));
        }
        for (int i = 0; i < bitCount; i++)
        {
            bool? bit = null;
            // Take bit 'i' from value (LSB first)
            var bit2 = ((value >> i) & 1);
            if (bit2 is not null)
            {
                bit = bit2 == 1;
            }
            // Place it correctly in the array
            Bits[(int)fromBit + i] = bit;
        }
        IsChanged = true;
        return Result.Success();
    }

    /// <summary>
    /// Clears the 'IsChanged' flag for this CV.
    /// </summary>
    public void ClearChanged()
    {
        IsChanged = false;
    }
}
