defmodule AoC.Solution do
  @moduledoc """
  Behaviour every daily solution implements.

  Both callbacks receive the puzzle input as a single (trailing-whitespace
  trimmed) string and return the answer as any term — it is printed with
  `inspect/1` by the runner and compared directly in tests.
  """

  @callback part1(input :: String.t()) :: any()
  @callback part2(input :: String.t()) :: any()
end
