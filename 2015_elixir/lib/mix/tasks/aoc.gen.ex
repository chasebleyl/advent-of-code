defmodule Mix.Tasks.Aoc.Gen do
  @shortdoc "Scaffold a new day's solution, test, and input files"
  @moduledoc """
  Scaffold all the files for a new day. Nothing is overwritten if it exists.

      mix aoc.gen 2

  Creates:

    * `lib/aoc/dayNN.ex`             — solution (part1/part2)
    * `test/aoc/dayNN_test.exs`      — tests (example asserts + real-answer stubs)
    * `priv/inputs/dayNN_example.txt`— paste the sample input here
    * `priv/inputs/dayNN.txt`        — paste your real puzzle input here
  """
  use Mix.Task

  @impl true
  def run([day]) do
    pad = AoC.Input.pad(day)

    create(Path.join(["lib", "aoc", "day#{pad}.ex"]), solution_template(pad))
    create(Path.join(["test", "aoc", "day#{pad}_test.exs"]), test_template(pad))
    create(Path.join(["priv", "inputs", "day#{pad}_example.txt"]), "")
    create(Path.join(["priv", "inputs", "day#{pad}.txt"]), "")

    Mix.shell().info("""

    Day #{pad} scaffolded. Next:
      1. Paste the sample input into priv/inputs/day#{pad}_example.txt
      2. Paste your real puzzle input into priv/inputs/day#{pad}.txt
      3. Implement part1/part2 in lib/aoc/day#{pad}.ex
      4. Fill in the expected answers in test/aoc/day#{pad}_test.exs and drop the @tag :skip
      5. `mix test test/aoc/day#{pad}_test.exs`  then  `mix aoc #{day}`
    """)
  end

  def run(_), do: Mix.raise("Usage: mix aoc.gen DAY   (e.g. `mix aoc.gen 2`)")

  defp create(path, contents) do
    if File.exists?(path) do
      Mix.shell().info([:yellow, "* skipping ", :reset, path, " (already exists)"])
    else
      File.mkdir_p!(Path.dirname(path))
      File.write!(path, contents)
      Mix.shell().info([:green, "* creating ", :reset, path])
    end
  end

  defp solution_template(pad) do
    """
    defmodule AoC.Day#{pad} do
      @moduledoc "Day #{String.trim_leading(pad, "0")}: TODO title"
      @behaviour AoC.Solution

      @impl true
      def part1(input) do
        _ = input
        raise "TODO: implement AoC.Day#{pad}.part1/1"
      end

      @impl true
      def part2(input) do
        _ = input
        raise "TODO: implement AoC.Day#{pad}.part2/1"
      end
    end
    """
  end

  defp test_template(pad) do
    day = String.trim_leading(pad, "0")

    """
    defmodule AoC.Day#{pad}Test do
      use ExUnit.Case, async: true
      alias AoC.Day#{pad}

      @example AoC.Input.example!(#{day})

      # Drop the @tag :skip and replace `nil` with the expected answer as you go.

      @tag :skip
      test "part1 example" do
        assert Day#{pad}.part1(@example) == nil
      end

      @tag :skip
      test "part2 example" do
        assert Day#{pad}.part2(@example) == nil
      end

      @tag :skip
      test "real answers" do
        input = AoC.Input.read!(#{day})
        assert Day#{pad}.part1(input) == nil
        assert Day#{pad}.part2(input) == nil
      end
    end
    """
  end
end
