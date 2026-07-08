defmodule AoC.Day01Test do
  use ExUnit.Case, async: true
  alias AoC.Day01

  @example AoC.Input.example!(1)

  # Drop the @tag :skip and replace `nil` with the expected answer as you go.
  # For the example `()())`: part1 ends on floor -1, part2 first hits the basement at position 5.

  @tag :skip
  test "part1 example" do
    assert Day01.part1(@example) == nil
  end

  @tag :skip
  test "part2 example" do
    assert Day01.part2(@example) == nil
  end

  # Once solved against your real input, fill in the answers here too.
  @tag :skip
  test "real answers" do
    input = AoC.Input.read!(1)
    assert Day01.part1(input) == nil
    assert Day01.part2(input) == nil
  end
end
