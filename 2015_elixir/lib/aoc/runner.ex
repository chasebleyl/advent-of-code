defmodule AoC.Runner do
  @moduledoc """
  Runs a day's solution against its real input and prints each part with timing.
  """

  @doc "Run `day`, printing both parts. Returns `{part1, part2}`."
  @spec run(integer() | String.t()) :: {any(), any()}
  def run(day) do
    module = module_for(day)
    input = AoC.Input.read!(day)

    IO.puts("── Day #{AoC.Input.pad(day)} ──")
    p1 = time_part("Part 1", fn -> module.part1(input) end)
    p2 = time_part("Part 2", fn -> module.part2(input) end)
    {p1, p2}
  end

  defp time_part(label, fun) do
    {micros, result} = :timer.tc(fun)
    IO.puts("#{label}: #{inspect(result)}  (#{format_time(micros)})")
    result
  end

  defp module_for(day) do
    module = Module.concat(AoC, "Day#{AoC.Input.pad(day)}")

    case Code.ensure_loaded(module) do
      {:module, ^module} ->
        module

      {:error, _} ->
        raise "No solution module #{inspect(module)} found. Run `mix aoc.gen #{day}` to scaffold it."
    end
  end

  defp format_time(micros) when micros < 1_000, do: "#{micros} µs"
  defp format_time(micros) when micros < 1_000_000, do: "#{Float.round(micros / 1_000, 1)} ms"
  defp format_time(micros), do: "#{Float.round(micros / 1_000_000, 2)} s"
end
