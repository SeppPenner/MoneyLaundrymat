# Project rules for Claude

## What this is

MoneyLaundrymat is a small console application that simulates how money is moved around between bank
accounts to launder it. It transfers random amounts between seven accounts until all the money has
arrived at the end account and then writes the resulting flow as a PlantUML component diagram to
`result.wsd`. Rendering that file to an image is not part of the program, `example/result.png` and
`example/result.svg` are a rendered sample from 2021. The repository is an application, it is **not**
published as a NuGet package and it has **no** installer: no `GeneratePackageOnBuild`, no push
script, no Inno Setup, no `Setup` folder.

One solution `src/MoneyLaundrymat.sln` with exactly two projects:

- `src/MoneyLaundrymat/MoneyLaundrymat.csproj`, `OutputType` `Exe`, `ApplicationIcon` `Money.ico`,
  the actual program.
- `src/MoneyLaundrymat.Tests/MoneyLaundrymat.Tests.csproj`, MSTest, added in version 1.0.6.0.

Layout inside `src/MoneyLaundrymat`:

- `Program.cs`: the whole flow. `Main` calls `PrepareAccounts`, `RunSimulation`, `SaveChartToFile`
  and `End` and catches everything around them. The three static fields `Accounts`, `Transactions`
  and `Random` are the entire state of the program, there is no dependency injection and no
  configuration. Keep new logic in that shape, one private static method per step.
- `ChartBuilder.cs`: turns accounts and transactions into the PlantUML string. It was split out of
  `Program.SaveChartToFile` in version 1.0.6.0 so that the chart can be tested without running the
  simulation. `SaveChartToFile` is the only caller and does nothing but write the returned string to
  the file.
- `BankAccount.cs`: the account model, `Id`, `Amount` and `AccountType` plus `AddMoney` and
  `SubtractMoney`. `Amount` has a private setter, the two methods are the only way to change it.
- `BankTransaction.cs`: an immutable record of one transfer, `FromAccountId`, `ToAccountId`,
  `Amount`.
- `AccountType.cs`: the enum `Normal`, `Start`, `End`.
- `RandomExtensions.cs`: two extension methods on `Random` that produce `decimal` values, because
  `Random` only offers `double` and `int`.
- `GlobalUsings.cs`: all usings of the project, currently only `System.Text`.
- `License.txt`: a copy of the license that is copied to the output directory on every build.
- `Money.ico`: the application icon.

Layout inside `src/MoneyLaundrymat.Tests`:

- `BankAccountTests.cs`: the values taken from the constructor, adding and subtracting, the ignored
  negative amount and the silent no-op when more than the balance is asked for.
- `BankTransactionTests.cs`: the values taken from the constructor, the allowed amount of zero and
  the rejected negative amount including the parameter name of the exception.
- `RandomExtensionsTests.cs`: the bounds, the rounding, the `decimals` parameter and the invariant
  that a maximum with two decimals is never exceeded, which is what keeps `SubtractMoney` from
  failing silently.
- `ChartBuilderTests.cs`: the PlantUML markers, one component per account, the summed pairs, both
  directions kept apart, the run without transactions and the culture dependent amounts.
- `TestDataProvider.cs`: the three accounts and the three transactions both chart tests use, plus
  the seed for the deterministic `Random`.
- `GlobalUsings.cs`: all usings of the test project.

The random tests draw 10000 values per case from a seeded `Random` instead of asserting one magic
value. Seeded `Random` instances keep the old algorithm for compatibility, so the numbers are the
same on every machine, but the assertions check properties, not literals, so they survive a change
of that algorithm.

Repository root: `README.md` (the only user documentation, badges and a single sentence),
`Changelog.md`, `License.txt` (MIT), `.gitattributes`, `.gitignore` and `example/` with the rendered
sample. There is no `Updating.md`, no `HowToUse.md` and no `.github` folder.

## Build

```powershell
dotnet build src/MoneyLaundrymat.sln
```

```powershell
dotnet test src/MoneyLaundrymat.sln
```

