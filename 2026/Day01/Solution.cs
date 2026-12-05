namespace AdventOfCode.Y2026.Day01;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Dusty Shed")]
class Solution : Solver {

    public object PartOne(string input)
    {
        var idGroups = from stringId in input.Split('\n') let id = int.Parse(stringId) group id by id into idGroup orderby idGroup.Count() descending select idGroup;

        var idMultiplicativeSum = 1;
        for (var i = 0; i < 3; i++)
        {
            idMultiplicativeSum = idMultiplicativeSum * idGroups.ElementAt(i).Key;
        }
        return idMultiplicativeSum;
    }

    public object PartTwo(string input)
    {
        var idGroups = from stringId in input.Split('\n') let id = int.Parse(stringId) group id by id into idGroup orderby idGroup.Count() select idGroup;

        var idMultiplicativeSum = 1;
        for (var i = 0; i < 3; i++)
        {
            idMultiplicativeSum = idMultiplicativeSum * idGroups.ElementAt(i).Key;
        }

        return idMultiplicativeSum;
    }
}
