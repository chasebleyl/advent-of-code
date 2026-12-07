namespace AdventOfCode.Y2026.Day04;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Perilous Pier")]
class Solution : Solver {

    public object PartOne(string input) {
        
        var totalInstructionsCount = 0;

        foreach (var barcode in input.Split('\n') {
            totalInstructionsCount += calculateMinimumInstructions(barcode);
        }

        return totalInstructionsCount;
    }

    private int CalculateMinimumInstructions(string barcode) {
        var noQuestions = barcode.Replace("?", "");
        if (noQuestions.Length == 0) return 1;
        if (noQuestions.All(c => c == noQuestions[0])) return 1;

        // rgbrgbrgbr = 3
        // ?rv = 2
        // o??v???y = 5
        // ??bg?v?? = 4
        // ??b????? = 1
        // ??? = 1
        
        var evaluating = true;
        var requiredInstructions = 1;
        while (evaluating) {
            
            if (requiredInstructions ==
        }

        return requiredInstructions;
    }

    private bool AreSubstringsIdentical(string substring1, string substring2) {
        if (substring1.Length != substring2.Length) return false;

        string wildcard = "?";

        for (var i = 0; i < substring1.Length; i++) {
            if (
                substring1[i] != substring2[i]
                && (substring1[i] != wildcard || substring2[i] != wildcard)
            ) return false;
        }

        return true;
    }

    public object PartTwo(string input) {
        return 0;
    }
}
