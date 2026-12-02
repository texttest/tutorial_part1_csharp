# TextTest Tutorial part 1 - C# version

A set of exercises for learning [TextTest](https://texttest.org), an approval testing tool. TextTest runs a program, and compares what it prints, and any files it writes, with output you approved earlier. Whenever they differ, the test fails, and you either fix the program or approve the new output.

This is the C# version: the programs to be tested are written in C# and built with the `dotnet` command line tools.

## Setup

You need:

- The .NET SDK, version 10 or later. See [dot.net](https://dot.net) for how to install it on Windows, macOS or Linux.
- TextTest. See [texttest.org](https://texttest.org) for how to install it, e.g. `uv tool install texttest` or `pipx install texttest`.

## Doing an exercise

Do the exercises in the order below. Each one is in its own folder, with a README that describes the program and your task.

Each exercise has the program in `src`, and the TextTest tests go in `test/texttest`, where there is already a config file to get you started. Your tests should cover all the main functionality of the program and pass reliably.

TextTest runs the program that `dotnet` has built, so build it before you start TextTest. From the exercise folder:

```
dotnet build
texttest -d test/texttest
```

TextTest doesn't build anything itself, so build again whenever you change the code.

To try the program out yourself, before you write any tests, use `dotnet run` with the program's folder in `src`. For example, in the `hello_world` folder:

```
dotnet run --project src/HelloWorld
```

To build and run all the tests of an exercise in the console, without the TextTest GUI:

```
dotnet build -t:TextTest
```

You can also open `TextTestTutorial.slnx` in this folder in Visual Studio, Rider or VS Code, to see all the exercises' code. Whichever way you build, the programs end up in the `artifacts` folder next to it, which is where TextTest runs them from.

## Sample solutions

The branch `with_tests` has sample solutions: the same exercises, with tests. To see what a solution adds to an exercise, compare the branches, e.g.:

```
git diff main with_tests -- minesweeper
```

To run every exercise's tests at once, run `dotnet build -t:TextTest` in this folder.

## Exercises

| Exercise | What it practises |
|---|---|
| [Hello World](hello_world) | Running a program, and approving its output |
| [Credit Card Validator](credit_card_validator) | Command line arguments |
| [ACME startup](acme_startup) | Output that's different every time the program runs |
| [Minesweeper](minesweeper) | Standard input, and choosing test cases |
| [Log Dump](log_dump) | Test data, environment variables, and checking the files a program writes |
| [Search and Replace](search_replace) | Answering the program's questions, and checking a file it changed |
| [Supermarket Receipt](supermarket_receipt) | Testing code that isn't a program, with a test rig; and understanding test results |
