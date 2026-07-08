# Advent of Code 2015 — Elixir

One file per day, each implementing `part1/1` and `part2/1`.

## Layout

```
lib/aoc/dayNN.ex              # solution for day NN (parts 1 & 2)
test/aoc/dayNN_test.exs       # assertions for that day
priv/inputs/dayNN.txt         # your real puzzle input   (git-ignored)
priv/inputs/dayNN_example.txt # sample input from problem (committed)

lib/aoc/solution.ex           # behaviour: part1/1, part2/1
lib/aoc/input.ex              # AoC.Input.read!/1, AoC.Input.example!/1
lib/aoc/runner.ex             # runs a day with timing
```

## Daily workflow

```bash
mix aoc.gen 2      # scaffold day 2's solution, test, and input files
```

Then:
1. Paste the sample into `priv/inputs/day02_example.txt`
2. Paste your real puzzle input into `priv/inputs/day02.txt`
3. Implement `part1/2` in `lib/aoc/day02.ex`
4. Fill in expected answers in `test/aoc/day02_test.exs` and remove the `@tag :skip` lines

```bash
mix test test/aoc/day02_test.exs   # check against the example / your answers
mix aoc 2                          # run against your real input, with timing
mix test                           # run the whole suite
```

## Loading inputs from code

```elixir
AoC.Input.read!(2)         # priv/inputs/day02.txt  (real input)
AoC.Input.example!(2)      # priv/inputs/day02_example.txt
AoC.Input.example!(2, "b") # priv/inputs/day02_example_b.txt  (second sample)
```

Returned strings have trailing whitespace trimmed; internal newlines are kept.

> Real puzzle inputs are git-ignored per the Advent of Code Terms of Use.
> Only the `*_example.txt` files are committed.
