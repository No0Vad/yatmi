using System.Collections.Generic;
using System.Text;
using Yatmi.Entities;
using Yatmi.Enum;

namespace Yatmi;

internal static class Helper
{
    /// <summary>
    /// Helper for transforming the Twitch SubPlan values to <see cref="SubPlanTypes"/>
    /// </summary>
    public static SubPlanTypes GetSubPlanType(string subPlan)
    {
        return subPlan switch
        {
            "1000" => SubPlanTypes.Tier1,
            "2000" => SubPlanTypes.Tier2,
            "3000" => SubPlanTypes.Tier3,
            "Prime" => SubPlanTypes.Prime,
            _ => SubPlanTypes.Unknown
        };
    }


    /// <summary>
    /// Helper for returning a string from a bytes array
    /// </summary>
    /// <param name="bytes">The bytes to convert to a string</param>
    public static string GetString(byte[] bytes) => Encoding.UTF8.GetString(bytes);


    /// <summary>
    /// Helper for returning a bytes array from strings
    /// </summary>
    /// <param name="str">The string to convert to a bytes array</param>
    public static byte[] GetBytes(string str) => Encoding.UTF8.GetBytes(str);


    /// <summary>
    /// Helper for getting all the values of a ranged tag (tag-name-0, tag-name-1 etc)
    /// </summary>
    public static IReadOnlyList<string> GetRangedTagValues(string tagName, Tags tags)
    {
        var values = new List<string>();

        for (int i = 0; i < 25; i++) // Upper limit
        {
            var value = tags.GetStringValue($"{tagName}-{i}");
            if (string.IsNullOrEmpty(value))
            {
                break;
            }

            values.Add(value);
        }

        return values.AsReadOnly();
    }
}