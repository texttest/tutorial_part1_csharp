# Supermarket Receipt

This is supposed to represent a fragment of a larger system used in a supermarket. It contains the code for calculating the price of a shopping cart full of items, including any discounts, and printing the receipt. The production code in `src/SupermarketReceipt` contains all the business logic.

Supermarket offers are surprisingly fiddly: three for the price of two, ten percent off, two for a fixed price, five for a fixed price... and what happens when you buy four, or six, or sixteen? These are just the kind of rules that are easy to get slightly wrong, and expensive when you do.

## How the tests work

The code here is a library, not a program, so there is a test rig to get you started: `test/SupermarketReceipt.TestRig/TestRig.cs`. It reads three csv files from its working folder, containing the product catalog, the special offers and the shopping cart. It calls the production code to check out the cart, then prints the outcome in the form of the receipt.

- `catalog.csv`: name,unit,price - where unit is a `ProductUnit` (`Each` or `Kilo`)
- `offers.csv`: name,offer,argument - where offer is a `SpecialOfferType` (e.g. `TenPercentDiscount`)
- `cart.csv`: name,quantity - one item per line

A missing file means "nothing of that kind". Don't worry too much about the argument column in `offers.csv`: it's not always used.

The TextTest config file is set up to use this test rig, and there are samples of the three kinds of csv file in `test/texttest`. TextTest copies the nearest of each file into each test's sandbox, so a test folder only needs the files that make its scenario different.

## Your task

Write TextTest tests for all the kinds of discount listed in the enum `SpecialOfferType`.

## Building

TextTest runs the test rig, which uses the production code. `dotnet build` in this folder builds them both. See the [top-level README](../README.md) for how to start TextTest.

## Understanding test results

Once you have a good set of tests, here's another exercise: what do your tests tell you when the code changes? In `src` there are some variants of the code, `exercise1` to `exercise6`, each with something different about it. Some are bugs, and some might just be changes that someone made on purpose. `exercise0` has all of them together.

Build one of them in place of the normal code, and run your tests against it. For example, for `exercise1`:

```
dotnet build -p:Exercise=1
texttest -d test/texttest
```

For each one, look at which tests fail, and how. Did the program crash, or did it print a different receipt? Is the difference a bug, or a change that's OK, so you'd approve the new results? What would you ask the person who made the change? Try to decide before you look at the code in `src/exercise1`. Did your tests catch everything? Compare with what the sample tests on the `with_tests` branch catch.

An IDE such as Visual Studio or Rider always builds the normal code, so build the variants from the command line. To go back to the normal code, build without `-p:Exercise`:

```
dotnet build
```
