namespace AdventOfCode.Y2026.Day03;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Numerics;

[ProblemName("Foggy Forest")]
class Solution : Solver {

    public object PartOne(string input) {
        var treeCoordinates = BuildTreeCoordinates(input);
        var squareCount = 0;

        // take a single tree coord
        foreach (var treeCoord in treeCoordinates) {
            // Console.WriteLine($"Evaluating treeCoord={treeCoord}");
            // for each TreeCoord, get all TreeCoords to the right (same y)
            var rowRightTreeCoords = from coord in treeCoordinates where coord.Y == treeCoord.Y && coord.X > treeCoord.X select coord;

            foreach (var rowRightTreeCoord in rowRightTreeCoords) {
                // for each TreeCoord in the pair, calculate X diff
                var xDiff = rowRightTreeCoord.X - treeCoord.X;
                // assert whether two TreeCoords match: TreeCoord1.Y+4, TreeCoord2.Y+4
                if (treeCoordinates.Any(coord => coord.X == treeCoord.X && coord.Y == treeCoord.Y + xDiff)
                    && treeCoordinates.Any(coord => coord.X == rowRightTreeCoord.X && coord.Y == rowRightTreeCoord.Y + xDiff)) {
                    // if true, increment square count    
                    squareCount++;
                }
            }
        }

        return squareCount;
    }

    public object PartTwo(string input) {
        var treeCoordinates = BuildTreeCoordinates(input);
        var squareCount = 0;

        // take a single tree coord
        foreach (var treeCoord in treeCoordinates) {
            // Console.WriteLine($"Evaluating treeCoord={treeCoord}");
            // for each TreeCoord, get all TreeCoords to the right (same y)
            var rowRightTreeCoords = from coord in treeCoordinates where coord.Y >= treeCoord.Y && coord.X > treeCoord.X select coord;

            foreach (var rowRightTreeCoord in rowRightTreeCoords) {
                // for each TreeCoord in the pair, calculate X diff
                var xDiff = rowRightTreeCoord.X - treeCoord.X;
                var yDiff = rowRightTreeCoord.Y - treeCoord.Y;
                // assert whether two TreeCoords match: TreeCoord1.Y+4, TreeCoord2.Y+4
                if (treeCoordinates.Any(coord => coord.X == treeCoord.X - yDiff && coord.Y == treeCoord.Y + xDiff)
                    && treeCoordinates.Any(coord => coord.X == rowRightTreeCoord.X - yDiff && coord.Y == rowRightTreeCoord.Y + xDiff)) {
                    // if true, increment square count    
                    squareCount++;
                }
            }
        }

        return squareCount;
    }

    private class TreeCoord {
        public int X { get; set;  }
        public int Y { get; set;  }

        public TreeCoord(int x, int y) {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X},{Y})";
    }
    private List<TreeCoord> BuildTreeCoordinates(string input) {
        var treeCoords = new List<TreeCoord>();
        var inputGrid = input.Split('\n');
        for (var y = 0; y < inputGrid.Length; y++) {
            for (var x = 0; x < inputGrid[y].Length; x++) {
                if (inputGrid[y][x] == '#') {
                    treeCoords.Add(new TreeCoord(x, y));
                }
            }
        }

        return treeCoords;
    }
}
