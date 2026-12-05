namespace AdventOfCode.Y2026.Day02;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Fulminating Farmland")]
class Solution : Solver {

    public object PartOne(string input) {
        var roygbv = "roygbv";
        var currentIndex = 1;
        var distanceTraveled = 0;
        while (input.Length > 0) {
            if (input[0] == roygbv[currentIndex]) {
                input = input.Substring(1);
            }
            if (++currentIndex > roygbv.Length - 1) {
                currentIndex = 0;
            }
            distanceTraveled++;
        }
        return distanceTraveled;
    }

    public object PartTwo(string input) {
        var colorGroups = from color in input.ToList() group color by color into colorGroup select colorGroup;
        var colorCounts = new Dictionary<char, int>();
        foreach (var colorGroup in colorGroups) {
            colorCounts.Add(colorGroup.Key, colorGroup.Count());
        }

        var rvbgyo = "rvbgyo";
        var distanceTraveled = 0;
        var currentColor = 'r';
        foreach (var color in rvbgyo) {
            var currentCount = colorCounts.GetValueOrDefault(color, 0);
            if (currentCount > 1) {
                distanceTraveled = distanceTraveled + CalculateColorDistance(currentColor, color);
                currentColor = color;
                distanceTraveled = distanceTraveled + (--currentCount * CalculateColorDistance(currentColor, color));
            } else if (currentCount == 1) {
                distanceTraveled = distanceTraveled + CalculateColorDistance(currentColor, color);
                currentColor = color;
            }
        }

        return distanceTraveled;
    }

    private int CalculateColorDistance(char startColor, char endColor) {
        var roygbv = "roygbv";
        var colorDistance = 1;
        var currentIndex = roygbv.IndexOf(startColor) + 1;
        if (currentIndex > roygbv.Length - 1) currentIndex = 0;
        while (roygbv[currentIndex] != endColor) {
            colorDistance++;
            if (++currentIndex > roygbv.Length - 1) currentIndex = 0;
        }
        return colorDistance;
    }
    
}
