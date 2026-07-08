defmodule AoC.Input do
  @moduledoc """
  Loads puzzle inputs from `priv/inputs/`.

  Two files per day:

    * `dayNN.txt`          — your real puzzle input (git-ignored)
    * `dayNN_example.txt`  — the sample input from the problem (committed)

  Day may be given as an integer (`1`) or a zero-padded string (`"01"`).
  Returned strings have trailing whitespace trimmed but internal newlines kept.
  """

  @doc "Read the real puzzle input for `day`."
  @spec read!(integer() | String.t()) :: String.t()
  def read!(day), do: read_file!(filename(day))

  @doc """
  Read an example input for `day`.

  With no `variant`, reads `dayNN_example.txt`. Pass a variant (e.g. `"b"`)
  to read `dayNN_example_b.txt` when a puzzle has more than one sample.
  """
  @spec example!(integer() | String.t(), String.t() | nil) :: String.t()
  def example!(day, variant \\ nil)
  def example!(day, nil), do: read_file!(filename(day, "_example"))
  def example!(day, variant), do: read_file!(filename(day, "_example_#{variant}"))

  # Resolved at compile time relative to this source file, so it always points
  # at the project's source `priv/inputs` — edits to input files take effect
  # without a recompile (unlike the copy Mix stages under `_build`).
  @inputs_dir Path.expand(Path.join([__DIR__, "..", "..", "priv", "inputs"]))

  @doc "Absolute path to the inputs directory."
  @spec dir() :: String.t()
  def dir, do: @inputs_dir

  @doc "Zero-padded day string, e.g. `1 -> \"01\"`."
  @spec pad(integer() | String.t()) :: String.t()
  def pad(day) when is_integer(day), do: day |> Integer.to_string() |> String.pad_leading(2, "0")
  def pad(day) when is_binary(day), do: day |> String.to_integer() |> pad()

  defp filename(day, suffix \\ ""), do: Path.join(dir(), "day#{pad(day)}#{suffix}.txt")

  defp read_file!(path) do
    case File.read(path) do
      {:ok, contents} ->
        String.trim_trailing(contents)

      {:error, :enoent} ->
        raise """
        Input file not found: #{path}

        Paste the puzzle input into that file, or run `mix aoc.gen` to scaffold it.
        """

      {:error, reason} ->
        raise File.Error, reason: reason, action: "read file", path: path
    end
  end
end
