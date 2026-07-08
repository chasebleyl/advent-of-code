defmodule Mix.Tasks.Aoc do
  @shortdoc "Run a day's solution against its real input"
  @moduledoc """
  Run a day's solution against its real puzzle input, printing both parts.

      mix aoc 1
      mix aoc 01

  The day must have a module `AoC.DayNN` and a `priv/inputs/dayNN.txt` file.
  """
  use Mix.Task

  @impl true
  def run(args) do
    Mix.Task.run("app.start")

    case args do
      [day] -> AoC.Runner.run(day)
      _ -> Mix.raise("Usage: mix aoc DAY   (e.g. `mix aoc 1`)")
    end
  end
end