- Single target framework `net11.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  Nothing in the code is Windows specific, the program is a plain console application.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.6-1` for the first
  commit after tag `1.0.5`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/MoneyLaundrymat.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/MoneyLaundrymat.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 22 tests,
  they need no network, no fixture outside the repository and they write no files, so a test run
  leaves the working tree untouched.
- The simulation itself is not covered. It is a random walk with a `Console.ReadLine` at the end,
  so a behaviour change there is verified by running the program and looking at the written
  `result.wsd`. Never claim a run or a test run happened without running it.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions. That
  covers the private static fields and methods of `Program` as well.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). `Program` is static, so it has nothing
  to qualify, the models do.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **`morelinq` was removed in version 1.0.6.0.** It had been referenced since the first release
  without a single `using MoreLinq` or a call to any of its operators. `IDE0005` only reports unused
  usings, not unused package references, which is why the build stayed clean and nothing pointed at
  it. Do not "restore" it, add it back only together with the code that uses it.
- **The amounts in `result.wsd` follow the current culture.** `ChartBuilder.BuildChart` writes
  `$"{sum} Euro"`, so a German machine produces `499230,64 Euro` and an English one
  `499230.64 Euro`. The committed `example/result.wsd` was written on a German machine. PlantUML does
  not care, it is a label, but the file is not reproducible across cultures.
- **`result.wsd` lands in the working directory.** The path passed to `File.WriteAllText` is
  relative, so the file appears where the process was started, not next to the executable. Started
  from Visual Studio that is the output directory, started from a shell it is that shell's directory.
- **`AddMoney` and `SubtractMoney` throw, they do not return quietly.** Up to version 1.0.6.0 both
  methods returned without doing anything when the amount was negative, and `SubtractMoney` did the
  same when the amount was above the balance. `RunSimulation` calls `SubtractMoney` and then
  `AddMoney` unconditionally, so such a no-op created money out of nothing and still recorded a
  `BankTransaction`. Since version 1.0.7.0 a negative amount raises an `ArgumentOutOfRangeException`
  and an amount above the balance an `InvalidOperationException`, both before the balance is
  touched. The exceptions are a tripwire, not control flow: no run reaches them today, because every
  amount is drawn from the sender's own balance and every balance stays at two decimals, which keeps
  `Math.Round(value, 2)` from ever rounding above the maximum. Any change to the rounding or to the
  starting amounts has to keep that invariant, otherwise a run ends in the `catch` of `Main`.
- **The simulation is a random walk without a progress guarantee.** Both loops `continue` when the
  drawn amount is zero or when sender and receiver are the same account, so an iteration can do
  nothing at all. They terminate because the draws eventually move money, not because anything
  bounds them.
- **The `End` account only receives.** The second loop picks senders from the accounts that are
  neither `Start` nor `End` and receivers from everything that is not `Start`, so money can flow back
  and forth between the normal accounts and drains into `End` over time.
- **`AccountType.Normal` is the zero value.** The enum is ordered `Normal`, `Start`, `End`, not in
  the order money flows, so `default(AccountType)` is a normal account.
- **`End` blocks on `Console.ReadLine`.** The program waits for input before it exits. Running it
  non-interactively hangs forever unless stdin is redirected or closed.
- **Seven accounts and 1000000 as the starting amount are hardcoded** in `PrepareAccounts` and
  `RunSimulation`. There is no configuration file and no command line parsing.
- **`License.txt` exists twice.** Once in the repository root and once as
  `src/MoneyLaundrymat/License.txt`, which is copied to the output directory with
  `CopyToOutputDirectory=Always`. Both are tracked, keep them in sync.
- **The readme is `README.md`**, uppercase, unlike the `Readme.md` of the sibling repositories.
  Renaming it would break the links that point at it.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/MoneyLaundrymat.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`enduml`, `H_00E4mmer`, `Laundrymat`, `skinparam`, `startuml`). Leave it alone.
- **`.gitattributes` sets `* text=auto`** and every rule of the Visual Studio template below it is
  commented out, the ones for `*.png` and `*.jpg` included. The sample images survive that because
  git detects them as binary on its own. Any file that needs a guaranteed treatment gets its own
  rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.6.0 (2026-08-13)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.5`, `1.0.4`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.6.0`), the tag has three (`1.0.6`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.6-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
