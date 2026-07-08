defmodule AoC do
  @moduledoc """
  Advent of Code 2015 — Elixir solutions.

  Each day lives in a single file `lib/aoc/dayNN.ex` implementing the
  `AoC.Solution` behaviour (`part1/1` and `part2/1`).

  ## Daily workflow

      mix aoc.gen 2      # scaffold lib/aoc/day02.ex, tests, and input files
      # ...paste the example into priv/inputs/day02_example.txt
      # ...paste your real puzzle input into priv/inputs/day02.txt
      # ...implement part1/part2 in lib/aoc/day02.ex
      mix test test/aoc/day02_test.exs   # check against the example
      mix aoc 2                          # run against your real input

  Inputs are loaded with `AoC.Input`.
  """

  @doc "Run a day against its real puzzle input, printing both parts with timing."
  defdelegate run(day), to: AoC.Runner
end
